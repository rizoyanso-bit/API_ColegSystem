using API_ColegSystem.Clases_logica;
using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Modificar;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using API_ColegSystem.Validaciones;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Services
{
    public class ServiceColegio_NivelAcademico : IColegio_NivelAcademico
    {
        private readonly ColegContext _context;

        public ServiceColegio_NivelAcademico(ColegContext _context)
        {
            this._context = _context;
        }

        //Obtener niveles academicos
        public async Task<List<DTONivelAcademicosTransferencia>> ObtenerNivelesAcademicos()
        {
            var NivelesAcademicos = await _context.TblNivelAcademicos.AsNoTracking().Select(i=> new {i.IdTblNivelAcademico, i.Nombre}).ToListAsync();
            var NivelesEnviar = new List<DTONivelAcademicosTransferencia>();

            foreach (var item in NivelesAcademicos)
            {
                NivelesEnviar.Add(new DTONivelAcademicosTransferencia()
                {
                    Id = item.IdTblNivelAcademico,
                    Nombre = item.Nombre
                });
            }
            

            return NivelesEnviar;
        }
        
        //Agrega niveles academicos
        public async Task<string> AgregarNivelAcademico(DTOColegio_NivelAcademicoMod nivelesAgregar, string Colegio)
        {
            //Compruebo existencia el colegio
            var Comprobar = await _context.TblColegios.Where(i => i.Nombre.ToLower() == Colegio.ToLower()).FirstOrDefaultAsync();
            if(Comprobar == null) { return null; }
            //if(! await ValidacionGeneral.ExisteColegio(nivelesAgregar.idColegio, _context)) { return null; }
            //var coleg = await _context.TblColegios.FindAsync(nivelesAgregar.idColegio);
            //if(coleg== null) { return null; }
            //Comprueba si la lista de niveles a agregare esta vacia, si lo esta retorna null
            if(nivelesAgregar.NivelesAcademicos.Count() == 0) { return null; }

            //Comprobar que los niveles enviados desde el front todos existan en la BD
            if(! await ValidacionGeneral.ExisteNivelAcademico(nivelesAgregar.NivelesAcademicos, _context)) { return null; }


            //Busca los niveles academicos que tiene el colegio para no agregar uno que ya tiene
            var NivelesExistente = await _context.ColegioNivelAcademicos.Where(i=> i.IdTblColegio == Comprobar.IdTblColegio).
                Join(_context.TblNivelAcademicos,cna=> cna.IdTblNivelAcademico, na=> na.IdTblNivelAcademico, (cna,na)=> new {na.Nombre} ).ToListAsync();

            foreach (var item in NivelesExistente)
            {
                if(nivelesAgregar.NivelesAcademicos.Any(n=> n == item.Nombre)) { return null; }
            }
            
            //Agrega cada nivel a la tabla relacion de ColegioNivelesAcademicos
            foreach( var niveles in nivelesAgregar.NivelesAcademicos )
            {
                var idNivelAgregar = await _context.TblNivelAcademicos.Where(i => i.Nombre == niveles).FirstOrDefaultAsync();
                ColegioNivelAcademico nivelGuardar = new ColegioNivelAcademico()
                {
                    IdTblColegio = Comprobar.IdTblColegio,
                    IdTblNivelAcademico = idNivelAgregar.IdTblNivelAcademico
                };

                await _context.ColegioNivelAcademicos.AddAsync(nivelGuardar);
                await _context.SaveChangesAsync();

                //Recibo una lista de DTO para poder registrar los grupos

                var Grupo_registrar = await Crear.CrearGruposNivelDefault(niveles, _context);

                //Aqui llamo al metodo para registrar los grupos por defecto del nivel academico actual
                //Espero el resultado de la operacion
                var Resul_Grupos = await Registrar.RegistrarGrupos(Grupo_registrar, _context);
            }




            return "Correcto";
        }

        public async Task<string> EliminarNivelAcademico(DTOColegio_NivelAcademicoMod nivelesEliminar, string Colegio)
        {
            //Comprueba que el colegio existe y tambien los niveles academicos (Que existran en la BD)
            var Comprobar = await _context.TblColegios.Where(i => i.Nombre.ToLower() == Colegio.ToLower()).FirstOrDefaultAsync();
            if (Comprobar == null) { return null; }
            
            if (!await ValidacionGeneral.ExisteNivelAcademico(nivelesEliminar.NivelesAcademicos, _context)) { return null; }

            //Obtengo los id de los niveles academicos a borrar
            var ListaID = await _context.TblNivelAcademicos.Where(n => nivelesEliminar.NivelesAcademicos.Contains(n.Nombre)).Select(i => new {i.IdTblNivelAcademico, i.Nombre}).ToListAsync();

            int c = 0;
            var NivelesRemovidos = new List<string>();
            //Elimina los niveles
            for (int i = 0; i < nivelesEliminar.NivelesAcademicos.Count; i++)
            {
                var NivelEliminar = await _context.ColegioNivelAcademicos.Where(n => n.IdTblColegio == Comprobar.IdTblColegio && n.IdTblNivelAcademico == ListaID[i].IdTblNivelAcademico).FirstOrDefaultAsync();
                //Salta la siguiente iterasion si no se encuentra el nivel a eliminar
                if(NivelEliminar == null) {  continue; }

                //Comprueba si existe awlmenos un grupo creado en ese nivel academico, si lo hay no podra eliminar el nivel academico
                
                if(await ValidarExistencia.ExisteGrupoEnNivelAcademico(NivelEliminar.IdTblNivelAcademico, _context)) {  continue; }


                NivelesRemovidos.Add(ListaID[i].Nombre);
                c++;

                _context.ColegioNivelAcademicos.Remove(NivelEliminar);
                await _context.SaveChangesAsync();
            }

            //Si no se elimino ni uno se retorna null
            if (c == 0) { return null; }
            //Mensaja de envio cuando se legro remover almenos un nivel academico
            return $"Se removio los niveles academicos: {string.Join(", ", NivelesRemovidos)}";
        }

        
    }
}

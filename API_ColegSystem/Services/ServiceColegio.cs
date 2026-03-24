using API_ColegSystem.Clases_logica;
using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Simples;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using API_ColegSystem.Validaciones;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Services
{
    public class ServiceColegio : IColegio
    {
        private ColegContext _context;

        public ServiceColegio(ColegContext context)
        {
            _context = context;
        }

        //Envia el nombre del colegio
        public async Task<string> NombreColegio()
        {
            var Nombre = await _context.TblColegios.FirstOrDefaultAsync();
            if (Nombre == null) { return ""; }
            string NombreColegio = Nombre.Nombre.ToString();
            return NombreColegio;
        }

        //Verifica si existe un colegio
        public async Task<bool> ExisteColegio()
        {
            bool? ExisteColegio = await _context.TblColegios.AnyAsync();
            if (ExisteColegio == null || ExisteColegio == false) { return false; }
            return true;
        }

        //Aqui se modifica un colegio existente
        public async Task<DTOColegioCompleto> ModificarColegio(string nombre, DTOColegioSimple ColegioModificar)
        {
            var colegioEncontrado = await _context.TblColegios.Where(n => n.Nombre.ToLower() == nombre.ToLower().Trim()).FirstOrDefaultAsync();
            //Si no se encuentra el colegio, devolver null
            if (colegioEncontrado == null || ColegioModificar.Nombre != null && !ValidacionGeneral.EsNombreCorrecto(ColegioModificar.Nombre))
            {
                return null;
            }

            //Inyecto los datos del objeto ColegioModificar en el objeto colegio encontrado
            //En caso de que no haya ningun dato para modificar, devuelve null. Es decir que todas las propiedades de ColegioModificar son nulas
            if (Comprobar.EsObjetoNulo(ColegioModificar)) { return null; }

            Comprobar.InyectarObjeto(ColegioModificar, colegioEncontrado);

            await _context.SaveChangesAsync();

            //Inyecto los datos del colegio modificado en un DTO para enviarlo
            DTOColegioCompleto ColegioEnviar = new DTOColegioCompleto();
            Comprobar.InyectarObjeto(colegioEncontrado, ColegioEnviar);

            return ColegioEnviar;
        }

        //Obtener colegio por nombre
        public async Task<DTOColegioCompleto> ObtenerColegio(string nombre)
        {
            var colegio = await _context.TblColegios.AsNoTracking().Where(n=> n.Nombre.ToLower() == nombre.ToLower()).FirstOrDefaultAsync();
            //Si no se encuentra el colegio, devolver null
            if (colegio == null)
            {
                return null;
            }

            //Inyecto los datos del colegio encontrado en un DTO para enviarlo
            DTOColegioCompleto ColegioEnviar = new DTOColegioCompleto();
            Comprobar.InyectarObjeto(colegio, ColegioEnviar);

            //Realizo un INNER JOIN desde ColegioNivelAcademicos a TblNivelAcademicos
            // Este me devuelve una lista string con los nombres de los niveles academicos que imparte el colegio
            var NivelesAcademicos = await _context.ColegioNivelAcademicos.Where(id=> id.IdTblColegio == colegio.IdTblColegio)
                .Join(
                    _context.TblNivelAcademicos,
                    cna => cna.IdTblNivelAcademico,
                    na => na.IdTblNivelAcademico,(cna, na) => new { na.Nombre}).ToListAsync();


            //Agrego los nombre de los niveles academicos al objeto "NivelesAcademicos" para enviar como responce
            ColegioEnviar.NivelesAcademicos = NivelesAcademicos.Select(n=> n.Nombre.ToString()).ToList();
            return ColegioEnviar;
        }

        //Aqui se registra un nuevo colegio
        public async Task<DTOColegioCompleto> RegistrarColegio(DTOColegioTransferencia colegio)
        {
            //Obtengo los niveles academicos
             var nivelesAcademicos = _context.TblNivelAcademicos.Select(n=> n.Nombre.ToString()).ToList();

            if (colegio.Nombre == null) { return null; }

            if (_context.TblColegios.Any(c => c.Nombre.ToLower() == colegio.Nombre.ToLower()) 
                || !ValidacionGeneral.EsNombreCorrecto(colegio.Nombre)
                || colegio.NivelesAcademicos.Count() > 3 || colegio.NivelesAcademicos.Count < 1 )
            {
                return null;
            }

            int cantidadNiveles = 0;

            //Compruebo que los niveles academicos enviados existan en la base de datos
            for (int i = 0; i < nivelesAcademicos.Count; i++)
            {
                for(int j = 0; j < colegio.NivelesAcademicos.Count; j++)
                {
                    if (nivelesAcademicos[i] == colegio.NivelesAcademicos[j])
                    {
                        cantidadNiveles++;
                        if(cantidadNiveles == colegio.NivelesAcademicos.Count)
                        {
                            break;
                        }
                    }
                }
            }

            if (cantidadNiveles != colegio.NivelesAcademicos.Count)
            {
                return null;
            }


            //Agrego el nuevo colegio a la base de datos
            var nuevoColegio = new TblColegio { 
            
                Nombre = colegio.Nombre,
                FechaCreacion = DateTime.Now,
                Activo = colegio.Activo
            };

            await _context.TblColegios.AddAsync(nuevoColegio);
            await _context.SaveChangesAsync();

            //Asigno los niveles academicos al colegio recien creado en la tabla ColegioNivelAcademico
            for (int i=0; i < colegio.NivelesAcademicos.Count; i++)
            {

                //Obtengo el id del nivel academico
                var nivelAcademico = _context.TblNivelAcademicos.Where(n => n.Nombre == colegio.NivelesAcademicos[i]).FirstOrDefault();
                int id = nivelAcademico.IdTblNivelAcademico;

                var nuevoColegioNivelAcademico = new ColegioNivelAcademico
                {
                    IdTblColegio = nuevoColegio.IdTblColegio,
                    IdTblNivelAcademico = id,
                    FechaAsignacion = DateTime.Now
                };

                //Guardo el nivel academico actual en la BD
                await _context.ColegioNivelAcademicos.AddAsync(nuevoColegioNivelAcademico);
                await _context.SaveChangesAsync();

                //Recibo una lista de DTO para poder registrar los grupos

                var Grupo_registrar = await Crear.CrearGruposNivelDefault(nivelAcademico.Nombre, _context);
                
                //Aqui llamo al metodo para registrar los grupos por defecto del nivel academico actual
                //Espero el resultado de la operacion
                var Resul_Grupos = await Registrar.RegistrarGrupos(Grupo_registrar, _context);


            }

            return new DTOColegioCompleto
            {
                IdTblColegio = nuevoColegio.IdTblColegio,
                Nombre = nuevoColegio.Nombre,
                Activo = nuevoColegio.Activo,
                NivelesAcademicos = colegio.NivelesAcademicos,
                FechaCreacion = nuevoColegio.FechaCreacion
            };

        }
    }
}

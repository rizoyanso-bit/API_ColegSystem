using API_ColegSystem.Clases_logica;
using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Modificar;
using API_ColegSystem.DTOs.DTOs_Simples;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Services
{
    public class ServiceGrupo : IGrupo
    {
        private readonly ColegContext _context;

        public ServiceGrupo(ColegContext context)
        {
            _context = context;
        }

        public Task<ActionResult<string?>> AgregarNuevoGrupos(List<DTOGruposTransferencia> Grupo_agregar)
        {
            return Registrar.RegistrarGrupos(Grupo_agregar, _context);
        }

        public async Task<ActionResult<string>> EliminarGrupo(int idGrado, string nombreGrupo)
        {
            //Debo buscar el grupo por idGrado y nombreGrupo, si lo encuentro, verifico que no tenga alumnos asociados
            var grupo = await _context.Grupos.Where(i => i.IdGrado == idGrado && i.Nombre == nombreGrupo).FirstOrDefaultAsync();
            if (grupo == null) { return null; }

            //Aqui verifico si tiene alumnos asociados
            var tieneAlumnos = await _context.Estudiantes.AnyAsync(e => e.IdGrupo == grupo.IdGrupo);
            if (tieneAlumnos == true) { return null; }

            string? NombreGrado = _context.GRADOS_COMPLETO.Where(i => i.Id == grupo.IdGrado).Select(n => n.Grado).FirstOrDefault();

            _context.Grupos.Remove(grupo);
            await _context.SaveChangesAsync();
            return $"Grupo eliminado correctamente: \r\n {NombreGrado} : {grupo.Nombre}";
        }

        public async Task<ActionResult<string>> EliminarGrupo(List<DTOGrupos> GruposEliminar)
        {
            var IdGruposAEliminar = GruposEliminar.Select(i => i.IdGrado).ToList();
            var NombresGruposAEliminar = GruposEliminar.Select(n => n.Nombre).ToList();

            //Busco y almaceno los grupos existentes en la base de datos que coincidan con los IdGrados y Nombres proporcionados
            var GruposExistente = await _context.Grupos.Where(it=> IdGruposAEliminar.Contains(it.IdGrado) && NombresGruposAEliminar.Contains(it.Nombre)).ToListAsync();
            //Si no hay grupos encontrados, retorno null
            if (GruposExistente.Count == 0 || GruposExistente == null) { return null; }

            //Obtengo los grupos que no tienen estudiantes asociados y que por lo tanto se pueden eliminar
            var GruposAEliminar = GruposExistente.Where(i=> ! _context.Estudiantes.Select(it=> it.IdGrado).Contains(i.IdGrado) && ! _context.Estudiantes.Select(it=> it.IdGrupo).Contains(i.IdGrupo)).ToList();

            //Si no hay grupos para eliminar, retorno null
            if (GruposAEliminar.Count == 0 || GruposAEliminar == null) { return null; }

            _context.Grupos.RemoveRange(GruposAEliminar);
            await _context.SaveChangesAsync();

            //Creo una tupla que almacene el nombre del grado y su grupo

            List<(string grado, string grupo)> GruposMostrarEliminado = new List<(string grado, string grupo)>();
            for(int i=0; i< GruposAEliminar.Count; i++)
            {
                GruposMostrarEliminado.Add(((_context.GRADOS_COMPLETO.Where(n => n.Id == GruposEliminar[i].IdGrado).Select(n => n.Grado)).FirstOrDefault(), GruposAEliminar[i].Nombre));
            }

            return $"Grupos eliminados corretamente: \r\n {string.Join(", ", GruposMostrarEliminado)}\n\r";
        }


        

        public async Task<ActionResult<string>> ModificarGrupo(List<DTOGruposModificar> grupoModificar)
        {
            var IdGrados = grupoModificar.Select(i=> i.IdGrado).ToList();
            var NombresGrupos = grupoModificar.SelectMany(g=> g.Grupos).Select(n=> n.GrupoNombre).ToList();
            //Busco y almaceno los grupos existentes en la base de datos que coincidan con los IdGrados y Nombres proporcionados
            var GruposExistente = await _context.Grupos.Where(i => IdGrados.Contains(i.IdGrado) && NombresGrupos.Contains(i.Nombre) ).ToListAsync();
            
            if (GruposExistente.Count == 0 || GruposExistente == null) { return null; }

            //Modificar la capacidad maxima de los grupos
            int c= 0;

            foreach (var Grup in GruposExistente)
            {   //Obtengo la capacidad maxima del grupo a modificar
                var  capacidad = grupoModificar.Where(i => IdGrados.Contains(Grup.IdGrado) && NombresGrupos.Contains(Grup.Nombre)).SelectMany(g => g.Grupos).Select(c => c.CapacidadMaxima).FirstOrDefault();
                if (capacidad == null || capacidad < 1) { continue; }

                Grup.CapacidadMaxima = capacidad;
                c++;
                await _context.SaveChangesAsync();
            }

            //Retorno null si no se modifico ningun grupo
            if (c == 0) {return null; }

            return $"Grupos modificados correctamente: \n\r {string.Join(", ", GruposExistente.Select(i=> new { i.IdGrado, i.Nombre}))}";
        }

    }
}

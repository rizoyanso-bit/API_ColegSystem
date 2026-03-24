using API_ColegSystem.Clases_logica;
using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Services
{
    public class ServiceMateria : IMateria
    {
        private readonly ColegContext _context;

        public ServiceMateria(ColegContext context)
        {
            this._context = context;
        }

        //Crea una materia
        public async Task<bool> CrearMateria(DTOMateriaCompleto NuevaMateria)
        {
            if (Comprobar.EsObjetoNulo(NuevaMateria)) { return false; } //Comprueba si es nulo el objeto

            if(await _context.TblMateria.AnyAsync(i=> i.Nombre.ToLower().Trim() == NuevaMateria.Nombre.ToLower().Trim()))
            {
                return false; //Existe la materia
            }

            var MateriaCreada = new TblMaterium() //Creo la neuva materia
            {
                Nombre = NuevaMateria.Nombre.ToLower().Trim(),
                FechaCreacion = DateTime.Now,
                Activo = true
            };

            await _context.TblMateria.AddAsync(MateriaCreada);
            await _context.SaveChangesAsync();

            return true; //Se creo la materia

        }

        //Elimina una materia
        public async Task<string> EliminarMateria(DTOMateriaCompleto EliminarMateria)
        {
            if (Comprobar.EsObjetoNulo(EliminarMateria)) { return null; } //Comprueba si es nulo el objeto

            var MateriaEncontrada = await _context.TblMateria.FirstOrDefaultAsync(i => i.Nombre.ToLower().Trim() == EliminarMateria.Nombre.ToLower().Trim());
            
            if(MateriaEncontrada == null) { return null; }//No se encontro la materia


            if(await _context.UsuarioDocenteMateria.AnyAsync(i=> i.IdTblMateria == MateriaEncontrada.IdTblMateria)) { return null; }

            _context.TblMateria.Remove(MateriaEncontrada); //Elimino la materia
            await _context.SaveChangesAsync();
            return $"Materia {EliminarMateria.Nombre} eliminada con exito";
        }
    }
}

using API_ColegSystem.DTOs;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using API_ColegSystem.Validaciones;
using API_ColegSystem.Vistas;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Services
{
    public class ServiceVista:IVista
    {
        private readonly ColegContext _context;
        public ServiceVista(ColegContext context)
        {
            _context = context;
        }

        public async Task<List<GRADOS_COMPLETO>> MostrarGrados()
        {
            var vista = await _context.GRADOS_COMPLETO.AsNoTracking().ToListAsync();
            return vista;
        }

        public async Task<List<VGrados_Grupo_Todos>> MostrarLista_GradoGrupo()
        {
            var Vista = await _context.VGrados_Grupo_Todos.AsNoTracking().ToListAsync();
            return Vista;
        }

        public async Task<List<VDocenteMateria>> MostrarMateriasDocente()
        {
            var vista = await _context.VDocenteMaterias.AsNoTracking().ToListAsync();
            return vista;
        }

        public async Task<List<DTOMateriaAE>> MostrarTodasLasMaterias()
        {
            var materias = await _context.TblMateria.Select(n => new DTOMateriaAE() { Nombre = n.Nombre}).ToListAsync();
            return materias;
        }

        public async Task<List<VAdministradorTodos>> MostrarTodosAdministradores()
        {
            var Vista = await _context.VAdministradorTodos.AsNoTracking().ToListAsync();
            return Vista;
        }

        public async Task<List<VDocenteInfoCompleta>> VDocenteInfoCompletas()
        {
            var vista = await _context.VDocenteInfoCompletas.AsNoTracking().ToListAsync();
            return vista;
        }
    }
}

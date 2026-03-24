using API_ColegSystem.DTOs;
using API_ColegSystem.Models;
using API_ColegSystem.Validaciones;
using API_ColegSystem.Vistas;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IVista
    {
        //Muestra la lista de grados completos
        Task<List<GRADOS_COMPLETO>> MostrarGrados();
        //Muestra una lista de tods los grados y sus grupos con el nivel academico y si capacidad y total de alumnos en cada grupo
        Task<List<VGrados_Grupo_Todos>> MostrarLista_GradoGrupo();
        Task<List<VAdministradorTodos>> MostrarTodosAdministradores();
        Task<List<VDocenteMateria>> MostrarMateriasDocente();
        Task<List<VDocenteInfoCompleta>> VDocenteInfoCompletas();
        Task<List<DTOMateriaAE>> MostrarTodasLasMaterias();

    }
}

using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.DTOs.DTOs_Crear;
using API_ColegSystem.DTOs.DTOs_Modificar;
using API_ColegSystem.DTOs.DTOs_Transferencia;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IDocente
    {
        public Task<string> ActualizarDocente_PorAdministrador(DTODocenteModificar_porAdmin DocenteMod);
        public Task<string> ActualizarDocente_PorDocente(string nombre, DTODocenteCompleto NuevaInfo);
        public Task<DTODocenteTransferencia> BuscarDocente(string nombre);
        public Task<string> EliminarDocente(string nombre);
        public Task<DTODocenteTransferencia> RegistrarDocente(DTODocenteCrear2 DocenteCrear);

        public Task<bool> AgregarMateria(List<DTOMateriaAE> Materias, string Docente);
        public Task<bool> EliminarMateria(List<DTOMateriaAE> Materias, string Docente);
    }
}

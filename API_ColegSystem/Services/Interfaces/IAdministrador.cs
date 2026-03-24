using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Simples;
using API_ColegSystem.Models;

namespace API_ColegSystem.Services.Interfaces
{
    public interface IAdministrador
    {
        Task<TblUsuarioAdministrador> ActualizarAdministrador(DTOAdministradorCompleto administrador, string metodo_http, string NombreAdmin);
        Task<TblUsuarioAdministrador> RegistrarAdministrador(DTOAdministrador administrador);

        Task<List<TblUsuarioAdministrador>> GetAdministrador(string? nombre = null, string? total = null);

        Task<TblUsuarioAdministrador> BuscarAdministradorPorId(int id, string httpMetodo);

        Task<string> EliminarAdministradorPorNombre(string nombre);

        Task<List<DTOAdministradorSimple>> ObtenerAdministradores();
    }
}

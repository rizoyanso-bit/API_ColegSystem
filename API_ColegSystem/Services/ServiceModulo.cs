using API_ColegSystem.Clases_logica;
using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace API_ColegSystem.Services
{
    public class ServiceModulo : IModulo
    {
        private readonly ColegContext _context;
        public ServiceModulo(ColegContext _context)
        {
            this._context = _context;
        }

        //Modifica el modulo
        public async Task<bool> ModificarModulo(DTOModuloCompleto modulo)
        {
            if (Comprobar.EsObjetoNulo(modulo)) { return false; }

            var ModuloModificar = await _context.Modulos.FirstOrDefaultAsync();

            Comprobar.InyectarObjeto(modulo, ModuloModificar);

            await _context.SaveChangesAsync();
            return true;

        }

        //Devuelve el modulo
        public async Task<DTOModuloCompleto> ObtenerModulo()
        {
            var Modulo = await _context.Modulos.Select(i=> new DTOModuloCompleto { Hora_Modulo = i.Hora_Modulo, Cantidad = i.Cantidad}).FirstOrDefaultAsync();
            return Modulo;
        }
    }
}

using API_ColegSystem.Clases_logica;
using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.DTOs.DTOs_Modificar;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Services
{
    public class ServiceDias : IDias
    {
        private readonly ColegContext _context;

        public ServiceDias(ColegContext context)
        {
            this._context = context;
        }

        //Modifica los dias Activo o no
        public async Task<bool> ModficarDias(List<DTODiasCompleto> Dias)
        {
            int contador = 0; //Cuenta cuantas modificaciones se hicieron
            foreach (var item in Dias)
            {
                if (Comprobar.EsObjetoNulo(item)) { continue; } //Si es nulo continua 

                var DiaModificar = await _context.Tbl_Dias.FirstOrDefaultAsync(i => i.Dias.ToLower().Trim() == item.Dias.ToLower().Trim()); //Obtengo el dia respectivo

                var DiaMod = new DTODiasModificar() { Activo = item.Activo };

                Comprobar.InyectarObjeto(DiaMod, DiaModificar); //Inyectamos modificacion

                await _context.SaveChangesAsync();
                contador++;
                Console.WriteLine($"Dia: {DiaModificar.Dias} | Activo: {DiaModificar.Activo}");
            }
            
            if (contador < 1) { return false; } //Si no se logro ninguna modificacion lanza false

            return true;
        }

        //Obtiene todos los dias
        public async Task<List<DTODiasCompleto>> ObtenerDias()
        {
            var Dias = await _context.Tbl_Dias.AsNoTracking().Select(i=> new DTODiasCompleto { Dias = i.Dias, Activo =i.Activo }).ToListAsync();
            if(Dias.Count < 1) { return null; }

            return Dias;
        }
    }
}

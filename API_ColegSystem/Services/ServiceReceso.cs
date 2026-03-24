using API_ColegSystem.Clases_logica;
using API_ColegSystem.DTOs.DTOs_Modificar;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace API_ColegSystem.Services
{
    public class ServiceReceso : IHoraReceso
    {
        private readonly ColegContext _context;

        public ServiceReceso(ColegContext context)
        {
            this._context = context;
        }

        //Modifica la hora de receso
        public async Task<bool> ModificarReceso(DTOHorarioRecesoTransferencia Receso)
        {
            if (Comprobar.EsObjetoNulo(Receso)) { return false; } //Comprueba que no sea nulo
            var id_turno = await _context.Colegio_Horario.Where(i => i.Turno.ToLower() == Receso.Turno.ToLower().Trim()).Select(i => i.Id_colegio_horario).FirstOrDefaultAsync();//Obtiene id del hora 

            if (id_turno == null) { return false; } //Comprueba que no sea null

            var recesoOriginal = await _context.Hora_Recesos.FirstOrDefaultAsync(i=> i.Id_colegio_horario == id_turno);

            var horaMod = new DTOHoraRecesoModificar();
            Comprobar.InyectarObjeto(Receso, horaMod);
            Comprobar.InyectarObjeto(horaMod, recesoOriginal); //Inyecta la nueva hora

            await _context.SaveChangesAsync();
            return true;
        }

        //Muestra la hora de receso
        public async Task<DTOHorarioRecesoTransferencia> ObtenerReceso(string Turno)
        {
            var id_turno = await _context.Colegio_Horario.Where(i => i.Turno.ToLower() == Turno.ToLower().Trim()).Select(i => i.Id_colegio_horario).FirstOrDefaultAsync();
            if(id_turno == null) { return null; }
            var Receso = await _context.Hora_Recesos.AsNoTracking().FirstOrDefaultAsync(i => i.Id_colegio_horario == id_turno);
            if(Receso == null) { return null; }
            var RecesoEnviar = new DTOHorarioRecesoTransferencia() { Turno = Turno.Trim(), Hora_inicio = Receso.Hora_inicio, Hora_final = Receso.Hora_final };

            return RecesoEnviar;
        }

    }
}

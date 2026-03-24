using API_ColegSystem.Clases_logica;
using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.DTOs.DTOs_Modificar;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Services
{
    public class ServiceHorarioColegio : IHorarioColegio
    {
        private readonly ColegContext _context;

        public ServiceHorarioColegio(ColegContext context)
        {
            this._context = context;
        }

        //Modifica el horario de inicio y fin
        public async Task<bool> ModificarHoraColegio(DTOColegioHorarioCompleto Horario)
        {
            if (Comprobar.EsObjetoNulo(Horario)) { return false; }

            var HorarioModificar = await _context.Colegio_Horario.FirstOrDefaultAsync(i => i.Turno.ToLower().Trim() == Horario.Turno.ToLower().Trim());

            var Horas = new DTOHorarioColegioModificar();

            Comprobar.InyectarObjeto(Horario, Horas);
            Comprobar.InyectarObjeto(Horas, HorarioModificar);
            
            await _context.SaveChangesAsync();
            return true;
        }

        //Obtener el horario mediante el turno
        public async Task<DTOColegioHorarioCompleto> ObtenerHorario(string Turno)
        {
            var horario = await _context.Colegio_Horario.Where(i => i.Turno.ToLower().Trim() == Turno.ToLower().Trim())
                                                        .Select(i=> new DTOColegioHorarioCompleto { Turno = i.Turno, Hora_inicio = i.Hora_inicio, Hora_final = i.Hora_final })
                                                        .FirstOrDefaultAsync();
            return horario;
        }

        //Da todos los horarios Matutino y Vespertino
        public async Task<List<DTOColegioHorarioCompleto>> ObtenerTodosHorario()
        {
            return await _context.Colegio_Horario.Select(i=> new DTOColegioHorarioCompleto { Turno = i.Turno, Hora_inicio = i.Hora_inicio, Hora_final = i.Hora_final}).ToListAsync();
        }
    }
}

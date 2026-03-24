using API_ColegSystem.Clases_logica;
using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using API_ColegSystem.Validaciones;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Services
{
    public class ServiceCorreoTutor : ICorreoTutor
    {
        private readonly ColegContext _context;

        public ServiceCorreoTutor(ColegContext context)
        {
            this._context = context;
        }

        public async Task<bool> ModificaCorreoTutor(DTOCorreoTutorCompleto Tutor, string NombreEstudiante)
        {
            //Obtengo el id del estudiante
            var id_estudiante = await _context.Estudiantes.Where(i => i.Nombre.ToLower().Trim() == NombreEstudiante.ToLower().Trim())
                                                           .Select(i => i.IdEstudiante).FirstOrDefaultAsync();
            
            if(id_estudiante == null) { return false; }

            //Busca el tutor
            var TutorEncontrado = await _context.CorreoTutor.Where(i => i.IdEstudiante == id_estudiante).FirstOrDefaultAsync();

            // Verifico que el correo y el nombre tengan formato correcto si no son nulos
            if ((!string.IsNullOrWhiteSpace(Tutor.Correo) && !ValidacionGeneral.EsEmail(Tutor.Correo)) ||
                 (!string.IsNullOrWhiteSpace(Tutor.NombreTutor) && !ValidacionGeneral.EsNombreCorrecto(Tutor.NombreTutor)))
            {
                return false; 
            }
            //Inyecto todo los elementos
            Comprobar.InyectarObjeto(Tutor, TutorEncontrado);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

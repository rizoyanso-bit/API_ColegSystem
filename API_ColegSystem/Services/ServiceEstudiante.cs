using API_ColegSystem.Clases_logica;
using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.DTOs.DTOs_Modificar;
using API_ColegSystem.DTOs.DTOs_Simples;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using API_ColegSystem.Validaciones;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Services
{
    public class ServiceEstudiante : IEstudiante
    {
        private readonly ColegContext _context;

        public ServiceEstudiante(ColegContext context)
        {
            this._context = context;
        }

        public async Task<DTOEstudianteCompleto> ObtenerEstudiante(string NombreEstudiante)
        {
            var Estudiante = await _context.Estudiantes.AsNoTracking().FirstOrDefaultAsync(i => i.Nombre.ToLower().Trim() == NombreEstudiante.ToLower().Trim());
            if(Estudiante == null) { return null; } //No existe el estudiante
            var Tutor = await _context.CorreoTutor.AsNoTracking().FirstOrDefaultAsync(i=> i.IdEstudiante == Estudiante.IdEstudiante); //Obtenemos El correo tutor

            var Nivel = await _context.TblNivelAcademicos.AsNoTracking().Where(i => i.IdTblNivelAcademico == Estudiante.IdTblNivelAcademico).Select(i=> i.Nombre).FirstOrDefaultAsync();
            var grado = await _context.Grados.AsNoTracking().Where(i => i.IdGrado == Estudiante.IdGrado).Select(i=> i.Nombre).FirstOrDefaultAsync();
            var grupo = await _context.Grupos.AsNoTracking().Where(i => i.IdGrupo == Estudiante.IdGrupo).Select(i=> i.Nombre).FirstOrDefaultAsync();
            //Arriba obtego los nombres de Nivel academico, Grado y Grupo
            var MostrarEstudiante = new DTOEstudianteCompleto()
            {
                NivelAcademico = Nivel,
                Grado = grado,
                Grupo = grupo,
                Nombre = Estudiante.Nombre,
                Genero = Estudiante.Genero,
                Correo = Tutor.Correo,
                NombreTutor = Tutor.NombreTutor,
                Parentesco = Tutor.Parentesco
            };

            return MostrarEstudiante;
        }


        //Actualmente esta modificado a un 1:1 entre Estudiante y correoTutor despues debo ponerlo en un 1:N (Un correoTutor debe tener muchos estudiantes)
        public async Task<bool> CrearEstudiante(DTOEstudianteCompleto Estudiante)
        {
            if (await _context.Estudiantes.AnyAsync(i => i.Nombre.ToLower().Trim() == Estudiante.Nombre.ToLower().Trim())
                || !ValidacionGeneral.EsNombreCorrecto(Estudiante.Nombre)
                || !ValidacionGeneral.EsNombreCorrecto(Estudiante.NombreTutor)
                || !ValidacionGeneral.EsEmail(Estudiante.Correo)) { return false; } //Existe el estudiante o el nombre del tutor o estudiante tienen mal formato

            var Id_Nivel = await _context.TblNivelAcademicos
                .Where(i => i.Nombre.ToLower().Trim() == Estudiante.NivelAcademico.ToLower().Trim()) //obtengo id
                .Select(i=> i.IdTblNivelAcademico)
                .FirstOrDefaultAsync();  

            var idGrado = await _context.Grados
                .Where(i => i.Nombre.ToLower().Trim() == Estudiante.Grado.ToLower().Trim()) //Obtengo id
                .Select(i => i.IdGrado) // solo el ID
                .FirstOrDefaultAsync();

            var idGrupo = await _context.Grupos
                .Where(i => i.Nombre.ToLower().Trim() == Estudiante.Grupo.ToLower().Trim() && i.IdGrado == idGrado) //Obtengo id
                .Select(i => i.IdGrupo) // solo el ID
                .FirstOrDefaultAsync();

            if (idGrado == null || idGrupo == null || Id_Nivel == null) { return false; }   //Si ambos o uno es null es que algun dato es incorrecto


            var NuevoEstudiante = new Estudiante()
            {
                IdTblNivelAcademico = Id_Nivel,
                IdGrado = idGrado,
                IdGrupo = idGrupo,
                Nombre = Estudiante.Nombre.Trim(),
                Genero = Estudiante.Genero.Trim(),
                CorreoTutorNavegacion = new CorreoTutor()
                {
                    Correo = Estudiante.Correo.Trim(),
                    NombreTutor = Estudiante.NombreTutor.Trim(),
                    Parentesco = Estudiante.Parentesco.Trim()
                }
            };

            _context.Estudiantes.Add(NuevoEstudiante);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> EliminarEstudiante(string Nombre)
        {
            // Buscar estudiante por nombre (normalizado)
            var estudiante = await _context.Estudiantes
                                           .FirstOrDefaultAsync(e => e.Nombre.ToLower().Trim() == Nombre.ToLower().Trim());

            if (estudiante == null) { return false; } // No existe

            // Eliminar estudiante
            _context.Estudiantes.Remove(estudiante);

            await _context.SaveChangesAsync();

            return true;
        }
        
        public  async Task<bool> ModificarEstudiante(DTOEstudianteTransferencia Estudiante, string NombreEstudiante)
        {
            int? Id_Nivel = null;
            int? idGrado = null;
            int? idGrupo = null;
            // Buscar estudiante por nombre (normalizado)
            var estudiante = await _context.Estudiantes
                                           .FirstOrDefaultAsync(e => e.Nombre.ToLower().Trim() == NombreEstudiante.ToLower().Trim());

            if (estudiante == null) { return false; } // No existe
            if(Estudiante.NuevoNombre != null)
            {
                if(await _context.Estudiantes.AnyAsync(i => i.Nombre.ToLower().Trim() == Estudiante.NuevoNombre.ToLower().Trim())) { return false; } //El nombre nuevo ya esta en uso
            }

            if(Estudiante.NivelAcademico != null)
            {
                Id_Nivel = await _context.TblNivelAcademicos
               .Where(i => i.Nombre.ToLower().Trim() == Estudiante.NivelAcademico.ToLower().Trim()) //obtengo id
               .Select(i => i.IdTblNivelAcademico)
               .FirstOrDefaultAsync();

            }

            if(Estudiante.Grado != null)
            {
                idGrado = await _context.Grados
                    .Where(i => i.Nombre.ToLower().Trim() == Estudiante.Grado.ToLower().Trim()) //Obtengo id
                    .Select(i => i.IdGrado) // solo el ID
                    .FirstOrDefaultAsync();

            }
            
            if(Estudiante.Grupo != null)
            {
                idGrupo = await _context.Grupos
                    .Where(i => i.Nombre.ToLower().Trim() == Estudiante.Grupo.ToLower().Trim() && i.IdGrado == idGrado) //Obtengo id
                    .Select(i => i.IdGrupo) // solo el ID
                    .FirstOrDefaultAsync();

            }

            // Caso 1: Nivel es obligatorio si hay grado y grupo
            if (Id_Nivel == 0 && (idGrado != 0 || idGrupo != 0))
            {
                    return false;
            }

                // Caso 2: Grado y grupo también deben existir si hay nivel
            if (Id_Nivel != 0 && (idGrado == 0 || idGrupo == 0))
            {
                    return false;
            }
            
            

            var ModEstudiante = new DTOEstudianteModificar() //Paso todos los datos aunque sean null ya que el 
            {                                               //Metodo "InyectarObjeto" no inyecta los objetos null
                IdTblNivelAcademico = Id_Nivel,
                IdGrado = idGrado,
                IdGrupo = idGrupo,
                Nombre = Estudiante.NuevoNombre,
                Genero = Estudiante.NuevoGenero
            };


            Comprobar.InyectarObjeto(ModEstudiante, estudiante);

            await _context.SaveChangesAsync();
            return true;

        }
    }
}
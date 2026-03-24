using API_ColegSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Validaciones
{
    public class ValidarExistencia
    {
        //Verifica si existen grupos en un nivel academico concreto
        public static async Task<bool> ExisteGrupoEnNivelAcademico(int id_nivelAcademico , ColegContext _context)
        {
            var GradosCompleto = await _context.GRADOS_COMPLETO.Where(i=> i.Id == id_nivelAcademico).Select(i=> i.Id).ToListAsync();

            return GradosCompleto.Any(i=> _context.Grupos.Select(i=> i.IdGrado).ToList().Contains(i));
        }

        //Comprueba si todos los grupo ya existe en la BD
        public static bool ExisteGrupoS(int id_grado, List<string> nombre_grupo, ColegContext _context)
        {
            //Comprueba que todos los grupos existan en el grado especificado
            var resul= nombre_grupo.All(no=> _context.Grupos.Where(n=> n.IdGrado == id_grado).Select(n=> n.Nombre).Contains(no)); 
            if(resul == null || resul == false)
            {
                return false;
            }

            return resul;
        }

        

        //Comprueba si un grupo ya existe en la BD
        public static async Task<bool> ExisteGrupo(int id_grado, string nombre_grupo, ColegContext _context)
        {
            //Comprueba que el grupo exista en el grado especificado
            var resul =await _context.Grupos.Where(i=> i.IdGrado == id_grado).Select(n=> n.Nombre).ContainsAsync(nombre_grupo);
            if (resul == null || resul == false)
            {
                return false;
            }

            return resul;
        }

        //Existe docente
        public static async Task<TblUsuarioDocente> ExisteDocente(string Docente, ColegContext _context)
        {
            var DocenteEncontrado = await _context.TblUsuarioDocentes.FirstOrDefaultAsync(i => i.Nombre.ToLower().Trim() == Docente.ToLower().Trim()); //Busco el docente
            if(DocenteEncontrado == null) { return null; } //No existe el docente devuelve null
            return DocenteEncontrado; //Devuelve el docente
        }

    }
}

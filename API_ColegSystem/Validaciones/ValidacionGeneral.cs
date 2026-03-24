using API_ColegSystem.Models;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace API_ColegSystem.Validaciones
{
    public class ValidacionGeneral
    {

        public static bool EsContraseñaSegura(string contraseña)
        {
            if (string.IsNullOrEmpty(contraseña) || contraseña.Length < 8)
            {
                return false;
            }
            return true;
        }

        //Comprueba que el email tenga un formato correcto
        public static bool EsEmail(string email)
        {
            try
            {
                if (string.IsNullOrEmpty(email)) { return false; }
                
                var correo = new MailAddress(email);
                return correo.Address == email;
            }
            catch
            {
                return false;
            }
        }

        //Comprueba que el nombre sea correcto, es decir, que no tenga numeros, que no sea nulo y que su longitud sea > 3 y < 50
        public static bool EsNombreCorrecto(string nombre)
        {
            if (string.IsNullOrEmpty(nombre) || nombre.Length < 2 || nombre.Length > 50 || nombre.Any(char.IsDigit))
            {
                return false;
            }

            return true;
        }

        //Comprueba si existe el nivel acedemico enviado
        public async static Task<bool> ExisteNivelAcademico(List<string> niveles, ColegContext _context)
        {
            int c = 0;
            var NivelesExistentes = await _context.TblNivelAcademicos.Select(n=> n.Nombre).ToListAsync();
            foreach (var item in NivelesExistentes)
            {
                foreach (var ni in niveles)
                {
                    if(item == ni)
                    {
                        c++;
                        if(c == niveles.Count) { return true; }
                        break;

                    }
                }
            }

            return false;
        }

        //Comprueba si existe el colegio enviado por id
        public async static Task<bool> ExisteColegio(int id,  ColegContext _context)
        {
            var coleg = await _context.TblColegios.FindAsync(id);
            if(coleg == null) { return false; }
            return true;
        }

        //Comprueba si existe el colegio enviado por nombre
        public async static Task<bool> ExisteColegio(string nombre, ColegContext _context)
        {
            var coleg = await _context.TblColegios.AnyAsync(n=> n.Nombre.ToLower() == nombre.ToLower());
            if (coleg == false) { return false; }
            return true;
        }

        //Valida todas las celdas de una columna si tienen el formato de hora
        public static bool ColumnaHoraEsValida(IXLRange Columna)
        {
            int indiceF = 0;

            foreach (var item in Columna.Cells())
            {
                if (item.Address.RowNumber <= indiceF) continue;

                Console.WriteLine($"Celda {item.Address}: {item.GetFormattedString()}");

                if (item.IsMerged())
                {
                    var CeldaFinal = item.MergedRange();
                    indiceF = CeldaFinal.LastRow().RowNumber();

                    if (!EsHoraValida(item)) return false;
                    continue;
                }

                if (!EsHoraValida(item)) return false;
            }

            return true;
        }


        private static bool EsHoraValida(IXLCell celda)
        {
            // Intenta convertir el valor a DateTime
            if (celda.TryGetValue(out DateTime hora))
            {
                // Opcional: puedes validar que esté dentro de un rango horario
                return true;
            }

            // Alternativa: si el valor es texto, intenta parsearlo como hora
            var texto = celda.GetValue<string>()?.Trim();
            if (TimeSpan.TryParse(texto, out var tiempo))
            {
                return true;
            }

            return false;
        }


        

    }


}

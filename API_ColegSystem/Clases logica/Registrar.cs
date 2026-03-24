using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Models;
using API_ColegSystem.Validaciones;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace API_ColegSystem.Clases_logica
{
    public class Registrar
    {
        //Esto servira para que los grupos esten nombrados con las letras del abc 
        private static readonly List<string> _ABC = new List<string>()
        {
            "A","B","C","D","E","F","G","H","I","J","K","L","M","N","Ñ","O","P","Q","R",
            "S","T","U","V","W","X","Y","Z"
        };

        //Registrar grupos
        public static async Task<ActionResult<string>> RegistrarGrupos(List<DTOGruposTransferencia> Grupos, ColegContext _context)
        {
            var GruposAgregadosCorrectamente = new List<(int id_grupo, string nombre)>();
            //Voy a validar si ya existen un
            foreach (var grupo in Grupos)
            {
                //La lista contiene los nombres de los grupos en mayuscula 
                //Del actual grupo
                List<string> nombresGrupos = new List<string>();
                nombresGrupos.AddRange(grupo.Grupos.Where(n => _ABC.Contains(n.GrupoNombre.ToUpper())).Select(n => n.GrupoNombre.ToUpper().Trim()).ToList());//Si la letra del grupo no esta en el abecedario, se omite

                if (nombresGrupos.Count == 0) { continue; } //Si no hay nombres validos, se omite

                //Se agregan los grupos
                
                    foreach (var grup_agregar in grupo.Grupos)
                    {
                        var GrupoRegistrar = new Grupo()
                        {
                            IdGrado = grupo.IdGrado,
                            Nombre = grup_agregar.GrupoNombre,
                            CapacidadMaxima = grup_agregar.CapacidadMaxima,
                            FechaCreacion = DateTime.Now,
                            Activo = true,
                            CapacidadTotal_Grupo = new CapacidadTotal_Grupo
                            {
                                Total = 0
                            }
                        };
                        
                        await _context.Grupos.AddAsync(GrupoRegistrar);
                    }

                //Validar si el grupo ya existe es decir ningun grupo debe estar registrado si hay almenos uno que ya exista se salta la iteracion
                if (ValidarExistencia.ExisteGrupoS(grupo.IdGrado, nombresGrupos, _context)) { continue; } //Si el grupo ya existe, se omite

                GruposAgregadosCorrectamente.Add((grupo.IdGrado, $"{string.Join(", ", nombresGrupos)}"));

                

                await _context.SaveChangesAsync();
            }

            if (GruposAgregadosCorrectamente.Count == 0)
            {
                return null;
            }

            return $"Grupos agregados correctamente: \r\n{string.Join(" | ", GruposAgregadosCorrectamente.Select(g => $"Grado ID: {g.id_grupo} -> Grupos: {g.nombre}"))}";
        }

        public static async Task<ActionResult<string>> RegistrarCapacidad_Grupos(Dictionary<int, List<(string nombre, int capacidad)>> Capacidad_grupos, ColegContext _context)
        {
            //este contador dira cuantos grupos se han actualizado correctamente
            int c = 0;
            //Vamos a recorrer el diccionario por cada registro de grado es decir estaremos recorriendo la cantidad de grados que se quieran actualizar
            foreach (var grupo in Capacidad_grupos)
            {
                //Obtengo la lista de capacidades del grado actual, filtrando los valores nulos o 0
                var capacidades = grupo.Value.Where(c=> c.capacidad > 0 && c.capacidad != null).Select(i=> new {i.nombre, i.capacidad }).ToList();

                //compruebo que la lista de capacidades tenga almenos un valor
                if ( capacidades.Count< 1 || capacidades == null) { continue; }

                //Busco y actualizo la capacidad de cada grupo
                //Recorro la lista de capacidades del grado actual
                foreach (var item in capacidades)
                {
                    //Busco el grupo en el grado especificado y nombre especifico
                    var grupoEncontrado = await _context.Grupos.Where(g => g.IdGrado == grupo.Key && g.Nombre.ToUpper() == item.nombre.ToUpper()).FirstOrDefaultAsync();

                    if (grupoEncontrado == null) { continue; }
                    //Actualizo la capacidad maxima del grupo encontrado
                    c++;
                    grupoEncontrado.CapacidadMaxima = item.capacidad;
                    await _context.SaveChangesAsync();

                }
    
            }
            //Retornna null si es que ningun grupo se actualizo
            if (c == 0) { return null; }

            return "Capacidad maxima agregada correctamente";

        }

        
    }
}

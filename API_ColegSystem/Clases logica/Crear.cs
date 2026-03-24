using API_ColegSystem.DTOs.DTOs_Simples;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Clases_logica
{
    public class Crear
    {
        private static readonly string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        //Este metodo crea una lista de los grupos por nivel academico, cada elemento sera un grado de la coleccion
        //tendra un grupo que se creara por default con un nombreGrupo ="A" y una capacidad maxima = null
        public static async Task<List<DTOGruposTransferencia>> CrearGruposNivelDefault(string nivelAcademico, ColegContext _context, string nombreGrupo = "A")
        {
            //Creo el DTO para registrar los grupos por defecto
            var Grupo_registrar = new List<DTOGruposTransferencia>();

            //Registro los grupos por defecto para el nivel academico asignado (grupo "A" para cada grado del nivel academico)
            var Id_Grados = await _context.GRADOS_COMPLETO.Where(n => n.Nivel_academico.ToLower() == nivelAcademico.ToLower()).Select(i => i.Id).ToListAsync();

            //Recorro la lista de los id de los grados obtenidos para agregarlos al DTO de grupos a registrar
            foreach (var ID in Id_Grados)
            {
                //Todos los grupos por defecto tendran el nombre "A"
                //Se crearan los grupos por defecto de los niveles academicos respectivos
                Grupo_registrar.Add(new DTOGruposTransferencia()
                {
                    IdGrado = ID,
                    Activo = true,
                    Grupos = new List<DTOGrupoSimple>()
                    {
                       new DTOGrupoSimple()
                       {
                         GrupoNombre = nombreGrupo,
                         
                       }
                    }
                });

            }

            //Envio lista. Esta lista se tiene que enviar al metodo "Registrar.RegistrarGrupos()"
            return Grupo_registrar;
        }

        //Generamos contraseñas aleatorias
        public static string GenerarContraseña(string nombre = "")
        {
            //El rango determina la cantidad de caracteres aleatorios que tendra la contraseña
            int rango = 9;
            int Longitudnombre = 5;
            string NuevoNombre = "";
            if (!string.IsNullOrEmpty(nombre))
            {
                foreach (var item in nombre)
                {
                    if (!char.IsWhiteSpace(item)) { NuevoNombre += item; }
                }

                rango = 4; 
                if(NuevoNombre.Length < 5) { Longitudnombre = NuevoNombre.Length; }            
            }

            //Aqui almaceno la contraseña generada
            string contraseñaGenerada = "";
            //La contraseña tendra una longitud de 10 caracteres

            contraseñaGenerada = new string(Enumerable.Range(0, rango).Select(_ => caracteres[Random.Shared.Next(36)]).ToArray());

            //Si se proporciona un nombre, se agregan los primeros 5 caracteres del nombre en mayusculas al inicio de la contraseña
            if (!string.IsNullOrEmpty(NuevoNombre))
            {

                contraseñaGenerada = NuevoNombre.Substring(0, Longitudnombre).ToUpper() + contraseñaGenerada;
            }

            return contraseñaGenerada;
        }

        //Agrego a un nivel academico un docente
        
    }
}

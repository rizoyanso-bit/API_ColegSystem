using API_ColegSystem.Clases_logica;
using API_ColegSystem.Correo;
using API_ColegSystem.Correo.Mensajes_Default;
using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Simples;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using API_ColegSystem.Validaciones;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace API_ColegSystem.Services
{
    public class ServiceAdministrador: IAdministrador
    {
        private ColegContext _context;
        private ICorreoEmail _correo;

        public ServiceAdministrador(ColegContext context, ICorreoEmail email)
        {
            this._context = context;
            this._correo = email;
        }


        //Obtener todos los administradores ¡OJO! Solo el nombre y correo
        public async Task<List<DTOAdministradorSimple>> ObtenerAdministradores()
        {
            var Admins = await _context.TblUsuarioAdministradors.AsNoTracking().Select(e => new DTOAdministradorSimple { Nombre = e.Nombre, Correo = e.Correo }).ToListAsync();
            return Admins;
        }

        //Buscar administradores por nombre o todos
        public async Task<List<TblUsuarioAdministrador>> GetAdministrador(string? nombre = null, string? total = null)
        {
            if(total != null)
            {
                return await _context.TblUsuarioAdministradors.AsNoTracking().OrderByDescending(n=> n.Nombre).ToListAsync();
            }
            if(nombre != null)
            {

                var Admin = await _context.TblUsuarioAdministradors.AsNoTracking().Where(n => n.Nombre == nombre).OrderByDescending(n => n.Nombre).ToListAsync();
                if(Admin == null || Admin.Count == 0) { return null; }
                return Admin;
            }

            return null;
        }

        //Buscar administrador por id. Este metodo puede tanto eliminar el usuario encontrado como devolverlo (GET)
        public async Task<TblUsuarioAdministrador> BuscarAdministradorPorId(int id, string httpMetodo)
        {
            //Busca el administrador por su id
            var resultado = await _context.TblUsuarioAdministradors.FindAsync(id);

            if (resultado == null) { return null; }

            //Si el metodo http es DELETE, elimina el administrador
            //Si no es DELETE, no entra al if y devuelve el resultado
            if (httpMetodo == "DELETE")
            {
                //Se elimina usuario
                string nombre = resultado.Nombre.ToString();
                _context.TblUsuarioAdministradors.Remove(resultado);

                await _context.SaveChangesAsync();

            }

            //Envia el administrador encontrado
            return resultado;

        }


        //Elimina administrador por nombre

        public async Task<string> EliminarAdministradorPorNombre(string nombre)
        {
            var resultado = await _context.TblUsuarioAdministradors.FirstOrDefaultAsync(n=> n.Nombre.ToLower() == nombre.ToLower());
            if(resultado == null) { return null; }

            string nombre_admin = resultado.Nombre.ToString();

            _context.TblUsuarioAdministradors.Remove(resultado);

            await _context.SaveChangesAsync();

            return nombre_admin;
        }


        //Creacion de administradores
        public async Task<TblUsuarioAdministrador> RegistrarAdministrador(DTOAdministrador administrador)
        {
            if (await _context.TblUsuarioAdministradors.AnyAsync(n=> n.Nombre == administrador.Nombre))
            {
                return null;
            }

            //Aqui ve si el nombre es correcto su longitud es > 3 y < 50, no contiene espacios en blanco ni numeros
            if (ValidacionGeneral.EsNombreCorrecto(administrador.Nombre) == false ||! ValidacionGeneral.EsEmail(administrador.Correo)) 
            {
                return null;
            }

            var nuevoAdministrador = new TblUsuarioAdministrador
            {
                Nombre = administrador.Nombre.Trim(),
                Contraseña = administrador.Contraseña,
                Correo = administrador.Correo,
                FechaCreacion = DateTime.Now,
                Activo = true
            };

            await _context.TblUsuarioAdministradors.AddAsync(nuevoAdministrador);

            await _context.SaveChangesAsync();

            var CorreoNotificacion = new CorreoEnviar()
            {
                correoDestino = nuevoAdministrador.Correo,
                asunto = MensajesDefaultCorreo.AsuntoCredencialesDocente,
                cuerpo = MensajesDefaultCorreo.MensajeCredencialesDocente(nuevoAdministrador.Nombre, nuevoAdministrador.Contraseña)
            };

            var EnviarCorreo = await _correo.EnviarEmail(CorreoNotificacion);

            return nuevoAdministrador;

        }

        //Modificar administradores con PUT Y PATCH
        public async Task<TblUsuarioAdministrador> ActualizarAdministrador(DTOAdministradorCompleto administrador, string metodo_http, string NombreAdmin)
        {
            //valida si existe el administrador si es asi continua, sino devuelve null
            var administradorEncontrado = await _context.TblUsuarioAdministradors.Where(i=> i.Nombre == NombreAdmin).FirstOrDefaultAsync();

            if (administradorEncontrado == null)
            {
                return null;
            }

            //segun el metodo http que se envie, hace una cosa u otra
            switch (metodo_http)
            {
                case "PUT":

                    //Comprueba si el nombre es correcto, no es nulo y si el correo es correcto
                    if (ValidacionGeneral.EsNombreCorrecto(administrador.Nombre) == false || administrador.Nombre == null || ValidacionGeneral.EsEmail(administrador.Correo) == false)
                    {
                        return null;
                    }

                    Comprobar.InyectarObjeto(administrador, administradorEncontrado);

                    await _context.SaveChangesAsync();
                    return new TblUsuarioAdministrador
                    {
                        IdTblUsuarioAdministrador = administradorEncontrado.IdTblUsuarioAdministrador,
                        Nombre = administradorEncontrado.Nombre,
                        Contraseña = administradorEncontrado.Contraseña,
                        Correo = administradorEncontrado.Correo,
                        Activo = administradorEncontrado.Activo
                    };

                case "PATCH":
                    //Inyecta las propiedades no nulas del objeto administrador en el objeto administradorEncontrado
                    //Es decir, le inyectamos la informacion que queremos actualizar al registro que ya existe el que encontramos en BD
                    //Verifica que todos las propiedades del que desea actualizar no sean nulas si lo son devuelve null
                    
                    if (Comprobar.EsObjetoNulo(administrador) == true ) { return null; }
                    
                    if (administrador.Correo != null)
                    {
                        if (ValidacionGeneral.EsEmail(administrador.Correo.ToString()) == false) { return null; }
                    }

                    var inyectado_propiedades = new DTOAdministradorActualizar();
                    var propiedades_ = Comprobar.InyectarObjeto(administrador, inyectado_propiedades);

                    var resultado = Comprobar.InyectarObjeto(inyectado_propiedades, administradorEncontrado);

                    if (resultado == null) { return null; }

                    await _context.SaveChangesAsync();

                    //Devuelve el administrador actualizado
                    return new TblUsuarioAdministrador
                    {
                        IdTblUsuarioAdministrador = administradorEncontrado.IdTblUsuarioAdministrador,
                        Nombre = administradorEncontrado.Nombre,
                        Contraseña = administradorEncontrado.Contraseña,
                        Correo = administradorEncontrado.Correo,
                        Activo = administradorEncontrado.Activo
                    };

                    

                default:
                    return null;
            }

        }

        
    }
}

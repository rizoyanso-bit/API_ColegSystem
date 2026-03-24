using API_ColegSystem.Clases_logica;
using API_ColegSystem.Correo;
using API_ColegSystem.Correo.Mensajes_Default;
using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Completo;
using API_ColegSystem.DTOs.DTOs_Crear;
using API_ColegSystem.DTOs.DTOs_Modificar;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Models;
using API_ColegSystem.Services.Interfaces;
using API_ColegSystem.Validaciones;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.EntityFrameworkCore;

namespace API_ColegSystem.Services
{
    public class ServiceDocente : IDocente
    {
        private readonly ColegContext _context;
        private readonly ICorreoEmail _correoEmail;

        public ServiceDocente(ColegContext context , ICorreoEmail correoEmail)
        {
            this._context = context;
            this._correoEmail = correoEmail;
        }

        //Agregar Materias a docentes
        public async Task<bool> AgregarMateria(List<DTOMateriaAE> Materias, string Docente)
        {
            //Primero verifique que existe el docente
            var DocenteEncontrado = await ValidarExistencia.ExisteDocente(Docente, _context); //Obtengo el docente
            if (DocenteEncontrado == null) { return false; }  // Devuelve null si no existe el docente

            //Obtengo todos las materias
            var ListaMateria = Materias.Select(n => n.Nombre).ToList(); //Obtengo una lista de los materia
            var MateriasExistentes = await _context.TblMateria.Where(i => ListaMateria.Contains(i.Nombre)).ToListAsync(); //Obtengo una lista de las materias que si existen en la BD

            if(MateriasExistentes == null || MateriasExistentes.Count < 1) { return false; } //Se enviaron materias inexistentes

            var ListaRegistro = await _context.UsuarioDocenteMateria
                                           .Where(i => i.IdTblUsuarioDocente == DocenteEncontrado.IdTblUsuarioDocente)
                                           .Select(i => i.IdTblMateria)
                                           .ToHashSetAsync();

            //var ListaRegistro = await _context.UsuarioDocenteMateria.Where(i => i.IdTblUsuarioDocente == DocenteEncontrado.IdTblUsuarioDocente).ToListAsync(); //Obtengo los registros de UsuarioDocenteMateria
                                                                                                                                                               //Que pertenecen al usuario encontrado
            int ContadorAgregado = 0; //Indica cuantos niveles se agregaron
            int RefrescarContext = 0; //Refresca el traqueo del Context
            foreach(var item in MateriasExistentes) //Recorro la lista de las materias
            {
                if(ListaRegistro.Any(i=> i == item.IdTblMateria)) { continue; } //Ya existe la materia en los registros 

                var MateriaAgregada = new UsuarioDocenteMaterium() //Agrega la materia (Aun no esta en la BD)
                {
                    IdTblMateria = item.IdTblMateria,
                    IdTblUsuarioDocente = DocenteEncontrado.IdTblUsuarioDocente
                };

                _context.UsuarioDocenteMateria.Add(MateriaAgregada); //Agrego
                if(RefrescarContext == 3) //Si se han agregado 3 registro se refresca el tracker
                {
                    _context.ChangeTracker.Clear();
                    RefrescarContext = 0;
                }
                ContadorAgregado++;
                RefrescarContext++; //Aumenta
            }

            await _context.SaveChangesAsync(); //Guardo todo
            if(ContadorAgregado < 1) { return false; }
            return true;
        }

        //Eliminar Materias a docentes
        public async Task<bool> EliminarMateria(List<DTOMateriaAE> Materias, string Docente)
        {
            var DocenteEncontrado = await ValidarExistencia.ExisteDocente(Docente, _context); //Obtengo el docente
            if (DocenteEncontrado == null) { return false; }  // Devuelve null si no existe el docente
            
            var ListaMateria = Materias.Select(n => n.Nombre).ToList(); //Obtengo una lista de los materia
            var MateriasExistentes = await _context.TblMateria.Where(i => ListaMateria.Contains(i.Nombre)).ToListAsync(); //Obtengo una lista de las materias que si existen en la BD
            if (MateriasExistentes == null || MateriasExistentes.Count < 1) { return false; } //Se enviaron materias inexistentes
           
            // Traer todas las relaciones que coincidan con el docente y las materias existentes
            var materiasIds = MateriasExistentes.Select(m => m.IdTblMateria).ToList();

            var relacionesEliminar = await _context.UsuarioDocenteMateria
                                            .Where(i => i.IdTblUsuarioDocente == DocenteEncontrado.IdTblUsuarioDocente
                                            && materiasIds.Contains(i.IdTblMateria))
                                            .ToListAsync();

            // Si no hay nada que eliminar
            if (!relacionesEliminar.Any()) { return false; }
                
            // Eliminar en lote
            _context.UsuarioDocenteMateria.RemoveRange(relacionesEliminar);

            // Guardar cambios
            await _context.SaveChangesAsync();

            return true;

        }

        //Actualiza el nombre del docente segun lo que el administrador desee actualizar

        public async Task<string> ActualizarDocente_PorAdministrador(DTODocenteModificar_porAdmin DocenteMod)
        {
            //Validamos si existe el docente a actualizar en la BD
            var docenteEncontrado = await _context.TblUsuarioDocentes.FirstOrDefaultAsync(n => n.Nombre == DocenteMod.Nombre);
            if (docenteEncontrado == null) { return null; }
            //Validamos si el nuevo nombre es correcto
            var Modificacion = new DTODocenteModificarSimple() { NivelAcademico = DocenteMod.NivelAcademico, NuevoNombre = DocenteMod.NuevoNombre };
            //Es nulo es objeto que pasaron es decir no hay cambios que hacer
            if (Comprobar.EsObjetoNulo(Modificacion)) { return null; }

            string Mensaje = "";
            if(Modificacion.NuevoNombre != null)
            {
                //Validamos si el nombre es correcto
                if (!ValidacionGeneral.EsNombreCorrecto(DocenteMod.NuevoNombre)) { return null; }
                //Comprobamos si el nuevo nombre ya existe en la bd
                if (!await _context.TblUsuarioDocentes.AnyAsync(I => I.Nombre.ToLower().Trim() == Modificacion.NuevoNombre.ToLower().Trim()))
                {
                    //Agregar a la BD
                    //Actualizamos el nombre del docente
                    docenteEncontrado.Nombre = Modificacion.NuevoNombre;
                    await _context.SaveChangesAsync();

                    //Creamos el Cuerpo del Email notificando el cambio de nombre
                    var CorreoEnviar = new CorreoEnviar()
                    {
                        correoDestino = docenteEncontrado.Correo,
                        asunto = MensajesDefaultCorreo.AsuntoCambioNombreUsuario,
                        cuerpo = MensajesDefaultCorreo.MensajeCambioNombreUsuario(DocenteMod.Nombre, Modificacion.NuevoNombre)
                    };

                    //Enviamos el correo notificando el cambio de nombre al docente
                    var correo = _correoEmail.EnviarEmail(CorreoEnviar);
                    Mensaje = $"Nuevo nombre: {Modificacion.NuevoNombre} ";
                }

            }

            if(Modificacion.NivelAcademico != null) //Comprobamos si es null o no el nivel academico
            {
                if(await _context.TblNivelAcademicos.AnyAsync(i=> i.Nombre.ToLower().Trim() == Modificacion.NivelAcademico.ToLower().Trim()))
                {
                    //Obtenemos el id del nivel academico
                    var ID_nivel = await _context.TblNivelAcademicos.FirstOrDefaultAsync(i => i.Nombre.ToLower().Trim() == Modificacion.NivelAcademico.ToLower().Trim());
                    if(ID_nivel != null)
                    {
                        var NivelAnterior = new TblNivelAcademico();
                        //Obtenemos la relacion de nivel academico y docente y la borramos y creamos la nueva
                        var NivelDocente = await _context.DocenteNivel.Where(i => i.IdTblUsuarioDocente == docenteEncontrado.IdTblUsuarioDocente).FirstOrDefaultAsync();
                        if (NivelDocente != null)
                        {
                             NivelAnterior = await _context.TblNivelAcademicos.FirstOrDefaultAsync(i => i.IdTblNivelAcademico == NivelDocente.IdTblNivelAcademico);
                        } //<----ERROR }


                        if (NivelDocente != null)
                        {
                            //Si al final hay un registro de docente nivel es decir el docente esta asignado a un nivel este registro se borra para crear el nuevo
                            _context.DocenteNivel.Remove(NivelDocente);
                            await _context.SaveChangesAsync();
                        }

                        //Creamos el nuevo nivel academico
                        var NuevoDocenteNivel = new DocenteNivel()
                        {
                            IdTblNivelAcademico = ID_nivel.IdTblNivelAcademico,
                            IdTblUsuarioDocente = docenteEncontrado.IdTblUsuarioDocente
                        };

                        //Añadimos a la bd 
                        await _context.DocenteNivel.AddAsync(NuevoDocenteNivel);
                        await _context.SaveChangesAsync();
                        //Creamos el Cuerpo del Email notificando el cambio de nombre
                        
                        if(NivelDocente != null)
                        {
                            var CorreoEnviar = new CorreoEnviar()
                            {
                                correoDestino = docenteEncontrado.Correo,
                                asunto = MensajesDefaultCorreo.AsuntoCambioNivelAcademicoDocente,
                                cuerpo = MensajesDefaultCorreo.MensajeCambioNivelAcademicoDocente(docenteEncontrado.Nombre, Modificacion.NivelAcademico, NivelAnterior.Nombre)
                            };

                            //Enviamos el correo notificando el cambio de nombre al docente
                            var correo = _correoEmail.EnviarEmail(CorreoEnviar);

                        }
                        Mensaje += $"Nivel academico actualizado: {Modificacion.NivelAcademico}";
                    }

                }
            }

            if (string.IsNullOrEmpty(Mensaje)) { return null; }
            return Mensaje;
        }

        //Actualiza la informacion del docente segun lo que el docente desee actualizar
        public async Task<string> ActualizarDocente_PorDocente(string nombre, DTODocenteCompleto NuevaInfo)
        {
            //Creamos una lista de correos a enviar
            //Para notificar los cambios realizados
            List<CorreoEnviar> listaCorreos = new List<CorreoEnviar>();

            //Validamos si existe el docente a actualizar en la BD
            var docenteEncontrado = await _context.TblUsuarioDocentes.FirstOrDefaultAsync(n => n.Nombre == nombre);
            if (docenteEncontrado == null) { return null; }

            string MensajeActualizacion = "No se actualizo ningun dato del docente.";

            if (ValidacionGeneral.EsEmail(NuevaInfo.Correo)) 
            {
                docenteEncontrado.Correo = NuevaInfo.Correo;
                
                MensajeActualizacion = $"Se actualizo el correo a: {NuevaInfo.Correo}\n\r ";
                //Creamos el Cuerpo del Email notificando el cambio de correo
                var CorreoEnviarEmail = new CorreoEnviar()
                {
                    correoDestino = docenteEncontrado.Correo,
                    asunto = MensajesDefaultCorreo.AsuntoCambioCorreo,
                    cuerpo = MensajesDefaultCorreo.MensajeCambioCorreo(docenteEncontrado.Nombre, NuevaInfo.Correo)
                };
                //Agregamos el correo a la lista de correos a enviar
                listaCorreos.Add(CorreoEnviarEmail);

            }

            if (ValidacionGeneral.EsContraseñaSegura(NuevaInfo.Contraseña))
            {
                docenteEncontrado.Contraseña = NuevaInfo.Contraseña;
                if(MensajeActualizacion == "No se actualizo ningun dato del docente.")
                { 
                    MensajeActualizacion = $"\n\rSe actualizo la contraseña a: {NuevaInfo.Contraseña}";
                }
                else
                {
                    MensajeActualizacion += $"\n\rSe actualizo la contraseña a: {NuevaInfo.Contraseña}";
                }
                
                //Creamos el Cuerpo del Email notificando el cambio de contraseña
                var CorreoEnviarContraseña = new CorreoEnviar()
                {
                    correoDestino = docenteEncontrado.Correo,
                    asunto = MensajesDefaultCorreo.AsuntoCambioContraseña,
                    cuerpo = MensajesDefaultCorreo.MensajeCambioContraseña(docenteEncontrado.Nombre, NuevaInfo.Contraseña)
                };
                //Agregamos el correo a la lista de correos a enviar
                listaCorreos.Add(CorreoEnviarContraseña);

            }
            //Guardamos los cambios en la base de datos
            await _context.SaveChangesAsync();

            //Antes de enviar correos, verificamos si hay correos en la lista
            if (listaCorreos.Count > 0)
            {
                //Enviamos los correos notificando los cambios al docente
                foreach (var correo in listaCorreos)
                {
                    var envio = _correoEmail.EnviarEmail(correo);
                }
            }


            return MensajeActualizacion;
            
        }

        //Busca un docente en la base de datos por su nombre
        public async Task<DTODocenteTransferencia> BuscarDocente(string nombre)
        {
            //Validamos si existe el docente a buscar en la BD
            var docenteEncontrado = await _context.TblUsuarioDocentes.AsNoTracking().FirstOrDefaultAsync(n => n.Nombre == nombre);
            if (docenteEncontrado == null) { return null; }
            //Retornamos el docente encontrado en un DTO de transferencia
            return new DTODocenteTransferencia()
            {
                IdTblUsuarioDocente = docenteEncontrado.IdTblUsuarioDocente,
                Nombre = docenteEncontrado.Nombre,
                Correo = docenteEncontrado.Correo,
                Contraseña = docenteEncontrado.Contraseña
            };
        }

        //Elimina un docente de la base de datos por su nombre
        public async Task<string> EliminarDocente(string nombre)
        {
            //Validamos si existe el docente a eliminar en la BD
            var docenteEncontrado = await _context.TblUsuarioDocentes.FirstOrDefaultAsync(n => n.Nombre == nombre);
            if (docenteEncontrado == null) { return null; }
            _context.TblUsuarioDocentes.Remove(docenteEncontrado);
            await _context.SaveChangesAsync();

            return $"Se elimino el docente: {nombre}";
        }

        //Refistra nuevos docentes y genera las credenciales y las envia por WhatsApp
        public async Task<DTODocenteTransferencia> RegistrarDocente(DTODocenteCrear2 DocenteCrear)
        {
            //Validamos si es correcto el correo del docente a registrar
            if(!ValidacionGeneral.EsEmail(DocenteCrear.Correo) || ! ValidacionGeneral.EsNombreCorrecto(DocenteCrear.Nombre)) { return null; }

            //Verificamos que el docente no exista
            if (await _context.TblUsuarioDocentes.Select(n => n.Nombre).AnyAsync(n=> n.ToLower() == DocenteCrear.Nombre.ToLower() )) { return null; }

            //Verificamos que exista el nivel academico y obtenemos el id
            var id_nivel = await _context.TblNivelAcademicos.Where(i => i.Nombre.ToLower().Trim() == DocenteCrear.NivelAcademico.ToLower().Trim()).Select(i => i.IdTblNivelAcademico).FirstOrDefaultAsync();
            if(id_nivel == null) { return null; }

            //Generamos una contraseña aleatoria para el docente
            var contraseñaGenerada = Crear.GenerarContraseña(DocenteCrear.Nombre);

            //Creamos el nuevo docente
            var nuevoDocente = new TblUsuarioDocente()
            {
                Nombre = DocenteCrear.Nombre,
                Correo = DocenteCrear.Correo,
                Contraseña = contraseñaGenerada,
                FechaCreacion = DateTime.Now,
                DocenteNivelNavegacion = new DocenteNivel() { IdTblNivelAcademico = id_nivel}
            };

            

            //Lo agregamos a la base de datos
            await _context.TblUsuarioDocentes.AddAsync(nuevoDocente);
            await _context.SaveChangesAsync();

            //Creamos el Cuerpo del Email con las credenciales del docente
            var CorreoEnviar = new CorreoEnviar()
            {
                correoDestino = nuevoDocente.Correo,
                asunto = MensajesDefaultCorreo.AsuntoCredencialesDocente,
                cuerpo = MensajesDefaultCorreo.MensajeCredencialesDocente(nuevoDocente.Nombre, contraseñaGenerada)
            };
            //Enviamos el correo con las credenciales al docente
            var correo =_correoEmail.EnviarEmail(CorreoEnviar);
            //Retornamos el docente creado en un DTO de transferencia
            return new DTODocenteTransferencia()
            {
                IdTblUsuarioDocente = nuevoDocente.IdTblUsuarioDocente,
                Nombre = nuevoDocente.Nombre,
                Correo = nuevoDocente.Correo,
                Contraseña = contraseñaGenerada
            };
        }
    }
}

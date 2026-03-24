namespace API_ColegSystem.Correo.Mensajes_Default
{
    public class MensajesDefaultCorreo
    {
        public static string AsuntoCredencialesDocente = "ColegSystem - Credenciales de Acceso";
        public static string AsuntoFaltaClases = "ColegSystem - Notificación de Inasistencia del Estudiante";
        public static string AsuntoRecuperacionContraseña = "ColegSystem - Recuperación de Contraseña";
        public static string AsuntoCambioContraseña = "ColegSystem - Cambio de Contraseña";
        public static string AsuntoCambioCorreo = "ColegSystem - Cambio de Correo Electrónico";
        public static string AsuntoCambioNombreUsuario = "ColegSystem - Cambio de Nombre de Usuario";
        public static string AsuntoCambioNivelAcademicoDocente = "ColegSystem - Cambio de nivel academico a docente";

        public static string MensajeCambioNivelAcademicoDocente(string nombreUsuario, string nivelNuevo, string nivelAnterior)
        {
            return $"Hola {nombreUsuario},\n\n" +
                   "Queremos informarte que tu nivel académico ha sido actualizado en el sistema ColegSystem.\n\n" +
                   $"Nivel académico anterior: {nivelAnterior}\n" +
                   $"Nuevo nivel académico: {nivelNuevo}\n\n" +
                   "Este cambio refleja tu nueva asignación dentro de la plataforma.\n\n" +
                   "Saludos cordiales,\n" +
                   "Equipo ColegSystem";
        }

        public static string MensajeCambioNombreUsuario(string nombreUsuarioAnterior, string nombreUsuarioNuevo)
        {
            return $"Hola {nombreUsuarioNuevo},\n\n" +
                   "Te informamos que tu nombre de usuario ha sido actualizado exitosamente en el sistema ColegSystem.\n\n" +
                    $"Nombre de usuario anterior: {nombreUsuarioAnterior}\n" +
                    $"Nuevo nombre de usuario: {nombreUsuarioNuevo}\n\n" +
                   "Saludos cordiales,\n" +
                   "El equipo de ColegSystem :)";
        }

        public static string MensajeCambioCorreo(string nombreUsuario, string nuevoCorreo)
        {
            return $"Hola {nombreUsuario},\n\n" +
                   "Te informamos que tu dirección de correo electrónico ha sido actualizada exitosamente en el sistema ColegSystem.\n\n" +
                    $"Nuevo correo electrónico: {nuevoCorreo}\n\n" +
                   "Saludos cordiales,\n" +
                   "El equipo de ColegSystem :)";
        }

        public static string MensajeCambioContraseña(string nombreUsuario, string nuevaContraseña)
        {
            return $"Hola {nombreUsuario},\n\n" +
                   "Te informamos que tu contraseña ha sido cambiada exitosamente en el sistema ColegSystem.\n\n" +
                    $"Nueva contraseña: {nuevaContraseña}\n\n" +
                   "Saludos cordiales,\n" +
                   "El equipo de ColegSystem :)";
        }

        public static string MensajeRecuperacionContraseña(string nombreUsuario, string nuevaContraseña)
        {
            return $"Hola {nombreUsuario},\n\n" +
                   "Hemos recibido una solicitud para restablecer tu contraseña en el sistema ColegSystem. A continuación, encontrarás tu nueva contraseña temporal:\n\n" +
                   $"Nueva contraseña: {nuevaContraseña}\n\n" +
                   "Por favor, asegúrate de cambiar tu contraseña después de iniciar sesión para mantener la seguridad de tu cuenta.\n\n" +
                   "Saludos cordiales,\n" +
                   "El equipo de ColegSystem :)";
        }
        
        public static string MensajeCredencialesDocente(string nombreUsuario, string contraseñaGenerada)
        {
            return $"Hola {nombreUsuario},\n\n" +
                   "Se han creado tus credenciales de acceso al sistema ColegSystem. A continuación, encontrarás tu nombre de usuario y contraseña:\n\n" +
                   $"Nombre de usuario: {nombreUsuario}\n" +
                   $"Contraseña: {contraseñaGenerada}\n\n" +
                   "Por favor, asegúrate de cambiar tu contraseña después de tu primer inicio de sesión para mantener la seguridad de tu cuenta.\n\n" +
                   "¡Bienvenido a ColegSystem!\n\n" +
                   "Saludos cordiales,\n" +
                   "El equipo de ColegSystem :)";
        }

        public static string MensajeFaltaClases(string nombreEstudiante,string nombreTutor ,List<string> listaMaterias)
        {
            return $"Hola {nombreTutor},\n\n" +
                   $"Le informamos que el estudiante {nombreEstudiante} ha registrado inasistencia en las siguientes materias:\n\n" +
                   $"{string.Join("\n", listaMaterias)}\n\n" +
                   "Le recomendamos comunicarse con el estudiante para conocer los motivos y brindarle el acompañamiento necesario.\n\n" +
                   "Este mensaje ha sido generado automáticamente por el sistema ColegSystem.\n\n" +
                   "Saludos cordiales,\n" +
                   "El equipo de ColegSystem";

        }

    }
}

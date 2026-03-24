using API_ColegSystem.Models;
using API_ColegSystem.ProcedimientoAlmacenados;
using API_ColegSystem.Services.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace API_ColegSystem.Services
{
    public class ServicePlantillaExcel : IPlantillaExcel
    {

        public ColegContext _context;
        public ServicePlantillaExcel(ColegContext _context)
        {
            this._context = _context;
        }

        

        public byte[] GenerarHorarioExcel(string NivelAcademico, string Turno)
        {
            // creo el libro y sus hojas (dias)
            var ExcelBook = new XLWorkbook();

            //Se crean las hojas dependiendo de cuales son los dias que el colegio trabaja

            var DiasTrabajo = _context.Tbl_Dias.Where(a => a.Activo == true).Select(n => n.Dias).ToList(); //Cambiar asuncrono

            //Alamaceno las cantidad de hojas (dias) que tendra el documento em esta lista

            var DiasHojas = new List<IXLWorksheet>();

            foreach (var dias in DiasTrabajo) //Recorro para agregar las hojas
            {
                DiasHojas.Add(ExcelBook.Worksheets.Add(dias));

            }



            //Procedo a poner titulos y advertencias en el documento

            //Uso la hoja de Lunes
            var LunesHoja = DiasHojas[0];
            //Protejo todas las celdas
            DiasHojas[0].Cells().Style.Protection.Locked = true;
            DiasHojas[0].Protect("Coleg123");

            //Agrego advertencias
            /*LunesHoja.Cell("A1").Value = "No borrar celdas y hojas hechas por el sistema";
            LunesHoja.Cell("A2").Value = "Porfavor ingrese correctamente los datos";
            var A1 = LunesHoja.Cell("A1");
            var B1 = LunesHoja.Cell("B1");
            A1.Style.Fill.BackgroundColor = XLColor.FromHtml("#B03052");
            B1.Style.Fill.BackgroundColor = XLColor.FromHtml("#B03052");
            */
            //Agrego informacion
            string? NombreColegio = _context.TblColegios.Select(n => n.Nombre).FirstOrDefault();
            if (NombreColegio == null) { NombreColegio = "ColgSystem"; }


            //Nombre del colegio
            LunesHoja.Cell("A1").Value = "Colegio:";
            LunesHoja.Cell("B1").Value = NombreColegio;
            var A3 = LunesHoja.Cell("A1");
            var B3 = LunesHoja.Cell("B1");

            A3.Style.Fill.BackgroundColor = XLColor.FromHtml("#b7b89f");
            B3.Style.Fill.BackgroundColor = XLColor.FromHtml("#b7b89f");

            //Nivel academico
            LunesHoja.Cell("A2").Value = "Nivel Academico:";
            LunesHoja.Cell("B2").Value = NivelAcademico;
            var A4 = LunesHoja.Cell("A2");
            var B4 = LunesHoja.Cell("B2");

            A4.Style.Fill.BackgroundColor = XLColor.FromHtml("#b7b89f");
            B4.Style.Fill.BackgroundColor = XLColor.FromHtml("#b7b89f");

            //Nombre Horario
            LunesHoja.Cell("A3").Value = "Nombre Horario:";
            LunesHoja.Cell("B3").Value = "Agregar nombre (opcional)";
            var A5 = LunesHoja.Cell("A3");
            var B5 = LunesHoja.Cell("B3");

            LunesHoja.Cell("B3").Style.Protection.Locked = false;

            A5.Style.Fill.BackgroundColor = XLColor.FromHtml("#b7b89f");
            B5.Style.Fill.BackgroundColor = XLColor.FromHtml("#b7b89f");

            //Periodo escolar
            LunesHoja.Cell("A4").Value = "Ciclo escolar:";
            LunesHoja.Cell("B4").Value = "Indicar ciclo escolar aqui";
            var Ciclo = LunesHoja.Cell("A4");
            var CicloI = LunesHoja.Cell("B4");

            LunesHoja.Cell("B4").Style.Protection.Locked = false;

            Ciclo.Style.Fill.BackgroundColor = XLColor.FromHtml("#B7A3E3");
            CicloI.Style.Fill.BackgroundColor = XLColor.FromHtml("#B7A3E3");

            //Fecha de inicio
            LunesHoja.Cell("A5").Value = "Fecha Inicio:";
            var FechaInicio = LunesHoja.Cell("B5");
            FechaInicio.Value = DateTime.Now;
            FechaInicio.Style.DateFormat.Format = "yyyy-MM-dd"; //Ejemplo: 2025-11-02
            FechaInicio.Style.Fill.BackgroundColor = XLColor.FromHtml("#EBD9D1");
            var FechaI = LunesHoja.Cell("A5");
            FechaI.Style.Fill.BackgroundColor = XLColor.FromHtml("#EBD9D1");

            LunesHoja.Cell("B5").Style.Protection.Locked = false;

            //Fecha final
            LunesHoja.Cell("C5").Value = "Fecha Final:";
            var FechaFinal = LunesHoja.Cell("D5");
            FechaFinal.Value = DateTime.Now;
            FechaFinal.Style.DateFormat.Format = "yyyy-MM-dd"; //Ejemplo: 2025-11-02
            FechaFinal.Style.Fill.BackgroundColor = XLColor.FromHtml("#EBD9D1");
            var FechaF = LunesHoja.Cell("C5");
            FechaF.Style.Fill.BackgroundColor = XLColor.FromHtml("#EBD9D1");

            LunesHoja.Cell("D5").Style.Protection.Locked = false;

            //Dia
            var Dia = LunesHoja.Cell("A6");
            Dia.Value = "Dia";
            Dia.Style.Fill.BackgroundColor = XLColor.FromHtml("#A8BBA3");

            //Modulo
            var Modulo = LunesHoja.Cell("B6");
            Modulo.Value = "Modulo";
            Modulo.Style.Fill.BackgroundColor = XLColor.FromHtml("#A8BBA3");
            var CantidadModulo = _context.Modulos.Select(c => c.Cantidad).FirstOrDefault();

            //Docente
            var Docente = LunesHoja.Cell("C6");
            Docente.Value = "Docente";
            Docente.Style.Fill.BackgroundColor = XLColor.FromHtml("#F7F1DE");


            var resultado = _context.Set<PDocenteMateria_Nivel>()
                            .FromSqlRaw("EXEC PDocenteMateria_Por_Nivel @NIVEL = {0}", NivelAcademico.ToLower()).ToList();

            if (resultado == null || resultado.Count == 0)
            {
                return null;
            }

            var ListaDocente = resultado
                .Select(i => new { i.MATERIA, i.DOCENTE })
                .GroupBy(i => i.DOCENTE)
                .ToDictionary(g => g.Key, g => g.Select(m => m.MATERIA).ToList());


            //Tomar a que hora inician las clases dependiendo del turno que pasen (Matutino, Vespertino, Sabatino)

            var HoraInicioClases = _context.Colegio_Horario.Where(t => t.Turno.ToLower() == Turno.ToLower()) //Cambiar asuncrono
                                                                  .Select(t => t.Hora_inicio).FirstOrDefault(); //Cambiar asuncrono
                                                                                                                //Va ser la hora modificada. A ESTA LE SUMAREMOS LO QUE VALE UN MODULO
            var HoraModificada = HoraInicioClases;

            //Ahora que equivale cada modulo
            var HoraModulo = _context.Modulos.Select(n => n.Hora_Modulo).FirstOrDefault(); //Cambiar asuncrono

            int ContadorCelda = 7;
            int ContadorCeldaInicio = 7;

            //Hora de recreo
            var HoraRecreo = _context.Hora_Recesos.Join(
                _context.Colegio_Horario,
                Hr => Hr.Id_colegio_horario,
                Ch => Ch.Id_colegio_horario,
                (Hr, Ch) => new { Ch.Turno, Hr.Hora_inicio, Hr.Hora_final }
                ).Where(i => i.Turno.ToLower() == Turno.ToLower()).FirstOrDefault(); //Busco el recreo del turno correspondiente



            int minutos_recreo = ((HoraRecreo.Hora_final.Hour * 60) + HoraRecreo.Hora_final.Minute) - ((HoraRecreo.Hora_inicio.Hour * 60) + HoraRecreo.Hora_inicio.Minute);

            //int minutos_recreo = (HoraRecreo.Hora_inicio.Hour * 60)+ HoraRecreo.Hora_inicio.Minute - (HoraRecreo.Hora_final.Hour * 60)+ HoraRecreo.Hora_final.Minute; //Minutos que dura el recreo

            for (int i = 0; i < CantidadModulo; i++)
            {


                //Agregamos las horas y le sumamos la cantidad que vale cada modulo Ej: 45 minutos
                HoraModificada = HoraModificada.AddMinutes(HoraModulo);  //Cuando se ponga la opcion de establecer hora de receso 
                                                                         //El programa debe saltar las horas en dependencia de lo que dura un modulo
                                                                         // Por ejemplo: 7:00 inicia si yo le hago click a siguiente (para establecer la hora de receso
                foreach (var Docen in ListaDocente.Keys)                 // Me salatara a 7:45 porque a 7:45 y no a 7:15? por que configure que un modulo vale 45 minutos
                {  //Agregamos docentes al registro                      //Eso con la hora de inicio del receso para la hora final no tenemos esa restriccion
                    var Rdocente = LunesHoja.Cell($"C{ContadorCelda}");  //Pero eso si, Se deben bloquear las horas anteriores a la establecidad como la de inicio
                    Rdocente.Value = Docen;                              //Ejemplo: 10:00 inicia puedo terminar a las 11 si es que deseo pero no puedo regresarme a las 9 a.m
                                                                         //Agregamos las materias de cada docente
                    var DropdownMateria = LunesHoja.Cell($"F{ContadorCelda}");
                    var Validacion = DropdownMateria.CreateDataValidation();
                    DropdownMateria.Style.Fill.BackgroundColor = XLColor.FromHtml("#ECF4E8");

                    //Lista de materias que imparte el docente aactual
                    var ListaMateria = ListaDocente[Docen];

                    Validacion.List("\"" + string.Join(",", ListaMateria) + "\"");
                    Validacion.InCellDropdown = true;
                    Validacion.ShowErrorMessage = true;
                    Validacion.ErrorTitle = "Valor inválido";
                    Validacion.ErrorMessage = "Solo se permiten materias predefinidas.";
                    Validacion.ErrorStyle = XLErrorStyle.Stop;
                    
                    //Sumamos uno mas al contador
                    ContadorCelda++;
                }

                //Ahora agregamos la cantidad de modulos
                var RangVMod = LunesHoja.Range($"B{ContadorCeldaInicio}:B{ContadorCelda - 1}");
                RangVMod.Merge();
                RangVMod.Value = i + 1;
                RangVMod.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                //Compruebo que no sea la hora de recreo

                //Hora de inicio
                var RangHoraIn = LunesHoja.Range($"D{ContadorCeldaInicio}:D{ContadorCelda - 1}");
                RangHoraIn.Merge();
                // Por esta versión, convirtiendo TimeOnly a string para que ClosedXML lo acepte:
                RangHoraIn.Value = HoraInicioClases.ToString("HH:mm");
                RangHoraIn.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                //Hora final 
                var RangHoraFi = LunesHoja.Range($"E{ContadorCeldaInicio}:E{ContadorCelda - 1}");
                RangHoraFi.Merge();
                RangHoraFi.Value = HoraModificada.ToString("HH:mm");
                RangHoraFi.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;


                //Ahora la hora de inicio valdra lo mismo que la modificada
                HoraInicioClases = HoraModificada;

                ContadorCeldaInicio = ContadorCelda;

                //Saber si las horas coinciden
                if (HoraModificada.ToString("HH:mm") == HoraRecreo.Hora_inicio.ToString("HH:mm"))
                {
                    HoraInicioClases = HoraInicioClases.AddMinutes(minutos_recreo);
                    HoraModificada = HoraInicioClases;
                }

            }

            //Cubrimos el rango del dia
            var RangDia = LunesHoja.Range($"A{7}:A{ContadorCelda - 1}");
            RangDia.Merge();
            RangDia.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            RangDia.Style.Font.FontSize = 20;
            ///////


            //Hora inicio
            var HoraInicio = LunesHoja.Cell("D6");
            HoraInicio.Value = "Hora inicio";
            HoraInicio.Style.Fill.BackgroundColor = XLColor.FromHtml("#E1D0B3");


            //Hora final
            var HoraFinal = LunesHoja.Cell("E6");
            HoraFinal.Value = "Hora final";
            HoraFinal.Style.Fill.BackgroundColor = XLColor.FromHtml("#E1D0B3");


            //Materia
            var Materia = LunesHoja.Cell("F6");
            Materia.Value = "Materia";
            Materia.Style.Fill.BackgroundColor = XLColor.FromHtml("#F5E5E1");

            //Agregando los grupos y grados
            //Realizamos un INNER JOIN entre Grados - NivelAcademico y filtramos solamente los grados
            //Del nivel academico 
            var gruposPorGrado = _context.Grados
                .Join(_context.TblNivelAcademicos,
                 gn => gn.IdTblNivelAcademico,
                 nn => nn.IdTblNivelAcademico,
                 (gn, nn) => new { gn.IdGrado, GradoNombre = gn.Nombre, NivelNombre = nn.Nombre })
                .Join(_context.Grupos,
                   g => g.IdGrado,
                grup => grup.IdGrado,
                (g, grup) => new { g.GradoNombre, g.NivelNombre, NombreGrupo = grup.Nombre })
                .Where(x => x.NivelNombre.ToLower() == NivelAcademico.ToLower())
                .ToList(); // Ejecuta en base de datos

            // Ahora agrupa y ordena en memoria
            var Grado_grupo = gruposPorGrado
                .GroupBy(g => g.GradoNombre)
                .OrderBy(g => OrdenGrados.ContainsKey(g.Key) ? OrdenGrados[g.Key] : int.MaxValue)
                .ToDictionary(g => g.Key, g => g.Select(x => x.NombreGrupo).ToArray());

            //Cambiar asuncrono
            //Realizo un diccionario donde la key es el nombre de los grados y el value es un array con los nombres de sus grupos correspondientes
            //Salida: "7mo"=["A","B","C"]


            //Ahora si, voy a agregar los grados y grupos dentro del excel

            int contadorI = 0; //Contador iteracion la lista de letras (G - Z)
            int contadorColor = 0;

            int CFinal = 6; //Numero de celda final
            char ColInicio = letras[contadorI]; //Numero de columna inicio
            char ColFinal = letras[contadorI]; //Numero de columna final

            int FilaGrupo = 6; //Fila dondo iran todos los grupos
            int FilaGrado = 5; //Fila donde iran todos los grados



            foreach (var GG in Grado_grupo) // Recorro los grados
            {
                ColInicio = letras[contadorI]; // Columna inicial del grado actual

                foreach (var Gr in GG.Value) // Recorro los grupos
                {
                    ColFinal = letras[contadorI]; // Columna actual
                    
                    var GrupoG = LunesHoja.Cell($"{ColFinal}{FilaGrupo}");
                    GrupoG.Value = Gr;
                    GrupoG.Style.Fill.BackgroundColor = XLColor.FromHtml(coloresPastel[contadorColor]);
                    contadorI++;
                }

                // Ahora que ya recorriste los grupos, ColFinal es la última columna usada
                ColFinal = letras[contadorI - 1]; // Retrocedo una para cerrar el rango

                var RangGrado = LunesHoja.Range($"{ColInicio}{FilaGrado}:{ColFinal}{FilaGrado}");
                RangGrado.Merge();
                RangGrado.Value = GG.Key;
                RangGrado.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                RangGrado.Style.Fill.BackgroundColor = XLColor.FromHtml(coloresPastel[contadorColor]);

                contadorColor++;
            }

            //Procedo a desbloquear todas las celdas que se necesitan para asignar 
            var RangAsignar = LunesHoja.Range($"G{9}:{ColFinal}{ContadorCelda}");

            var validacion = RangAsignar.CreateDataValidation();
            validacion.Custom($@"COUNTIF($G$9:$G${ContadorCelda},""<>"")<=1");
            validacion.IgnoreBlanks = true;
            validacion.InCellDropdown = false;

            // Mensaje de error
            validacion.ShowErrorMessage = true;
            validacion.ErrorTitle = "Solo un dato permitido";
            validacion.ErrorMessage = "Ya existe un dato en esta fila. Elimina el anterior para ingresar otro.";

            RangAsignar.Style.Protection.Locked = false;

            string HoraActual = DateTime.Now.ToString("HH.mm.ss");

            //Ajustar columnas al contenido
            LunesHoja.Columns().AdjustToContents();
            LunesHoja.Columns("F").Width = 15;


            //Poner tamaño a las columnas
            LunesHoja.Columns("G", "Z").Width = 7;
            for (int i = 0; i < DiasHojas.Count; i++)
            {
                if (i == 0) continue;

                var destino = DiasHojas[i];

                // Copiar contenido
                LunesHoja.RangeUsed().CopyTo(destino.Cell(1, 1));

                // Copiar anchos de columnas
                for (int col = 1; col <= LunesHoja.LastColumnUsed().ColumnNumber(); col++)
                {
                    destino.Column(col).Width = LunesHoja.Column(col).Width;
                }

                // Copiar alturas de filas
                for (int fila = 1; fila <= LunesHoja.LastRowUsed().RowNumber(); fila++)
                {
                    destino.Row(fila).Height = LunesHoja.Row(fila).Height;
                }
            }



            foreach (var dia in DiasHojas)
            {
                var DiaHorario = dia.Range($"A{7}:A{ContadorCelda - 1}");
                DiaHorario.Value = dia.Name;
            }
            


            //Guarda en la ram como un array de bytes
            using var stream = new MemoryStream();
            ExcelBook.SaveAs(stream);
            return stream.ToArray(); // Devuelve el archivo como arreglo de bytes

        }

        public byte[] GenerarPlantillaDocente()
        {
            throw new NotImplementedException();
        }

        public byte[] GenerarPlantillaMateria()
        {
            throw new NotImplementedException();
        }



        //Contiene todas las letras de un excel estas inician de G porque sirven para generar los grados y grupos dianmicamente
        public static char[] letras = new char[] {'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S',
                                    'T', 'U', 'V', 'W', 'X', 'Y', 'Z'};

        public static string[] coloresPastel = new string[] {
                                                                "#FFB3BA", // Rosa pastel
                                                                "#FFDFBA", // Naranja pastel
                                                                "#FFFFBA", // Amarillo pastel
                                                                "#BAFFC9", // Verde menta
                                                                "#BAE1FF", // Celeste pastel
                                                                "#E6E6FA", // Lavanda
                                                                "#FADADD", // Rosa claro
                                                                "#D5F4E6", // Verde agua
                                                                "#E0BBE4", // Lila pastel
                                                                "#FFCCE5", // Rosa chicle
                                                                "#FDFD96", // Amarillo suave
                                                                "#C1F0F6", // Azul hielo
                                                                "#FEE1E8", // Rosa algodón
                                                                "#B5EAD7", // Verde suave
                                                                "#C7CEEA", // Azul lavanda
                                                                "#F6CED8", // Rosa coral pastel
                                                                "#F9F9F9", // Blanco humo
                                                                "#D0F0C0", // Verde té
                                                                "#FBE7C6", // Durazno pastel
                                                                "#C8E6C9", // Verde primavera
                                                                "#E3F2FD", // Azul cielo claro
                                                                "#F8BBD0", // Rosa bebé
                                                                "#DCEDC8", // Verde limón suave
                                                                "#FFF9C4", // Amarillo pálido
                                                                "#D1C4E9", // Lavanda grisácea
                                                                "#FFECB3", // Amarillo mantequilla
                                                                "#B2EBF2", // Azul piscina
                                                                "#F0F4C3", // Verde vainilla
                                                                "#FFCCBC", // Naranja melón
                                                                "#CFD8DC", // Gris azulado
                                                                "#FFE4E1", // Rosa niebla
                                                                "#E0FFFF", // Azul pálido
                                                                "#FFF0F5", // Rosa lavanda
                                                                "#F5F5DC", // Beige claro
                                                                "#F0FFF0", // Verde fantasía
                                                                "#F5DEB3", // Trigo pastel
                                                                "#E6E0F8", // Lavanda suave
                                                                "#F0F8FF", // Azul Alice
                                                                "#E0F7FA", // Azul claro tropical
                                                                "#F3E5F5"  // Rosa violeta pastel
                                                            };


        private static Dictionary<string, int> OrdenGrados = new Dictionary<string, int>
                                                                                                {
                                                                                                { "1er nivel", 1 },
                                                                                                { "2do nivel", 2 },
                                                                                                { "3er nivel", 3 },
                                                                                                { "1ro", 4 },
                                                                                                { "2do", 5 },
                                                                                                { "3ro", 6 },
                                                                                                { "4to", 7 },
                                                                                                { "5to", 8 },
                                                                                                { "6to", 9 },
                                                                                                { "7mo", 10 },
                                                                                                { "8vo", 11 },
                                                                                                { "9no", 12 },
                                                                                                { "10mo", 13 },
                                                                                                { "11vo", 14 }
                                                                                                };



    }
}

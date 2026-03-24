using API_ColegSystem.Clases_logica;
using API_ColegSystem.DTOs;
using API_ColegSystem.DTOs.DTOs_Simples;
using API_ColegSystem.DTOs.DTOs_Transferencia;
using API_ColegSystem.Models;
using API_ColegSystem.ProcedimientoAlmacenados;
using API_ColegSystem.Services.Interfaces;
using API_ColegSystem.Validaciones;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Linq;

namespace API_ColegSystem.Services
{
    public class ValidarCredenciales : IValidar
    {
        private readonly ColegContext _context;
        public ValidarCredenciales(ColegContext _context)
        {
            this._context = _context;
        }

        //Valida si las credenciales del administrador son correctas
        public async Task<bool> ValidarCredencialesAdministrador(DTOValidarTransferencia adminCredenciales)
        {
            if (adminCredenciales.nombre == null && adminCredenciales.contraseña == null) { return false; }
            if (!await _context.TblUsuarioAdministradors.AnyAsync(c=>c.Nombre == adminCredenciales.nombre && c.Contraseña == adminCredenciales.contraseña)) { return false; }
            return true;
        }

        //Valida si las credenciales del docente son correctas
        public async Task<bool> ValidarCredencialesDocente(DTOValidarTransferencia docenteCredenciales)
        {
            if (docenteCredenciales.nombre == null && docenteCredenciales.contraseña == null) { return false; }
            if (!await _context.TblUsuarioDocentes.AnyAsync(c => c.Nombre == docenteCredenciales.nombre && c.Contraseña == docenteCredenciales.contraseña)) { return false; }
            return true;
        }

        public async Task<ActionResult<bool>> ValidarHorarioExcel(IFormFile Horario)
        {
            var ListaGuardarBD = new List<HorarioConcreto>();
                if (Horario == null || Horario.Length == 0) { return null; }
                   
                using var stream = new MemoryStream();
                await Horario.CopyToAsync(stream);
                stream.Position = 0;
                Console.WriteLine("Copio al MemoryStream");

                using var ExcelHorario = new XLWorkbook(stream);
                Console.WriteLine("Creo el libro");
                //Agarro la ultima fila de Dia para saber en que fila terminan los datos
                var hojaG = ExcelHorario.Worksheet(1);

                //Busco el dia para poder encontrar hasta donde termina los registros
                var DiaC = hojaG.Cell("A7");
                if (! DiaC.Value.IsText) { return null; }
                var rango = DiaC.MergedRange();
                int UltimaFila =  rango.LastRow().RowNumber();
                Console.WriteLine("Busco donde terminan los registros");
                //Obtengo el nivel academico al que pertenece el horario
                var Nivel = hojaG.Cell("B2");
                 var NivelValor = Nivel.Value.ToString();
                 Console.WriteLine(NivelValor);
                if (! Nivel.Value.IsText) { return null; }

                var Grados_Grupo = await _context.VGrados_Grupo_Todos.Where(n => n.Nivel.ToLower() == NivelValor.ToLower()).ToListAsync();
                var GradosGrupo =  Grados_Grupo.GroupBy(n => n.Grado).ToDictionary(g => g.Key, g => g.Select(gu => gu.Grupo).ToList());
                if(GradosGrupo.Count < 1 || GradosGrupo == null) { return null; } //Si la lista de GradosGrupo es 0 entonces se modifico el nivel academico por ende retorna null
               
                //Traigo todos los docentes de la BD que pertenezcan al nivel academico
                 var DocentesNivel =  _context.Set<PDocenteMateria_Nivel>().FromSqlRaw("EXEC PDocenteMateria_Por_Nivel @NIVEL = {0}", NivelValor).ToList();
                 Console.WriteLine("Obtengo en diccionario grados y grupos");
                 var MateriasExistentes = await _context.TblMateria.ToDictionaryAsync(i => i.Nombre, i => i.IdTblMateria); //Obtengo el diccionario de los nombres de las materias mas sus ids
                 var MateriasExistentesz = await _context.TblMateria.Select(I=> I.Nombre.ToLower().Trim()).ToListAsync(); //Obtengo todas las materias con sus nombre e id
                 string UltimaColumna = ""; //Es la ultima columna

            //Verificamos si existe un horario para ese nivel academico
            var ExisteHorario = false;
            int IdNivel = await _context.TblNivelAcademicos.Where(i => i.Nombre.ToLower().Trim() == NivelValor.ToLower().Trim()).Select(i => i.IdTblNivelAcademico).FirstOrDefaultAsync();
            int IdHorarioGeneral = 0;
            try
            {
                IdHorarioGeneral = _context.HorarioGenerals.Where(i => i.IdTblNivelAcademico == IdNivel).Select(i=> i.IdHorarioGeneral).FirstOrDefault();
                if(IdNivel == 0 || IdHorarioGeneral == 0 || IdHorarioGeneral == null)
                {
                    ExisteHorario = false;
                }
                else
                {
                    ExisteHorario = true;
                }
                    
            }
            catch(NullReferenceException ex)
            {
                 ExisteHorario= false;
            }
               

            var CamposParaHorarioGeneral = new DTOCamposHorarioExcel(); 
            foreach (var hoja in ExcelHorario.Worksheets)
            {
                    //Console.WriteLine(UltimaFila);
                    //Console.WriteLine("Comienzo el foreach por cada hoja");
                    //Compruebo que estos datos tengan el formato correcto
                    var colegio = hoja.Cell("B1");
                    var Dia = hoja.Cell("A7");   
                    var Ciclo = hoja.Cell("B4"); //<--------
                    var FechaI = hoja.Cell("B5");//<-------
                    var FechaF = hoja.Cell("D5");//<-------
                    var Docentes = hoja.Range($"C7:C{UltimaFila}");
                    var HoraI = hoja.Range($"D7:D{UltimaFila}");
                    var HoraF = hoja.Range($"E7:E{UltimaFila}");
                    var Grados = hoja.Range($"G5:Z5");
                    var Grupo = hoja.Range($"G6:Z6");
                    var Materias = hoja.Range($"F7:F{UltimaFila}");
                    var NombreHorario = hoja.Cell("B3"); //<-------

                    CamposParaHorarioGeneral.NombreHorario = NombreHorario.Value.ToString();
                    CamposParaHorarioGeneral.PeriodoEscolar = Ciclo.Value.ToString();
                    if (FechaI.DataType == XLDataType.DateTime)
                    {
                        CamposParaHorarioGeneral.FechaInicio = DateOnly.FromDateTime(FechaI.GetDateTime());
                    }
                    if (FechaF.DataType == XLDataType.DateTime)
                    {
                        CamposParaHorarioGeneral.FechaFin = DateOnly.FromDateTime(FechaF.GetDateTime());
                    }
                    
                    //Console.WriteLine("Obtengo los datos importantes");
                    //Verifico que los docentes existan en la lista de los docentes que estan en la BD
                    foreach (var item in Docentes.Cells()) //------> quede por aqui
                    {    //Cuento cuantas veces aparece el docente en la lista de docentes que estan en la BD, claramente si no aparece ni una vez
                         //Es que no existe el docente en la BD, si es asi retorna null
                        Console.WriteLine(item.Value.ToString());
                        int CantidadAparicion = DocentesNivel.Count(i => i.DOCENTE.Contains(item.Value.ToString()));
                        if ( CantidadAparicion < 1 ){ return null; }
                    }
                    // Console.WriteLine("Verifico la columna de hora inicial");
                    //Verifico que la columa de hora inicial tenga el formato HH:mm

                    bool ValidarFechaInico = ValidacionGeneral.ColumnaHoraEsValida(HoraI);
                    if(ValidarFechaInico == false) { return null; }
                    
                    //Console.WriteLine("Verifico la columna de hora final");
                    //Verifico que la columna de hora final tenga el formato HH:mm

                    bool ValidarFechaFinal = ValidacionGeneral.ColumnaHoraEsValida(HoraF);
                    if(ValidarFechaFinal == false) { return null; }
                    //Console.WriteLine("Verificacion general");
                    if (!colegio.Value.IsText ||! Ciclo.Value.IsText ||! Dia.Value.IsText
                        ||! FechaI.Value.IsDateTime ||! FechaF.Value.IsDateTime ) { return null; }

                    //Verifica que existan los grados y grupos en la BD 
                    //Itera con la cantidad de grados que hay en la BD de acuerdo a su nivel academico
                    int ContadorGrado = 0;
                    int indexColumnafinal = 0;
                    //Console.WriteLine("Validamos el grado y grupo");
                    //Esta validacion aplica solamente a los grados que tengan unidas celdas
                    foreach (var item in Grados.Cells())
                    {
                        
                        if(item.Address.ColumnNumber <= indexColumnafinal) { continue; }

                        //En caso de que sean celdas unidas
                        if (item.IsMerged())
                        {
                            var Columnafinal = item.MergedRange();
                            var indexColumnaInical = item.Address.ColumnNumber;
                            indexColumnafinal = Columnafinal.LastCell().Address.ColumnNumber;
                            //Comprobamos que el grado este en la BD atravez del diccionario y que no este repetido el grado
                            //if(! GradosGrupo.ContainsKey(item.Value.ToString()) || GradosGrupo.Count(i=> GradosGrupo.ContainsKey(item.Value.ToString())) > 1) { return null; }

                            try
                            {
                                 if(GradosGrupo.TryGetValue(item.Value.ToString(), out List<string> value))
                                 {
                      //              Console.WriteLine("Existe el grado Merged");
                                    
                        //            Console.WriteLine($"Grado: {item.Value.ToString()}");
                                    var GrupoLimitado = hoja.Range(6, indexColumnaInical, 6, indexColumnafinal);
                                    foreach (var Gru in GrupoLimitado.Cells())
                                    {
                                        if (!GradosGrupo[item.Value.ToString()].Contains(Gru.Value.ToString())) { return null; }
                          //              Console.WriteLine(Gru.Value.ToString());
                                    }
                            //        Console.WriteLine("Sumar al contador");
                                    UltimaColumna = item.Address.ColumnLetter;
                                    ContadorGrado++;
                                    continue;

                                 }
                                continue;
                            }
                            catch
                            {
                                continue;
                            }


                            
                        }
                        //Console.WriteLine(item.Value.ToString()); 
                        //Esta validacion aplica a los grados que solo tengan una celda, es decir que no esten unido a otras
                        if (! GradosGrupo.ContainsKey(item.Value.ToString())) { continue; }
                        //Console.WriteLine($"Grado: {item.Value.ToString()}");
                        var GradonNumeroColumna = item.Address.ColumnNumber;
                        var GrupoDelGrado = hoja.Cell(6, GradonNumeroColumna);
                        
                        try
                        {
                            if (GradosGrupo.TryGetValue(item.Value.ToString(), out List<string> valorGrupo))
                            {
                                if(! valorGrupo.Contains(GrupoDelGrado.Value.ToString())) { return null; }
                                ContadorGrado++;
                                UltimaColumna = item.Address.ColumnLetter;
                          //      Console.WriteLine(string.Join(", ",GradosGrupo[item.ToString()]));
                            }
                            continue;
                        }
                        catch
                        {
                            continue;
                        }
                           
                    }

                    if(ContadorGrado != GradosGrupo.Keys.Count) { return null; }
                   // Console.WriteLine($"cantidad grados: {ContadorGrado}");

                    //Validar Materias

                    
                    foreach (var materia in Materias.Cells())
                    {
                       
                        
                        var nombreMateria = materia.Value.ToString().ToLower().Trim();
                        //Si el espacio esta en blanco salta la iteracion
                     //   Console.WriteLine("Materia : "+ nombreMateria);
                        if (string.IsNullOrEmpty(nombreMateria)) { continue; }
                        if (! materia.Value.IsText) { return null; }
                        var ExisteMateria = MateriasExistentesz.Contains(nombreMateria); //Ve si existe la materia 
                        if(ExisteMateria == false) { return null; }
                    //Console.Write("eXISTE");
                    }

                    //Console.WriteLine("Ultima columna " + UltimaColumna);





            }

            //----------Agregar Horario a la BD-----------
            //Seria un horario por nivel academico 
            //Recorremos cada hoja (Lunes, Martes, Miercoles...) y guardamos en la BD los registros

            //Creamos el horario general. Hacemos esto porque al crear un horario general obtenemos su ID que es proporcionado por la misma BD
            //Eso nos permitira asociar los siguientes horarios concretos a ese horario general creado recientemente

            Console.WriteLine("Existe horario? :"+ExisteHorario + " "+ IdHorarioGeneral);

            if (!ExisteHorario) //En caso que no existe el HorarioGeneral se crea uno nuevo
            {
                var HorarioGeneralGenerado = new DTOHorarioGeneralSimple()
                {
                    IdTblNivelAcademico = IdNivel,
                    NombreHorario = CamposParaHorarioGeneral.NombreHorario,
                    PeriodoEscolar = CamposParaHorarioGeneral.PeriodoEscolar,
                    FechaInicio = CamposParaHorarioGeneral.FechaInicio,
                    FechaFin = CamposParaHorarioGeneral.FechaFin,
                    FechaCreacion = DateTime.Now,
                    Activo = true
                };

                var NuevoHorarioGeneral = new HorarioGeneral();

                Comprobar.InyectarObjeto(HorarioGeneralGenerado, NuevoHorarioGeneral);

                await _context.HorarioGenerals.AddAsync(NuevoHorarioGeneral);
                await _context.SaveChangesAsync();

                IdHorarioGeneral = NuevoHorarioGeneral.IdHorarioGeneral;
            }

            //Console.WriteLine("Diccionarios");
            //---Hora crearemos horariosConcreto <------NO FUNCIONA
            string GradoNombre = "";
            string GrupoNombre = "";
            var GradosDic = await _context.Grados.ToDictionaryAsync(i => i.Nombre, i => i.IdGrado);//Obtenemos los grados con sus Ids
            //Console.WriteLine($"{string.Join(", ", GradosDic.Keys)} : {string.Join(", ", GradosDic.Values)}");
            var GruposDic = await _context.Grupos.Select(g=> new {clave = $"{g.IdGrado}{g.Nombre}", g.IdGrupo }).ToDictionaryAsync(i => i.clave, i => i.IdGrupo);//Obtenemos los grupos con Sus Ids <<<<<ERROR
            //Console.WriteLine($"{string.Join(", ", GruposDic.Keys)} : {string.Join(", ", GruposDic.Values)}");
            if (ExisteHorario == true) //Borramos todos los registros de HorarioConcreto que esten relacionado si existe el horarioGeneral
            {
                await _context.HorarioConcretos.Where(i => i.IdHorarioGeneral == IdHorarioGeneral).ExecuteDeleteAsync();
            }

            foreach (var hojaR in ExcelHorario.Worksheets) //<--------Recorremos cada hoja (Lunes, Martes...)
            {
                Console.WriteLine("Recorro las hojas");
                var NombreHoja = hojaR.Name.ToString(); //<--- Dia
                
                //Ahora creamos nuevos datos en el horario concreto
                int FilaFinalH = 0; //Me serviran para saber el indice de donde a donde termina el merge de las horas tanto hora de inicio como la final
                int FilaInicialH = 0;
                string GradoNombreArriba = "";
                TimeOnly HoraInicioClases = default;
                TimeOnly HoraFinalClases = default;
                for (int filaI = 7; filaI <= UltimaFila; filaI++) //<-----Recorremos todas las filas
                {
                    Console.WriteLine($"Recorro las filas {NombreHoja}| Fila:{filaI}");

                    GradoNombreArriba = "";
                    GradoNombre = "";
                    GrupoNombre = "";
                    var HorarioConcreto = new DTOHorarioConcretoSimple();

                    if (hojaR.Cell($"F{filaI}").Value.IsBlank) { continue; } //Si la materia esta en blanco saltamos la iteracion
                    var Materia = hojaR.Cell($"F{filaI}").Value.ToString(); //Obtenemos el nombre de la materia
                    int idMateria = MateriasExistentes[Materia]; //Obtengo el id de la materia 
                    HorarioConcreto.IdTblMateria = idMateria; //<-Asignamos materia
                    HorarioConcreto.ID_MODULO = Comprobar.IdModulo;//<-Asignamos modulo
                    HorarioConcreto.IdHorarioGeneral = IdHorarioGeneral;//<-Asignamos horario general
                    HorarioConcreto.Dia = NombreHoja;//<-Asignamos dia
                    HorarioConcreto.FechaCreacion = DateTime.Now;//<-Asignamos fecha de creacion
                    HorarioConcreto.Activo = true;//<-Asignamos fecha creacion
                    var FilaMerge = hojaR.Range($"G{filaI}:{UltimaColumna}{UltimaFila}"); //Aqui obtengo la fila de donde se ponen los registros
                    var NombreDocenteF = hojaR.Cell($"C{filaI}").Value.ToString();
                    var IdDocente = await _context.TblUsuarioDocentes.Where(i => i.Nombre.ToLower().Trim() == NombreDocenteF.ToLower().Trim()).Select(i=> i.IdTblUsuarioDocente).FirstOrDefaultAsync();
                    HorarioConcreto.IdTblUsuarioDocente = IdDocente;//<-Asignamos id docente
                    int contadorCeldas = 0;
                    Console.WriteLine("Recorro celdas");
                    foreach (var celda in FilaMerge.Cells()) //<----Aqui vemos las celdas donde se marca 
                    {
                        
                        
                        Console.WriteLine($"Dia: {NombreHoja} |Cantidad celdas: {FilaMerge.ColumnCount()}| Fila: {filaI} | Materia: {Materia} | Celda: {celda.Address.ToString()}");
                        
                        if (celda.Value.IsBlank || string.IsNullOrEmpty(celda.Value.ToString())) { contadorCeldas++; continue; } // Si la celda es vacias se salta la iteracion
                        if(contadorCeldas == FilaMerge.ColumnCount()) { break; }
                        contadorCeldas++;
                        if (filaI > FilaFinalH) //Comprueba cual fila es mayor
                        {

                            if (hojaR.Cell($"D{filaI}").IsMerged()) //Coprueba si la hora inicial es Merge (Es una celda unida)
                            {
                                var MergeRa = hojaR.Cell($"D{filaI}").MergedRange();
                                FilaInicialH = MergeRa.FirstRow().RowNumber();
                                //if(hojaR.Cell($"D{FilaInicialH}").TryGetValue(out TimeOnly timeim)) { HoraInicioClases = timeim; } //<--Obtengo hora inicio

                                HoraInicioClases = LeerHoraSegura(hojaR.Cell($"D{FilaInicialH}")) ?? default;
                                HoraFinalClases = LeerHoraSegura(hojaR.Cell($"E{FilaInicialH}")) ?? default;


                                //if (hojaR.Cell($"E{FilaInicialH}").TryGetValue(out TimeOnly timefm)) { HoraFinalClases = timefm; }//<---Obtengo hora final

                                HorarioConcreto.HoraInicio = HoraInicioClases;//<-Asignamos hora inicio
                                HorarioConcreto.HoraFinal = HoraFinalClases;//<-Asignamos hora final
                                FilaFinalH = MergeRa.LastRow().RowNumber(); //Obtengo la fila final
                                                                            //
                            }
                            FilaInicialH = hojaR.FirstRow().RowNumber();
                            //if (hojaR.Cell($"D{FilaInicialH}").TryGetValue(out TimeOnly timei)) { HoraInicioClases = timei; } //<--Obtengo hora inicio
                            //if (hojaR.Cell($"E{FilaInicialH}").TryGetValue(out TimeOnly timef)) { HoraFinalClases = timef; }//<---Obtengo hora final
                            HoraInicioClases = LeerHoraSegura(hojaR.Cell($"D{FilaInicialH}")) ?? default;
                            HoraFinalClases = LeerHoraSegura(hojaR.Cell($"E{FilaInicialH}")) ?? default;
                            FilaFinalH = hojaR.Cell($"D{filaI}").Address.RowNumber;

                        }
                        int menos = 0;
                        do
                        {
                               int indexLetra = Array.IndexOf(ServicePlantillaExcel.letras, celda.Address.ColumnLetter[0]);
                               Console.WriteLine($"DEBUG: Celda={celda.Address.ColumnLetter}, IndexLetra={indexLetra}, Menos={menos}, Calculado={indexLetra - menos}");

                               // VERIFICAR SI indexLetra es -1 (no encontrado)
                               if (indexLetra == -1)
                               {
                                    Console.WriteLine($"ERROR: La letra '{celda.Address.ColumnLetter}' no está en el array de letras");
                                    break;
                               }

                               // VERIFICAR SI el cálculo es negativo
                               if (indexLetra - menos < 0)
                               {
                                     Console.WriteLine("ERROR: Índice calculado es negativo");
                                     break;
                               }

                               if (indexLetra - menos >= 0 && indexLetra - menos < ServicePlantillaExcel.letras.Length)
                               {
                                     char letraGrado = ServicePlantillaExcel.letras[indexLetra - menos];
                                     string columnaGrado = letraGrado.ToString();
                                     Console.WriteLine($"Buscando en columna: {columnaGrado}5");

                                     GradoNombreArriba = hojaR.Cell($"{columnaGrado}{5}").GetValue<string>() ?? "";

                                     Console.WriteLine("nombre grado: " + GradoNombreArriba);
                               }
                               else
                               {
                                     Console.WriteLine("Índice fuera de rango");
                                     break;
                               }

                               menos++;
                        } while (string.IsNullOrEmpty(GradoNombreArriba) && menos < 10);
                                //Asignar IDGrado y IdGrupo
                                

                                GrupoNombre = hojaR.Cell($"{celda.Address.ColumnLetter}{6}").Value.ToString();//<-Obtenemos el nombre del grupo
                                int id_gradoClave = GradosDic[GradoNombreArriba];
                                HorarioConcreto.IdGrupo = GruposDic[$"{id_gradoClave}{GrupoNombre}"]; //<---Asignamos id grupo

                        var HorarioConcretoNuevoxd = new HorarioConcreto()
                        {
                            IdHorarioGeneral = HorarioConcreto.IdHorarioGeneral,
                            ID_MODULO = HorarioConcreto.ID_MODULO,
                            Dia = HorarioConcreto.Dia,
                            IdTblUsuarioDocente = HorarioConcreto.IdTblUsuarioDocente,
                            HoraInicio = HorarioConcreto.HoraInicio,
                            HoraFinal = HorarioConcreto.HoraFinal,
                            IdGrado = id_gradoClave,
                            FechaCreacion = DateTime.Now,
                            Activo = true,
                            IdTblMateria = HorarioConcreto.IdTblMateria,
                            IdGrupo = HorarioConcreto.IdGrupo
                            
                        };

                        //  Comprobar.InyectarObjeto(HorarioConcreto, HorarioConcretoNuevoxd);

                        _context.HorarioConcretos.Add(HorarioConcretoNuevoxd);
                         await _context.SaveChangesAsync();
                        _context.ChangeTracker.Clear();
                        Console.WriteLine("Se agrego: " + GradoNombreArriba + " | grupo: " + GrupoNombre);
                        
                        break;
                            
                        //Aqui termina CELDA
                    }
                    

                    //Aqui termina FILA
                }
                //Aqui termina Hojas
                
            }


            //Si todo es correcto
            return true;


        }

        public TimeOnly? LeerHoraSegura(IXLCell celda)
        {
            return celda.TryGetValue(out DateTime dt) ? TimeOnly.FromDateTime(dt) : null;
        }



    }
}

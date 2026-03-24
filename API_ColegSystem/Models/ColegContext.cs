using API_ColegSystem.ProcedimientoAlmacenados;
using API_ColegSystem.Validaciones;
using API_ColegSystem.Vistas;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace API_ColegSystem.Models;

public partial class ColegContext : DbContext
{

    public ColegContext(DbContextOptions<ColegContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AsistenciaGrupo> AsistenciaGrupos { get; set; }

    public virtual DbSet<Carnet> Carnets { get; set; }

    public virtual DbSet<ColegioNivelAcademico> ColegioNivelAcademicos { get; set; }

    public virtual DbSet<Estudiante> Estudiantes { get; set; }

    public virtual DbSet<Grado> Grados { get; set; }

    public virtual DbSet<Grupo> Grupos { get; set; }

    public virtual DbSet<HorarioConcreto> HorarioConcretos { get; set; }

    public virtual DbSet<HorarioGeneral> HorarioGenerals { get; set; }

    public virtual DbSet<RegistroAsistencium> RegistroAsistencia { get; set; }

    public virtual DbSet<TblColegio> TblColegios { get; set; }

    public virtual DbSet<TblMaterium> TblMateria { get; set; }

    public virtual DbSet<TblNivelAcademico> TblNivelAcademicos { get; set; }

    public virtual DbSet<TblUsuarioAdministrador> TblUsuarioAdministradors { get; set; }

    public virtual DbSet<TblUsuarioDocente> TblUsuarioDocentes { get; set; }

    public virtual DbSet<UsuarioDocenteMaterium> UsuarioDocenteMateria { get; set; }

    public virtual DbSet<GRADOS_COMPLETO> GRADOS_COMPLETO { get; set; }

    public virtual DbSet<CapacidadTotal_Grupo> CapacidadTotal_Grupo { get; set; }

    public virtual DbSet<VGrados_Grupo_Todos> VGrados_Grupo_Todos { get; set; }
    
    public virtual DbSet<VAdministradorTodos> VAdministradorTodos { get; set; }
    public virtual DbSet<VDocenteMateria> VDocenteMaterias { get; set; }
    public virtual DbSet<VDocenteInfoCompleta> VDocenteInfoCompletas { get; set; }
    public virtual DbSet<Modulo> Modulos { get; set; }

    public virtual DbSet<Tbl_Dias> Tbl_Dias { get; set; }

    public virtual DbSet<Colegio_horario> Colegio_Horario { get; set; }

    public virtual DbSet<Hora_receso> Hora_Recesos { get; set; }

    public virtual DbSet<PDocenteMateria_Nivel> PDocenteMateria_Nivels { get; set; }

    public virtual DbSet<CorreoTutor> CorreoTutor { get; set; }

    public virtual DbSet<DocenteNivel> DocenteNivel { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DocenteNivel>(entity =>
        {
            entity.HasKey(e => e.Id_DocenteNivel).HasName("PK__DOCENTE___15B0E1068CA4A789");
            entity.ToTable("DOCENTE_NIVEL");

            entity.Property(e => e.IdTblUsuarioDocente).HasColumnName("ID_TBL_USUARIO_DOCENTE");
            entity.Property(e => e.IdTblNivelAcademico).HasColumnName("ID_TBL_NIVEL_ACADEMICO");
            entity.Property(e => e.Id_DocenteNivel).HasColumnName("ID_DOCENTE_NIVEL");

            entity.HasOne(e => e.UsuarioDocenteReferencia).WithOne(p => p.DocenteNivelNavegacion)
                  .HasForeignKey<DocenteNivel>(e => e.IdTblUsuarioDocente).OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_DOCENTE_NIVEL_DOCENTE");
            entity.HasOne(e => e.NivelAcademicoReferencia).WithOne(p => p.DocenteNivelNavegacion)
                  .HasForeignKey<DocenteNivel>(e => e.IdTblNivelAcademico).HasConstraintName("FK_DOCENTE_NIVEL_TBL_NIVEL_ACADEMICO");
            

        });



        modelBuilder.Entity<CorreoTutor>(entity =>
        {
            entity.HasKey(e => e.id_correoTutor).HasName("PK__CORREO_T__4AAD4B1E3EF5175D");
            entity.ToTable("CORREO_TUTOR");

            entity.Property(e => e.id_correoTutor).HasColumnName("ID_CORREO_TUTOR");
            entity.Property(e => e.IdEstudiante).HasColumnName("ID_ESTUDIANTE");
            entity.Property(e=> e.Correo).HasColumnName("CORREO");
            entity.Property(e => e.NombreTutor).HasColumnName("NOMBRE_TUTOR");
            entity.Property(e => e.Parentesco).HasColumnName("PARENTESCO");

            entity.HasOne(e => e.EstudianteReferencia)
                  .WithOne(p => p.CorreoTutorNavegacion)
                  .HasForeignKey<CorreoTutor>(e => e.IdEstudiante)
                  .OnDelete(DeleteBehavior.Cascade)
                  .HasConstraintName("FK_CORREO_TUTOR_ESTUDIANTE");


        });

        modelBuilder.Entity<PDocenteMateria_Nivel>().HasNoKey().ToView(null);

        modelBuilder.Entity<Hora_receso>(entity =>
        {
            entity.Property(e => e.Id_hora_receso).HasColumnName("ID_HORA_RECESO");
            entity.Property(e => e.Hora_inicio).HasColumnName("HORA_INICIO");
            entity.Property(e => e.Hora_final).HasColumnName("HORA_FIN");
            entity.Property(e => e.Id_colegio_horario).HasColumnName("ID_COLEGIO_HORARIO");

            entity.ToTable("HORA_RECESO");

            entity.HasOne(e => e.Colegio_Horario_referencia).WithOne(p => p.Hora_Receso_navegacion)
                  .HasForeignKey<Hora_receso>(e => e.Id_colegio_horario).HasConstraintName("FK_HORA_RECESO_COLEGIO_HORARIO");

            entity.HasKey(e => e.Id_hora_receso).HasName("PK__HORA_REC__7CBBA73517C5588C");
        });

        modelBuilder.Entity<Colegio_horario>(entity => ///
        {
            entity.Property(e => e.Id_colegio_horario).HasColumnName("ID_COLEGIO_HORARIO");
            entity.HasKey(e => e.Id_colegio_horario).HasName("PK__COLEGIO___1755D19A9225B974");
            entity.ToTable("COLEGIO_HORARIO");

            entity.Property(e => e.Turno).HasColumnName("TURNO");
            entity.Property(e => e.Hora_inicio).HasColumnName("HORA_INICIO");
            entity.Property(e => e.Hora_final).HasColumnName("HORA_FINAL");

            entity.HasOne(e => e.Hora_Receso_navegacion).WithOne(p => p.Colegio_Horario_referencia);
                  
                  

        });


        modelBuilder.Entity<Tbl_Dias>(entity =>
        {
            entity.HasKey(e => e.Id_Dias).HasName("PK__TBL_DIAS__5C4C1EEF171795CA");
            entity.ToTable("TBL_DIAS");

            entity.Property(e => e.Id_Dias).HasColumnName("ID_DIAS");
            entity.Property(e => e.Dias).HasColumnName("DIA");
            entity.Property(e => e.Activo).HasColumnName("ACTIVO");
        });

        modelBuilder.Entity<Modulo>(entity =>
        {
            entity.HasKey(e => e.Id_Modulo).HasName("PK__MODULO__125874B1352D4299");
            entity.ToTable("MODULO");

            entity.Property(e => e.Id_Modulo).HasColumnName("ID_MODULO");
            entity.Property(e => e.Cantidad).HasColumnName("CANTIDAD");
            entity.Property(e => e.Hora_Modulo).HasColumnName("HORA_MODULO");


        });

        //----------Vistas----------
        modelBuilder.Entity<VGrados_Grupo_Todos>(entity =>
        {
            
                entity.HasNoKey().ToView("VGrados_Grupo_Todos");

                entity.Property(e => e.Nivel).HasColumnName("Nivel");
                entity.Property(e => e.Grado).HasColumnName("Grado");
                entity.Property(e => e.Grupo).HasColumnName("Grupo");
                entity.Property(e => e.Capacidad).HasColumnName("Capacidad");
                entity.Property(e => e.Total).HasColumnName("Total");
            
            
        });

        modelBuilder.Entity<VAdministradorTodos>(entity =>
        {
            entity.HasNoKey().ToView("VAdministradorTodos");
            entity.Property(e => e.Nombre).HasColumnName("NOMBRE");
            entity.Property(e => e.Correo).HasColumnName("CORREO");
        });

        modelBuilder.Entity<VDocenteMateria>(entity =>
        {
            entity.HasNoKey().ToView("VDocenteMateria");
            entity.Property(e => e.Materia).HasColumnName("Materia");
            entity.Property(e => e.Docente).HasColumnName("Docente");
            entity.Property(e => e.Correo).HasColumnName("Correo");
            entity.Property(e => e.CantidadDocentes).HasColumnName("CantidadDocentes");
        });

        modelBuilder.Entity<VDocenteInfoCompleta>(entity =>
        {
            entity.HasNoKey().ToView("VDocenteInfoCompleta");
            entity.Property(e => e.Nombre).HasColumnName("NombreDocente");
            entity.Property(e => e.Correo).HasColumnName("Correo");
            entity.Property(e => e.NivelAcademico).HasColumnName("NivelAcademico");
            entity.Property(e => e.Materia).HasColumnName("Materia");
        });

        modelBuilder.Entity<CapacidadTotal_Grupo>(entity=>
        
            {
                entity.HasKey(e => e.id_CapacidadTotal).HasName("PK__GRUPO__B507857748146A3A");
                entity.ToTable("CAPACIDADTOTAL_GRUPO");


                entity.Property(e => e.id_CapacidadTotal).HasColumnName("ID_CAPACIDADTOTAL");
                entity.Property(e => e.IdGrupo).HasColumnName("ID_GRUPO");
                entity.Property(e => e.Total).HasColumnName("TOTAL");

                entity.HasOne(d => d.Grupo).WithOne(p => p.CapacidadTotal_Grupo)
                    .HasForeignKey<CapacidadTotal_Grupo>(d => d.IdGrupo)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_CAPACIDADTOTAL_GRUPO");
            }
        
        );

        modelBuilder.Entity<GRADOS_COMPLETO>().HasNoKey().ToView("GRADOS_COMPLETO");

        modelBuilder.Entity<AsistenciaGrupo>(entity =>
        {
            entity.HasKey(e => e.IdAsistenciaGrupo).HasName("PK__ASISTENC__67A27F63CC8C7B7F");

            entity.ToTable("ASISTENCIA_GRUPO");

            entity.Property(e => e.IdAsistenciaGrupo).HasColumnName("ID_ASISTENCIA_GRUPO");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_REGISTRO");
            entity.Property(e => e.IdGrado).HasColumnName("ID_GRADO");
            entity.Property(e => e.IdGrupo).HasColumnName("ID_GRUPO");
            entity.Property(e => e.IdMateria).HasColumnName("ID_MATERIA");
            entity.Property(e => e.IdTblUsuarioDocente).HasColumnName("ID_TBL_USUARIO_DOCENTE");
            
            entity.HasOne(d => d.IdGradoNavigation).WithMany(p => p.AsistenciaGrupos)
                .HasForeignKey(d => d.IdGrado)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_ASISTENCIA_GRUPO_GRADO");

            entity.HasOne(d => d.IdGrupoNavigation).WithMany(p => p.AsistenciaGrupos)
                .HasForeignKey(d => d.IdGrupo)
                .HasConstraintName("FK_ASISTENCIA_GRUPO_GRUPO");

            entity.HasOne(d => d.IdMateriaNavigation).WithMany(p => p.AsistenciaGrupos)
                .HasForeignKey(d => d.IdMateria)
                .HasConstraintName("FK_ASISTENCIA_GRUPO_MATERIA");

            entity.HasOne(d => d.IdTblUsuarioDocenteNavigation).WithMany(p => p.AsistenciaGrupos)
                .HasForeignKey(d => d.IdTblUsuarioDocente)
                .HasConstraintName("FK_ASISTENCIA_GRUPO_TBL_USUARIO_DOCENTE");
        });

        modelBuilder.Entity<Carnet>(entity =>
        {
            entity.HasKey(e => e.IdCarnet).HasName("PK__CARNET__1EE1AF319EFE27DC");

            entity.ToTable("CARNET");

            entity.HasIndex(e => e.IdEstudiante, "IX_CARNET_ESTUDIANTE");

            entity.HasIndex(e => e.IdEstudiante, "UQ__CARNET__55980881D9D46263").IsUnique();

            entity.HasIndex(e => e.CodigoBarras, "UQ__CARNET__9F4646C23D99B6EF").IsUnique();

            entity.Property(e => e.IdCarnet).HasColumnName("ID_CARNET");
            entity.Property(e => e.CodigoBarras)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CODIGO_BARRAS");
            entity.Property(e => e.FechaEmision)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("FECHA_EMISION");
            entity.Property(e => e.FechaVencimiento).HasColumnName("FECHA_VENCIMIENTO");
            entity.Property(e => e.IdEstudiante).HasColumnName("ID_ESTUDIANTE");

            entity.HasOne(d => d.IdEstudianteNavigation).WithOne(p => p.Carnet)
                .HasForeignKey<Carnet>(d => d.IdEstudiante)
                .HasConstraintName("FK_CARNET_ESTUDIANTE");
        });

       
        modelBuilder.Entity<ColegioNivelAcademico>(entity =>
        {
            entity.HasKey(e => e.IdColegioNivelAcademico);

            entity.ToTable("COLEGIO_NIVEL_ACADEMICO");

            entity.Property(e => e.IdColegioNivelAcademico).HasColumnName("ID_COLEGIO_NIVEL_ACADEMICO");
            entity.Property(e => e.FechaAsignacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_ASIGNACION");
            entity.Property(e => e.IdTblColegio).HasColumnName("ID_TBL_COLEGIO");
            entity.Property(e => e.IdTblNivelAcademico).HasColumnName("ID_TBL_NIVEL_ACADEMICO");

            entity.HasOne(d => d.IdTblColegioNavigation).WithMany(p => p.ColegioNivelAcademicos)
                .HasForeignKey(d => d.IdTblColegio)
                .HasConstraintName("FK_COLEGIO_NIVEL_ACADEMICO_ID_TBL_COLEGIO");

            entity.HasOne(d => d.IdTblNivelAcademicoNavigation).WithMany(p => p.ColegioNivelAcademicos)
                .HasForeignKey(d => d.IdTblNivelAcademico)
                .HasConstraintName("FK_COLEGIO_NIVEL_ACADEMICO_ID_TBL_NIVEL_ACADEMICO");
        });

        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.HasKey(e => e.IdEstudiante).HasName("PK__ESTUDIAN__559808808E52069E");

            entity.ToTable("ESTUDIANTE");

            entity.HasIndex(e => new { e.IdGrado, e.IdGrupo }, "IX_ESTUDIANTE_GRADO_GRUPO");

            entity.Property(e => e.IdEstudiante).HasColumnName("ID_ESTUDIANTE");
            
            entity.Property(e => e.Genero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("GENERO");
            entity.Property(e => e.IdGrado).HasColumnName("ID_GRADO");
            entity.Property(e => e.IdGrupo).HasColumnName("ID_GRUPO");
            entity.Property(e => e.IdTblNivelAcademico).HasColumnName("ID_TBL_NIVEL_ACADEMICO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");

            entity.HasOne(d => d.IdGradoNavigation).WithMany(p => p.Estudiantes)
                .HasForeignKey(d => d.IdGrado)
                .HasConstraintName("FK_ESTUDIANTE_GRADO");

            entity.HasOne(d => d.IdGrupoNavigation).WithMany(p => p.Estudiantes)
                .HasForeignKey(d => d.IdGrupo)
                .HasConstraintName("FK_ESTUDIANTE_GRUPO");

            entity.HasOne(d => d.IdTblNivelAcademicoNavigation).WithMany(p => p.Estudiantes)
                .HasForeignKey(d => d.IdTblNivelAcademico)
                .HasConstraintName("FK_ESTUDIANTE_TBL_NIVEL_ACADEMICO");
            
                    
        });

        modelBuilder.Entity<Grado>(entity =>
        {
            entity.HasKey(e => e.IdGrado).HasName("PK__GRADO__B207F3231955F04A");

            entity.ToTable("GRADO");

            entity.Property(e => e.IdGrado).HasColumnName("ID_GRADO");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("ACTIVO");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_CREACION");
            entity.Property(e => e.IdTblNivelAcademico).HasColumnName("ID_TBL_NIVEL_ACADEMICO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");

            entity.HasOne(d => d.IdTblNivelAcademicoNavigation).WithMany(p => p.Grados)
                .HasForeignKey(d => d.IdTblNivelAcademico)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_GRADOS_TBL_NIVEL_ACADEMICO");
        });

        modelBuilder.Entity<Grupo>(entity =>
        {
            entity.HasKey(e => e.IdGrupo).HasName("PK__GRUPO__B507857748146A3A");

            entity.ToTable("GRUPO");

            entity.Property(e => e.IdGrupo).HasColumnName("ID_GRUPO");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("ACTIVO");
            entity.Property(e => e.CapacidadMaxima).HasColumnName("CAPACIDAD_MAXIMA");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_CREACION");
            entity.Property(e => e.IdGrado).HasColumnName("ID_GRADO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(10)
                .HasColumnName("NOMBRE");

            entity.HasOne(d => d.IdGradoNavigation).WithMany(p => p.Grupos)
                .HasForeignKey(d => d.IdGrado)
                .HasConstraintName("FK_GRUPO_GRADO");

            entity.HasOne(d => d.CapacidadTotal_Grupo).WithOne(p => p.Grupo)
                .HasForeignKey<CapacidadTotal_Grupo>(d => d.IdGrupo)
                .HasConstraintName("FK_CAPACIDADTOTAL_GRUPO")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HorarioConcreto>(entity =>
        {
            entity.HasKey(e => e.IdHorarioConcreto).HasName("PK__HORARIO___B5303F1AD6A6AA65");

            entity.ToTable("HORARIO_CONCRETO");

            entity.HasIndex(e => e.Dia, "IX_HORARIO_CONCRETO_DIA");

            entity.Property(e => e.IdHorarioConcreto).HasColumnName("ID_HORARIO_CONCRETO");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("ACTIVO");
           
            entity.Property(e => e.Dia)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DIA");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_CREACION");
            entity.Property(e => e.HoraFinal)
                .HasPrecision(0)
                .HasColumnName("HORA_FINAL");
            entity.Property(e => e.HoraInicio)
                .HasPrecision(0)
                .HasColumnName("HORA_INICIO");
            entity.Property(e => e.IdTblMateria).HasColumnName("ID_TBL_MATERIA");
            entity.Property(e => e.IdGrupo).HasColumnName("ID_TBL_MATERIA");
            entity.Property(e => e.IdGrado).HasColumnName("ID_GRADO");
            entity.Property(e => e.IdGrupo).HasColumnName("ID_GRUPO");
            entity.Property(e => e.IdHorarioGeneral).HasColumnName("ID_HORARIO_GENERAL");
            entity.Property(e => e.IdTblUsuarioDocente).HasColumnName("ID_TBL_USUARIO_DOCENTE");
            entity.Property(e => e.ID_MODULO).HasColumnName("ID_MODULO");

            entity.HasOne(d => d.Id_Modulo).WithOne(p => p.HorarioConcreto)
            .HasForeignKey<HorarioConcreto>(d=> d.ID_MODULO).HasConstraintName("FK_HORARIO_CONCRETO_MODULO");
            entity.HasOne(d => d.IdGradoNavigation).WithMany(p => p.HorarioConcretos)
                .HasForeignKey(d => d.IdGrado)
                .HasConstraintName("FK_HORARIO_CONCRETO_GRADO");

            entity.HasOne(d => d.IdGrupoNavigation).WithMany(p => p.HorarioConcretos)
                .HasForeignKey(d => d.IdGrupo)
                .HasConstraintName("FK_HORARIO_CONCRETO_GRUPO");

            entity.HasOne(d => d.IdHorarioGeneralNavigation).WithMany(p => p.HorarioConcretos)
                .HasForeignKey(d => d.IdHorarioGeneral)
                .HasConstraintName("FK_HORARIO_CONCRETO_HORARIO_GENERAL");

            entity.HasOne(d => d.IdTblUsuarioDocenteNavigation).WithMany(p => p.HorarioConcretos)
                .HasForeignKey(d => d.IdTblUsuarioDocente)
                .HasConstraintName("FK_HORARIO_CONCRETO_TBL_USUARIO_DOCENTE");

            entity.HasOne(e=> e.TblMateriaReferencia).WithOne(p=> p.HorarioConcretoNavegacion)
                  .HasForeignKey<HorarioConcreto>(e=> e.IdTblMateria).HasConstraintName("FK_HORARIO_CONCRETO_TBLMATERIA")
                  .OnDelete(DeleteBehavior.Cascade);

        });

        
        modelBuilder.Entity<HorarioGeneral>(entity =>
        {
            entity.HasKey(e => e.IdHorarioGeneral).HasName("PK__HORARIO___E05E2D0F74AFDBA0");

            entity.ToTable("HORARIO_GENERAL");

            entity.Property(e => e.IdHorarioGeneral).HasColumnName("ID_HORARIO_GENERAL");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("ACTIVO");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_CREACION");
            entity.Property(e => e.FechaFin).HasColumnName("FECHA_FIN");
            entity.Property(e => e.FechaInicio).HasColumnName("FECHA_INICIO");
            entity.Property(e => e.IdTblNivelAcademico).HasColumnName("ID_TBL_NIVEL_ACADEMICO");
            entity.Property(e => e.NombreHorario)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE_HORARIO");
            entity.Property(e => e.PeriodoEscolar)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PERIODO_ESCOLAR");

            entity.HasOne(d => d.IdTblNivelAcademicoNavigation).WithMany(p => p.HorarioGenerals)
                .HasForeignKey(d => d.IdTblNivelAcademico)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_HORARIO_GENERAL_TBL_NIVEL_ACADEMICO");
        });

        modelBuilder.Entity<RegistroAsistencium>(entity =>
        {
            entity.HasKey(e => e.IdRegistroAsistencia).HasName("PK__REGISTRO__FB2B71ECCF64EC16");

            entity.ToTable("REGISTRO_ASISTENCIA");

            entity.HasIndex(e => e.Fecha, "IX_REGISTRO_ASISTENCIA_FECHA");

            entity.Property(e => e.IdRegistroAsistencia).HasColumnName("ID_REGISTRO_ASISTENCIA");
            entity.Property(e => e.Asistio).HasColumnName("ASISTIO");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("FECHA");
            entity.Property(e => e.HoraRegistro)
                .HasDefaultValueSql("(CONVERT([time],getdate()))")
                .HasColumnName("HORA_REGISTRO");
            entity.Property(e => e.IdAsistenciaGrupo).HasColumnName("ID_ASISTENCIA_GRUPO");
            entity.Property(e => e.IdEstudiante).HasColumnName("ID_ESTUDIANTE");
            entity.Property(e => e.Justifico)
                .HasDefaultValue(false)
                .HasColumnName("JUSTIFICO");
            entity.Property(e => e.Nota)
                .HasMaxLength(200)
                .HasColumnName("NOTA");
            entity.Property(e => e.Tarde)
                .HasDefaultValue(false)
                .HasColumnName("TARDE");

            entity.HasOne(d => d.IdAsistenciaGrupoNavigation).WithMany(p => p.RegistroAsistencia)
                .HasForeignKey(d => d.IdAsistenciaGrupo)
                .HasConstraintName("FK_REGISTRO_ASISTENCIA_ASISTENCIA_GRUPO");

            entity.HasOne(d => d.IdEstudianteNavigation).WithMany(p => p.RegistroAsistencia)
                .HasForeignKey(d => d.IdEstudiante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REGISTRO_ASISTENCIA_ESTUDIANTE");
        });

        modelBuilder.Entity<TblColegio>(entity =>
        {
            entity.HasKey(e => e.IdTblColegio).HasName("PK__TBL_COLE__5C9DE76E8252AF19");

            entity.ToTable("TBL_COLEGIO");

            entity.Property(e => e.IdTblColegio).HasColumnName("ID_TBL_COLEGIO");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("ACTIVO");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_CREACION");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
        });

        modelBuilder.Entity<TblMaterium>(entity =>
        {
            entity.HasKey(e => e.IdTblMateria).HasName("PK__TBL_MATE__DBD20A167E4625F3");

            entity.ToTable("TBL_MATERIA");

            entity.Property(e => e.IdTblMateria).HasColumnName("ID_TBL_MATERIA");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("ACTIVO");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_CREACION");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");

            entity.HasOne(e => e.HorarioConcretoNavegacion).WithOne(p => p.TblMateriaReferencia).HasConstraintName("FK_HORARIO_CONCRETO_TBLMATERIA");
        });

        modelBuilder.Entity<TblNivelAcademico>(entity =>
        {
            entity.HasKey(e => e.IdTblNivelAcademico).HasName("PK__TBL_NIVE__710FA0CA5DF24CB1");

            entity.ToTable("TBL_NIVEL_ACADEMICO");

            entity.Property(e => e.IdTblNivelAcademico).HasColumnName("ID_TBL_NIVEL_ACADEMICO");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("ACTIVO");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_CREACION");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");

            entity.HasOne(e => e.DocenteNivelNavegacion).WithOne(e => e.NivelAcademicoReferencia);
        });

        
        modelBuilder.Entity<TblUsuarioAdministrador>(entity =>
        {
            entity.HasKey(e => e.IdTblUsuarioAdministrador).HasName("PK__TBL_USUA__14D38D0F7C6573C6");

            entity.ToTable("TBL_USUARIO_ADMINISTRADOR");

            entity.HasIndex(e => e.Correo, "UQ__TBL_USUA__264F33C888A8FF26").IsUnique();

            entity.Property(e => e.IdTblUsuarioAdministrador).HasColumnName("ID_TBL_USUARIO_ADMINISTRADOR");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("ACTIVO");
            entity.Property(e => e.Contraseña)
                .HasMaxLength(100)
                .HasColumnName("CONTRASEÑA");
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .HasColumnName("CORREO");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_CREACION");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
        });

        modelBuilder.Entity<TblUsuarioDocente>(entity =>
        {
            entity.HasKey(e => e.IdTblUsuarioDocente).HasName("PK__TBL_USUA__3252CD4D97790525");

            entity.ToTable("TBL_USUARIO_DOCENTE");

            entity.Property(e => e.IdTblUsuarioDocente).HasColumnName("ID_TBL_USUARIO_DOCENTE");
            entity.Property(e => e.Correo)
                .HasMaxLength(50)
                .HasColumnName("CORREO");

            entity.Property(e => e.Contraseña)
                .HasMaxLength(100)
                .HasColumnName("CONTRASEÑA");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_CREACION");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");

            entity.HasOne(e => e.DocenteNivelNavegacion).WithOne(p=> p.UsuarioDocenteReferencia);

        });

        modelBuilder.Entity<UsuarioDocenteMaterium>(entity =>
        {
            entity.HasKey(e => new { e.IdTblUsuarioDocente, e.IdTblMateria });

            entity.ToTable("USUARIO_DOCENTE_MATERIA");

            entity.Property(e => e.IdTblUsuarioDocente).HasColumnName("ID_TBL_USUARIO_DOCENTE");
            entity.Property(e => e.IdTblMateria).HasColumnName("ID_TBL_MATERIA");
            entity.Property(e => e.FechaAsignacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("FECHA_ASIGNACION");

            entity.HasOne(d => d.IdTblMateriaNavigation).WithMany(p => p.UsuarioDocenteMateria)
                .HasForeignKey(d => d.IdTblMateria)
                .HasConstraintName("FK_USUARIO_DOCENTE_MATERIA_TBL_MATERIA");

            entity.HasOne(d => d.IdTblUsuarioDocenteNavigation).WithMany(p => p.UsuarioDocenteMateria)
                .HasForeignKey(d => d.IdTblUsuarioDocente).OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_USUARIO_DOCENTE_MATERIA_TBL_USUARIO_DOCENTE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

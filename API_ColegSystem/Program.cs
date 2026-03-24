using API_ColegSystem.Correo;
using API_ColegSystem.Models;
using API_ColegSystem.Services;
using API_ColegSystem.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//Servicios inyectados
//Servicio Administrador
builder.Services.AddScoped<IAdministrador, ServiceAdministrador>();

//Servicio Colegio
builder.Services.AddScoped<IColegio, ServiceColegio>();

//Servicio Colegio_NivelAcademico
builder.Services.AddScoped<IColegio_NivelAcademico, ServiceColegio_NivelAcademico>();

//Servicio Grupo
builder.Services.AddScoped<IGrupo, ServiceGrupo>();

//Service Vista
builder.Services.AddScoped<IVista, ServiceVista>();

//Servicio Docente
builder.Services.AddScoped<IDocente, ServiceDocente>();

//Servicio CorreoEmail
builder.Services.AddTransient<ICorreoEmail, CorreoEmail>();

//Service Validar
builder.Services.AddScoped<IValidar, ValidarCredenciales>();

//Service PlantillaExcel
builder.Services.AddScoped<IPlantillaExcel, ServicePlantillaExcel>();

//Service Modulo
builder.Services.AddScoped<IModulo, ServiceModulo>();

//Service Dias
builder.Services.AddScoped<IDias, ServiceDias>();

//Service HorarioColegio
builder.Services.AddScoped<IHorarioColegio, ServiceHorarioColegio>();

//Service HorarioReceso
builder.Services.AddScoped<IHoraReceso, ServiceReceso>();

//Service Materia
builder.Services.AddScoped<IMateria, ServiceMateria>();

//Service Estudianate
builder.Services.AddScoped<IEstudiante, ServiceEstudiante>();

//Service CorreoTutor
builder.Services.AddScoped<ICorreoTutor, ServiceCorreoTutor>();

//Agrego CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("NuevaPolitica", politica =>
    {
        politica.WithOrigins(
            "https://ns97d4j9-7215.use2.devtunnels.ms",// Tu dominio de devtunnels
                "https://localhost:7215/",
                "http://localhost:5500",                    // ← AGREGADO
                "https://localhost:5500",
                "https://localhost:7030",
                "https://localhost:5501",
                "http://localhost:5501",
                "http://localhost:7030",
                "http://127.0.0.1:5501",
                "https://127.0.0.1:5501",
                "http://127.0.0.1:5500",
                "https://127.0.0.1:5500",
                "https://dhnpcc9v-5500.use2.devtunnels.ms"


            )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();

    });
});



////
builder.Services.AddControllers();

//Agregar DBContext e inyecctarlo

builder.Services.AddDbContext<ColegContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("ColegConnection"));
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors("NuevaPolitica");

app.MapControllers();

app.Run();

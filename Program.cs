using Microsoft.EntityFrameworkCore;
using SANTI_API.Context;
using SANTI_API.Models;
using SANTI_API.Repository;
using System;
using System.Reflection;
using System.Security.Cryptography;

const string Micors = "MiCors";
const string Origin = "https://localhost:7030";
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
builder.Services.AddDbContext<SANTIContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IRepository<Usuario>, UsuarioRepository>();
builder.Services.AddScoped<IRepository<PacPaciente>, PacienteRepository>();
builder.Services.AddScoped<IRepository<MedMedico>, MedicoRepository>();
builder.Services.AddScoped<IRepository<CmeCitaMedica>, CitaMedicaRepository>();

builder.Services.AddCors(p =>
{
    p.AddPolicy(name: Micors,
                builder =>
                {
                    builder.WithOrigins(Origin)
                    .AllowAnyMethod()
                    .AllowAnyHeader();
                });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors(Micors);
}




app.UseHttpsRedirection();
app.UseCors(Micors);

app.UseAuthorization();

app.MapControllers();

app.Run();

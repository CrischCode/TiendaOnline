using E_Commerce.API.Data;
using Microsoft.EntityFrameworkCore;
using E_Commerce.API.Interfaces;
using E_Commerce.API.Service;

var builder = WebApplication.CreateBuilder(args);

//configuracion para la conexión al DbContext (PostgreSQL)
builder.Services.AddDbContext<DbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CadenaConexion")));

//controladores
builder.Services.AddControllers();

//dependencias 
builder.Services.AddScoped<IPersonaService, PersonaService>();

//configiracion para Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


//configiracion para el pipeline de solicitudes HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
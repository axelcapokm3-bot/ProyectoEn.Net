using Capa.Aplicacion.Servicios;
using Capa.Dominio.Interfaces;
using Capa.Infraestructura.Repositorios;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Capa.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Registro de Swagger y Servicios
      
            builder.Services.AddOpenApi();
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Registro de tu arquitectura Onion
            builder.Services.AddScoped<IRepositorioCuentas, RepositorioCuentas>();
            builder.Services.AddScoped<ServicioCuenta>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
            
        }
    }
}
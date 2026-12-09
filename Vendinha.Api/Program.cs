using Vendinha.Dados;
using Vendinha.Negocio;

namespace Vendinha.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            var banco = new BancoDados(builder.Configuration.GetConnectionString("Vendinha"));
            banco.CriarTabelas();
            builder.Services.AddSingleton(banco);
            builder.Services.AddScoped<VendinhaNegocio>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.MapControllers();
            app.Run();
        }
    }
}

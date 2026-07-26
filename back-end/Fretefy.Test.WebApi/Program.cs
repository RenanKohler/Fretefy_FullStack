using Fretefy.Test.Infra.EntityFramework;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.IO;

namespace Fretefy.Test.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            AplicarMigrations(host);

            host.Run();
        }

        /// <summary>
        /// Aplica as migrations pendentes na inicialização para que o banco SQLite seja criado
        /// e evoluído automaticamente, sem passo manual de setup.
        /// </summary>
        private static void AplicarMigrations(IHost host)
        {
            using (var scope = host.Services.CreateScope())
            {
                var provider = scope.ServiceProvider;

                try
                {
                    var context = provider.GetRequiredService<TestDbContext>();

                    GarantirDiretorioDoBanco(context);
                    context.Database.Migrate();
                }
                catch (Exception exception)
                {
                    provider.GetRequiredService<ILogger<Program>>()
                        .LogError(exception, "Não foi possível aplicar as migrations do banco de dados.");

                    throw;
                }
            }
        }

        /// <summary>
        /// O SQLite não cria a pasta do arquivo de banco; garantimos isso antes de migrar.
        /// </summary>
        private static void GarantirDiretorioDoBanco(TestDbContext context)
        {
            var caminho = context.Database.GetDbConnection().DataSource;

            if (string.IsNullOrWhiteSpace(caminho))
                return;

            var diretorio = Path.GetDirectoryName(caminho);

            if (!string.IsNullOrWhiteSpace(diretorio) && !Directory.Exists(diretorio))
                Directory.CreateDirectory(diretorio);
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}

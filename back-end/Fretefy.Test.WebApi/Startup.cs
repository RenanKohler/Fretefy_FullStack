using Fretefy.Test.Application.Interfaces;
using Fretefy.Test.Application.Services;
using Fretefy.Test.Domain.Interfaces;
using Fretefy.Test.Domain.Interfaces.Repositories;
using Fretefy.Test.Domain.Services;
using Fretefy.Test.Infra.EntityFramework;
using Fretefy.Test.Infra.EntityFramework.Repositories;
using Fretefy.Test.Infra.Exportacao;
using Fretefy.Test.WebApi.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using System;
using System.Linq;

namespace Fretefy.Test.WebApi
{
    public class Startup
    {
        private const string PoliticaCors = "FrontEnd";

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<TestDbContext>(options =>
            {
                options.UseSqlite(Configuration.GetConnectionString("TestDb"));
            });

            // Os repositórios dependem de DbContext; o factory garante que eles recebam a MESMA
            // instância de TestDbContext da requisição, e não uma segunda instância paralela.
            services.AddScoped<DbContext>(provider => provider.GetRequiredService<TestDbContext>());

            ConfigureInfraService(services);
            ConfigureDomainService(services);
            ConfigureApplicationService(services);
            ConfigureCors(services);

            services.AddControllers();

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Fretefy | Cadastro de Regiões",
                    Version = "v1",
                    Description = "API REST do cadastro de regiões e do seletor de cidades."
                });
            });
        }

        /// <summary>
        /// Camada de aplicação: orquestra os casos de uso e expõe DTOs para os controllers.
        /// </summary>
        private void ConfigureApplicationService(IServiceCollection services)
        {
            services.AddScoped<IRegiaoAppService, RegiaoAppService>();
            services.AddScoped<ICidadeAppService, CidadeAppService>();
        }

        private void ConfigureDomainService(IServiceCollection services)
        {
            services.AddScoped<ICidadeService, CidadeService>();
            services.AddScoped<IRegiaoService, RegiaoService>();
        }

        private void ConfigureInfraService(IServiceCollection services)
        {
            services.AddScoped<ICidadeRepository, CidadeRepository>();
            services.AddScoped<IRegiaoRepository, RegiaoRepository>();
            services.AddScoped<IRegiaoExportador, RegiaoExcelExportador>();
        }

        private void ConfigureCors(IServiceCollection services)
        {
            var origens = Configuration.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>();

            services.AddCors(options => options.AddPolicy(PoliticaCors, builder =>
            {
                if (origens.Any())
                    builder.WithOrigins(origens);
                else
                    builder.AllowAnyOrigin();

                builder.AllowAnyHeader()
                    .AllowAnyMethod()
                    // Necessário para o front-end conseguir ler o nome do arquivo na exportação.
                    .WithExposedHeaders("Content-Disposition");
            }));
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseMiddleware<ExceptionHandlerMiddleware>();

            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Fretefy | Cadastro de Regiões v1");
                options.RoutePrefix = "swagger";
            });

            app.UseRouting();

            app.UseCors(PoliticaCors);

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}

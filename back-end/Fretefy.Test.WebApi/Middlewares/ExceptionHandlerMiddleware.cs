using Fretefy.Test.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace Fretefy.Test.WebApi.Middlewares
{
    /// <summary>
    /// Traduz as exceções conhecidas do domínio em respostas HTTP, mantendo os controllers
    /// livres de try/catch e devolvendo sempre o mesmo contrato de erro para o front-end.
    /// </summary>
    public class ExceptionHandlerMiddleware
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;

        public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DomainException exception)
            {
                await ResponderAsync(context, HttpStatusCode.BadRequest, exception.Message);
            }
            catch (EntidadeNaoEncontradaException exception)
            {
                await ResponderAsync(context, HttpStatusCode.NotFound, exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Falha não tratada ao processar {Metodo} {Caminho}.",
                    context.Request.Method, context.Request.Path);

                await ResponderAsync(context, HttpStatusCode.InternalServerError,
                    "Ocorreu um erro inesperado ao processar a requisição.");
            }
        }

        private static Task ResponderAsync(HttpContext context, HttpStatusCode status, string mensagem)
        {
            if (context.Response.HasStarted)
                return Task.CompletedTask;

            context.Response.Clear();
            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/json; charset=utf-8";

            var corpo = JsonSerializer.Serialize(new { mensagem }, JsonOptions);

            return context.Response.WriteAsync(corpo);
        }
    }
}

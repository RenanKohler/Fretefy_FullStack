using Fretefy.Test.Application.DTOs;
using Fretefy.Test.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace Fretefy.Test.WebApi.Controllers
{
    [Route("api/cidade")]
    [ApiController]
    public class CidadeController : ControllerBase
    {
        private readonly ICidadeAppService _cidadeAppService;

        public CidadeController(ICidadeAppService cidadeAppService)
        {
            _cidadeAppService = cidadeAppService;
        }

        /// <summary>
        /// Alimenta o seletor de cidades do front-end, com filtro opcional por UF ou por termo.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CidadeDto>), 200)]
        public IActionResult List([FromQuery] string uf, [FromQuery] string terms)
        {
            return Ok(_cidadeAppService.Listar(uf, terms));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(CidadeDto), 200)]
        public IActionResult Get(Guid id)
        {
            return Ok(_cidadeAppService.Obter(id));
        }
    }
}

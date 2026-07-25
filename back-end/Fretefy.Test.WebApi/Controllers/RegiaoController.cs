using Fretefy.Test.Application.DTOs;
using Fretefy.Test.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace Fretefy.Test.WebApi.Controllers
{
    [Route("api/regiao")]
    [ApiController]
    public class RegiaoController : ControllerBase
    {
        private readonly IRegiaoAppService _regiaoAppService;

        public RegiaoController(IRegiaoAppService regiaoAppService)
        {
            _regiaoAppService = regiaoAppService;
        }

        /// <summary>
        /// Lista as regiões cadastradas, com filtro opcional por termo (nome da região ou cidade)
        /// e por situação.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<RegiaoDto>), 200)]
        public IActionResult List([FromQuery] string terms, [FromQuery] bool? ativa)
        {
            return Ok(_regiaoAppService.Listar(terms, ativa));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(RegiaoDto), 200)]
        [ProducesResponseType(404)]
        public IActionResult Get(Guid id)
        {
            return Ok(_regiaoAppService.Obter(id));
        }

        [HttpPost]
        [ProducesResponseType(typeof(RegiaoDto), 201)]
        [ProducesResponseType(400)]
        public IActionResult Create([FromBody] SalvarRegiaoRequest request)
        {
            var regiao = _regiaoAppService.Criar(request);

            return CreatedAtAction(nameof(Get), new { id = regiao.Id }, regiao);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(RegiaoDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult Update(Guid id, [FromBody] SalvarRegiaoRequest request)
        {
            return Ok(_regiaoAppService.Atualizar(id, request));
        }

        /// <summary>
        /// Ativa ou desativa a região sem exigir o reenvio do cadastro completo.
        /// </summary>
        [HttpPatch("{id:guid}/situacao")]
        [ProducesResponseType(typeof(RegiaoDto), 200)]
        [ProducesResponseType(404)]
        public IActionResult AlterarSituacao(Guid id, [FromBody] AlterarSituacaoRequest request)
        {
            return Ok(_regiaoAppService.AlterarSituacao(id, request?.Ativa ?? false));
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public IActionResult Delete(Guid id)
        {
            _regiaoAppService.Remover(id);

            return NoContent();
        }

        /// <summary>
        /// Exporta a listagem de regiões em planilha (XLSX), respeitando os mesmos filtros da listagem.
        /// </summary>
        [HttpGet("exportar")]
        [ProducesResponseType(200)]
        public IActionResult Exportar([FromQuery] string terms, [FromQuery] bool? ativa)
        {
            var arquivo = _regiaoAppService.Exportar(terms, ativa);

            return File(arquivo.Conteudo, arquivo.ContentType, arquivo.NomeArquivo);
        }
    }
}

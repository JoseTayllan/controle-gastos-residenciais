using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RelatoriosController : ControllerBase
    {
         private readonly RelatorioService _service;

        public RelatoriosController(RelatorioService service)
        {
            _service = service;
        }

        /// <summary>
        /// Consulta de totais por pessoa.
        /// </summary>
        [HttpGet("pessoas")]
        public async Task<IActionResult> TotaisPorPessoa()
        {
            var resultado = await _service.TotaisPorPessoaAsync();
            return Ok(resultado);
        }

        /// <summary>
        /// Totais gerais do sistema.
        /// </summary>
        [HttpGet("geral")]
        public async Task<IActionResult> TotaisGerais()
        {
            var resultado = await _service.TotaisGeraisAsync();
            return Ok(resultado);
        }

        /// <summary>
        /// (Opcional) Totais por categoria.
        /// </summary>
        [HttpGet("categorias")]
        public async Task<IActionResult> TotaisPorCategoria()
        {
            var resultado = await _service.TotaisPorCategoriaAsync();
            return Ok(resultado);
        }
    }
    
}
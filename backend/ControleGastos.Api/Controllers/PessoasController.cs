using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using ControleGastos.Api.Models;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoasController : ControllerBase
    {
         private readonly PessoaService _service;

        public PessoasController(PessoaService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todas as pessoas cadastradas.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<Pessoa>>> Listar()
        {
            var pessoas = await _service.ListarAsync();
            return Ok(pessoas);
        }

        /// <summary>
        /// Cria uma nova pessoa.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Pessoa>> Criar(Pessoa pessoa)
        {
            var criada = await _service.CriarAsync(pessoa);
            return CreatedAtAction(nameof(Listar), new { id = criada.Id }, criada);
        }

        /// <summary>
        /// Remove uma pessoa pelo id (com cascade delete das transações).
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Deletar(int id)
        {
            var removida = await _service.DeletarAsync(id);
            if (!removida)
                return NotFound();

            return NoContent();
        }
    }
    
}
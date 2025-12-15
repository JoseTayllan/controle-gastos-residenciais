using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using ControleGastos.Api.Models;
using ControleGastos.Api.Services;

using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransacoesController : ControllerBase
    {
        private readonly TransacaoService _service;

        public TransacoesController(TransacaoService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todas as transações (DTO para evitar ciclo de serialização).
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<TransacaoDto>>> Listar()
        {
            var transacoes = await _service.ListarAsync();

            var resultado = transacoes.Select(t => new TransacaoDto
            {
                Id = t.Id,
                Descricao = t.Descricao,
                Valor = t.Valor,
                Tipo = t.Tipo?.ToString() ?? string.Empty,
                Pessoa = t.Pessoa?.Nome ?? string.Empty,
                Categoria = t.Categoria?.Descricao ?? string.Empty
            }).ToList();

            return Ok(resultado);
        }

        /// <summary>
        /// Cria uma nova transação respeitando as regras de negócio.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> Criar(Transacao transacao)
        {
            try
            {
                var criada = await _service.CriarAsync(transacao);

                return CreatedAtAction(
                    nameof(Listar),
                    new { id = criada.Id },
                    new { criada.Id }
                );
            }
            catch (Exception ex)
            {
                // Erro de regra de negócio tratado para o frontend
                return BadRequest(new { erro = ex.Message });
            }
        }
    }
}

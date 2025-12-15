using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ControleGastos.Api.Data;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Services
{
  /// <summary>
    /// Serviço responsável por consultas e relatórios financeiros.
    /// </summary>
    public class RelatorioService
    {
        private readonly AppDbContext _context;

        public RelatorioService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retorna o resumo financeiro por pessoa.
        /// </summary>
        public async Task<List<PessoaResumoDto>> TotaisPorPessoaAsync()
        {
            return await _context.Pessoas
                .Select(p => new PessoaResumoDto
                {
                    PessoaId = p.Id,
                    Nome = p.Nome,
                    TotalReceitas = p.Transacoes
                        .Where(t => t.Tipo == TipoTransacao.Receita)
                        .Sum(t => (decimal?)t.Valor) ?? 0,

                    TotalDespesas = p.Transacoes
                        .Where(t => t.Tipo == TipoTransacao.Despesa)
                        .Sum(t => (decimal?)t.Valor) ?? 0
                })
                .ToListAsync();
        }

        /// <summary>
        /// Retorna os totais gerais do sistema.
        /// </summary>
        public async Task<TotaisGeraisDto> TotaisGeraisAsync()
        {
            var totalReceitas = await _context.Transacoes
                .Where(t => t.Tipo == TipoTransacao.Receita)
                .SumAsync(t => (decimal?)t.Valor) ?? 0;

            var totalDespesas = await _context.Transacoes
                .Where(t => t.Tipo == TipoTransacao.Despesa)
                .SumAsync(t => (decimal?)t.Valor) ?? 0;

            return new TotaisGeraisDto
            {
                TotalReceitas = totalReceitas,
                TotalDespesas = totalDespesas
            };
        }

        /// <summary>
        /// (Opcional) Retorna o resumo financeiro por categoria.
        /// </summary>
        public async Task<List<CategoriaResumoDto>> TotaisPorCategoriaAsync()
        {
            return await _context.Categorias
                .Select(c => new CategoriaResumoDto
                {
                    CategoriaId = c.Id,
                    Descricao = c.Descricao,
                    TotalReceitas = _context.Transacoes
                        .Where(t => t.CategoriaId == c.Id && t.Tipo == TipoTransacao.Receita)
                        .Sum(t => (decimal?)t.Valor) ?? 0,

                    TotalDespesas = _context.Transacoes
                        .Where(t => t.CategoriaId == c.Id && t.Tipo == TipoTransacao.Despesa)
                        .Sum(t => (decimal?)t.Valor) ?? 0
                })
                .ToListAsync();
        }
    }
}
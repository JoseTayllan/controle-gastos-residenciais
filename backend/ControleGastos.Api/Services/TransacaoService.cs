using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ControleGastos.Api.Data;
using ControleGastos.Api.Models;
using ControleGastos.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Services
{
   /// <summary>
    /// Serviço responsável pelas regras de negócio de Transações.
    /// </summary>
    public class TransacaoService
    {
        private readonly AppDbContext _context;

        public TransacaoService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lista todas as transações.
        /// </summary>
        public async Task<List<Transacao>> ListarAsync()
        {
            return await _context.Transacoes
                .Include(t => t.Pessoa)
                .Include(t => t.Categoria)
                .ToListAsync();
        }

        /// <summary>
        /// Cria uma nova transação respeitando as regras de negócio.
        /// </summary>
        public async Task<Transacao> CriarAsync(Transacao transacao)
        {
            var pessoa = await _context.Pessoas.FindAsync(transacao.PessoaId)
                ?? throw new Exception("Pessoa não encontrada.");

            var categoria = await _context.Categorias.FindAsync(transacao.CategoriaId)
                ?? throw new Exception("Categoria não encontrada.");

            // Regra: menor de idade só pode ter despesa
            if (pessoa.Idade < 18 && transacao.Tipo == TipoTransacao.Receita)
                throw new Exception("Pessoa menor de idade não pode registrar receitas.");

            // Regra: categoria deve ser compatível com o tipo da transação
            if (categoria.Finalidade != FinalidadeCategoria.Ambas)
            {
                if ((transacao.Tipo == TipoTransacao.Despesa && categoria.Finalidade != FinalidadeCategoria.Despesa) ||
                    (transacao.Tipo == TipoTransacao.Receita && categoria.Finalidade != FinalidadeCategoria.Receita))
                {
                    throw new Exception("Categoria incompatível com o tipo da transação.");
                }
            }

            _context.Transacoes.Add(transacao);
            await _context.SaveChangesAsync();

            return transacao;
        }
    }
}
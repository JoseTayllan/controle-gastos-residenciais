using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ControleGastos.Api.Models;
using ControleGastos.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Services
{
    /// <summary>
    /// Serviço responsável pelas regras de negócio relacionadas à Pessoa.
    /// </summary>
    public class PessoaService
    {
        private readonly AppDbContext _context;

        public PessoaService(AppDbContext context)
        {
            _context = context;
        }
          /// <summary>
        /// Retorna todas as pessoas cadastradas.
        /// </summary>
        public async Task<List<Pessoa>> ListarAsync()
        {
            return await _context.Pessoas.ToListAsync();
        }

        /// <summary>
        /// Cria uma nova pessoa.
        /// </summary>
        public async Task<Pessoa> CriarAsync(Pessoa pessoa)
        {
            _context.Pessoas.Add(pessoa);
            await _context.SaveChangesAsync();
            return pessoa;
        }

        /// <summary>
        /// Remove uma pessoa e todas as suas transações associadas.
        /// </summary>
        public async Task<bool> DeletarAsync(int id)
        {
            var pessoa = await _context.Pessoas.FindAsync(id);
            if (pessoa == null)
                return false;

            _context.Pessoas.Remove(pessoa);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
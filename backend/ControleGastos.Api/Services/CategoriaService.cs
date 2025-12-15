using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ControleGastos.Api.Data;
using ControleGastos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Services
{
    /// <summary>
    /// Serviço responsável pelas regras de negócio de Categoria.
    /// </summary>
    public class CategoriaService
    {
         private readonly AppDbContext _context;

        public CategoriaService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lista todas as categorias.
        /// </summary>
        public async Task<List<Categoria>> ListarAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        /// <summary>
        /// Cria uma nova categoria.
        /// </summary>
        public async Task<Categoria> CriarAsync(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }
    }
}
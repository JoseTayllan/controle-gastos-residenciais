using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

using ControleGastos.Api.Models;

namespace ControleGastos.Api.Data
{
    /// <summary>
    /// Contexto do banco de dados da aplicação.
    /// Centraliza o acesso às entidades persistidas.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public  AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }
        public DbSet<Pessoa> Pessoas => Set<Pessoa>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Transacao> Transacoes => Set<Transacao>();
         protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuração de cascade delete:
            // Ao remover uma Pessoa, todas as Transações associadas são removidas automaticamente.
            modelBuilder.Entity<Pessoa>()
                .HasMany(p => p.Transacoes)
                .WithOne(t => t.Pessoa!)
                .HasForeignKey(t => t.PessoaId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}
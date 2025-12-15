using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using ControleGastos.Api.Models.Enums;

namespace ControleGastos.Api.Models
{
   /// <summary>
    /// Representa uma transação financeira realizada por uma pessoa.
    /// </summary>
    public class Transacao
    {
        public int Id { get; set; }

        [Required]
        public string Descricao { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Valor { get; set; }

        [Required]
        public TipoTransacao? Tipo { get; set; }

        // Relacionamento com Categoria
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        // Relacionamento com Pessoa
        public int PessoaId { get; set; }
        public Pessoa? Pessoa { get; set; }
    }
}
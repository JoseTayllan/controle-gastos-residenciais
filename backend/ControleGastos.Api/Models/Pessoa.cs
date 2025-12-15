using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations; 


namespace ControleGastos.Api.Models
{
 /// <summary>
    /// Representa uma pessoa do sistema.
    /// </summary>
    public class Pessoa
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = string.Empty;

        [Range(0, 150)]
        public int Idade { get; set; }

        // Relacionamento: uma pessoa pode ter várias transações
        public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
    }
}
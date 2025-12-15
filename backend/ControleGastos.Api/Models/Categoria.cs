using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using ControleGastos.Api.Models.Enums;

namespace ControleGastos.Api.Models
{
 /// <summary>
    /// Representa uma categoria financeira (ex: Alimentação, Salário).
    /// </summary>
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        public FinalidadeCategoria? Finalidade { get; set; }
    }
}
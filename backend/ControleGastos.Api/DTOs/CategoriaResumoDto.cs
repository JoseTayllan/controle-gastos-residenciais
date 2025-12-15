using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ControleGastos.Api.DTOs
{
    /// <summary>
    /// Resumo financeiro por categoria.
    /// </summary>
    public class CategoriaResumoDto
    {
        public int CategoriaId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal TotalReceitas { get; set; }
        public decimal TotalDespesas { get; set; }
        public decimal Saldo => TotalReceitas - TotalDespesas;
    }
}
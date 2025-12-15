using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ControleGastos.Api.DTOs
{
  /// <summary>
    /// Totais gerais do sistema.
    /// </summary>
    public class TotaisGeraisDto
    {
        public decimal TotalReceitas { get; set; }
        public decimal TotalDespesas { get; set; }
        public decimal SaldoLiquido => TotalReceitas - TotalDespesas;
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ControleGastos.Api.Models.Enums
{
     /// <summary>
    /// Define o tipo de uma transação financeira.
    /// </summary>
    public enum TipoTransacao
    {
        Despesa  = 1,
        Receita = 2
    }
}
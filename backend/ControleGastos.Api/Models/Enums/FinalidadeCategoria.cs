using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ControleGastos.Api.Models.Enums
{
    /// <summary>
    /// Define para qual tipo de transação a categoria pode ser utilizada.
    /// </summary>
    public enum  FinalidadeCategoria
    {
        Despesa = 1,
        Receita = 2,
        Ambas = 3
    }
}
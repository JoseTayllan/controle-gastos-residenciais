using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using ControleGastos.Api.Models;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class  CategoriasController : ControllerBase
    {
        private readonly CategoriaService _service;

        public CategoriasController(CategoriaService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todas as categorias.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<Categoria>>> Listar()
        {
            var categorias = await _service.ListarAsync();
            return Ok(categorias);
        }

        /// <summary>
        /// Cria uma nova categoria.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Categoria>> Criar(Categoria categoria)
        {
            var criada = await _service.CriarAsync(categoria);
            return CreatedAtAction(nameof(Listar), new { id = criada.Id }, criada);
        }
    }
        
  
}
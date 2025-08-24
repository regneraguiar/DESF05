using DESF05.Controllers.Interface;
using DESF05.Model;
using DESF05.Repository.Interface;
using Microsoft.AspNetCore.Mvc;

namespace DESF05.Controllers
{
    [ApiController]
    [Route("produto")]
    public class ProdutoController : Controller, IBaseController<Produto>
    {
        private readonly IProdutoRepository _produtoRepository;
        public ProdutoController(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        [HttpGet("count")]
        public IActionResult Count()
        {
            return Ok(_produtoRepository.Count());
        }

        [HttpPost("create")]
        public IActionResult Create([FromBody] Produto obj)
        {
            return Ok(_produtoRepository.Create(obj));
        }

        [HttpPost("delete")]
        public IActionResult Delete([FromBody] int id)
        {
            return Ok(_produtoRepository.Delete(id));
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var produtos = _produtoRepository.GetAll();

            if (produtos == null || !produtos.Any())
                return NotFound("Nenhum item encontrado.");

            return Ok(produtos);
        }

        [HttpPost("getbyid")]
        public IActionResult GetById([FromBody] int id)
        {
            var produto = _produtoRepository.GetById(id);

            if (produto == null)
                return NotFound("Nenhum item encontrado.");

            return Ok(produto);
        }

        [HttpPost("getbyname")]
        public IActionResult GetByName([FromBody] string name)
        {
            var produto = _produtoRepository.GetByName(name);

            if (produto == null)
                return NotFound("Nenhum item encontrado.");

            return Ok(produto);
        }

        [HttpPost("update")]
        public IActionResult Update([FromBody] Produto obj)
        {
            return Ok(_produtoRepository.Update(obj));
        }
    }
}

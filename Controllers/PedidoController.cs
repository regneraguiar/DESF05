using DESF05.Controllers.Interface;
using DESF05.Model;
using DESF05.Repository.Interface;
using Microsoft.AspNetCore.Mvc;

namespace DESF05.Controllers
{
    [ApiController]
    [Route("pedido")]
    public class PedidoController : Controller, IPedidoController
    {
        private readonly IPedidoRepository _pedidoRepository;

        public PedidoController(IPedidoRepository pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }

        [HttpGet("count")]
        public IActionResult Count()
        {
            return Ok(_pedidoRepository.Count());
        }

        [HttpPost("create")]
        public IActionResult Create([FromBody] Pedido obj)
        {
            return Ok(_pedidoRepository.Create(obj));
        }

        [HttpPost("delete")]
        public IActionResult Delete([FromBody] int id)
        {
            return Ok(_pedidoRepository.Delete(id));
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var pedidos = _pedidoRepository.GetAll();

            if (pedidos == null || !pedidos.Any())
                return NotFound("Nenhum item encontrado.");

            return Ok(pedidos);
        }

        [HttpPost("getbyid")]
        public IActionResult GetById([FromBody] int id)
        {
            var produto = _pedidoRepository.GetById(id);

            if (produto == null)
                return NotFound("Nenhum item encontrado.");

            return Ok(produto);
        }

        [HttpPost("update")]
        public IActionResult Update([FromBody] Pedido obj)
        {
            return Ok(_pedidoRepository.Update(obj));
        }
    }
}

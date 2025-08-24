using DESF05.Controllers.Interface;
using DESF05.Model;
using DESF05.Repository.Interface;
using Microsoft.AspNetCore.Mvc;

namespace DESF05.Controllers
{
    [ApiController]
    [Route("cliente")]
    public class ClienteController : Controller, IClienteController
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteController(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        [HttpGet("count")]
        public IActionResult Count()
        {
            return Ok(_clienteRepository.Count());
        }

        [HttpPost("create")]
        public IActionResult Create([FromBody] Cliente obj)
        {
            return Ok(_clienteRepository.Create(obj));
        }

        [HttpPost("delete")]
        public IActionResult Delete([FromBody] int id)
        {
            return Ok(_clienteRepository.Delete(id));
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var clientes = _clienteRepository.GetAll();

            if (clientes == null || !clientes.Any())
                return NotFound("Nenhum item encontrado.");

            return Ok(clientes);
        }

        [HttpPost("getbyid")]
        public IActionResult GetById([FromBody] int id)
        {
            var cliente = _clienteRepository.GetById(id);

            if (cliente == null)
                return NotFound("Nenhum item encontrado.");

            return Ok(cliente);
        }

        [HttpPost("getbyname")]
        public IActionResult GetByName([FromBody] string name)
        {
            var cliente = _clienteRepository.GetByName(name);

            if (cliente == null)
                return NotFound("Nenhum item encontrado.");

            return Ok(cliente);
        }

        [HttpPost("update")]
        public IActionResult Update([FromBody] Cliente obj)
        {
            return Ok(_clienteRepository.Update(obj));
        }
    }
}

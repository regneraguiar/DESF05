using DESF05.Model;
using Microsoft.AspNetCore.Mvc;

namespace DESF05.Controllers.Interface
{
    public interface IClienteController : IBaseController<Cliente>
    {
        IActionResult GetByName([FromBody] string name);
    }
}

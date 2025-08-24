using DESF05.Model;
using Microsoft.AspNetCore.Mvc;

namespace DESF05.Controllers.Interface
{
    public interface IProdutoController : IBaseController<Produto>
    {
        IActionResult GetByName([FromBody] string name);
    }
}

using Microsoft.AspNetCore.Mvc;

namespace DESF05.Controllers.Interface
{
    public interface IBaseController<T> where T : class
    {
        IActionResult Create([FromBody]T obj);
        IActionResult Update([FromBody]T obj);
        IActionResult Delete([FromBody] int id);
        IActionResult GetById([FromBody]int id);
        IActionResult GetAll();
        IActionResult Count();
    }
}

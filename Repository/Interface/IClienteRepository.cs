using DESF05.Model;
using Microsoft.AspNetCore.Mvc;

namespace DESF05.Repository.Interface
{
    public interface IClienteRepository: IDbBase<Cliente>
    {
        Cliente? GetByName([FromBody] string name);
    }
}

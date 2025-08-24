using DESF05.Model;
using Microsoft.AspNetCore.Mvc;

namespace DESF05.Repository.Interface
{
    public interface IProdutoRepository: IDbBase<Produto>
    {
        Produto? GetByName([FromBody] string name);
    }
}

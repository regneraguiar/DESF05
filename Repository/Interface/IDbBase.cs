using Microsoft.AspNetCore.Mvc;

namespace DESF05.Repository.Interface
{
    public interface IDbBase<T> where T : class
    {
        bool Create([FromBody] T obj);
        bool Update([FromBody] T obj);
        bool Delete([FromBody] int id);
        T? GetById([FromBody] int id);
        IEnumerable<T>? GetAll();
        int Count();
    }
}

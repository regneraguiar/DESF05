using DESF05.Model;
using DESF05.Repository.Interface;
using Microsoft.AspNetCore.Mvc;

namespace DESF05.Repository
{
    public class ProdutoRepository : IProdutoRepository
    {
        // Banco de dados em memória
        private static List<Produto> _produtos = [];
        private static int _nextId = 1;

        public int Count()
        {
            return _produtos.Count;
        }

        public bool Create([FromBody] Produto obj)
        {
            if (obj == null || string.IsNullOrWhiteSpace(obj.Name))
                return false;

            obj.Id = _nextId++;
            _produtos.Add(obj);
            return true;
        }

        public bool Delete([FromBody] int id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
                return false;

            _produtos.Remove(produto);
            return true;
        }

        public IEnumerable<Produto> GetAll()
        {
            return _produtos;
        }

        public Produto? GetById([FromBody] int id)
        {
            return _produtos.FirstOrDefault(p => p.Id == id);
        }

        public Produto? GetByName([FromBody] string name)
        {
            return _produtos.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? null;
        }

        public bool Update([FromBody] Produto obj)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == obj.Id);
            if (produto == null)
                return false;

            produto.Name = obj.Name;
            return true;
        }
    }
}

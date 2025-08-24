using DESF05.Model;
using DESF05.Repository.Interface;
using Microsoft.AspNetCore.Mvc;

namespace DESF05.Repository
{
    public class PedidoRepository : IPedidoRepository
    {
        private static List<Pedido> _pedidos = [];
        private static int _nextId = 1;

        public int Count()
        {
            return _pedidos.Count;
        }

        public bool Create([FromBody] Pedido obj)
        {
            if (obj == null || obj.Cliente == null || !obj.PedidoProduto.Any())
                return false;

            obj.Id = _nextId++;
            _pedidos.Add(obj);
            return true;
        }

        public bool Delete([FromBody] int id)
        {
            var pedido = _pedidos.FirstOrDefault(p => p.Id == id);
            if (pedido == null)
                return false;

            _pedidos.Remove(pedido);
            return true;
        }

        public IEnumerable<Pedido> GetAll()
        {
            return _pedidos;
        }

        public Pedido? GetById([FromBody] int id)
        {
            return _pedidos.FirstOrDefault(p => p.Id == id);
        }

        public bool Update([FromBody] Pedido obj)
        {
            var pedido = _pedidos.FirstOrDefault(p => p.Id == obj.Id);
            if (pedido == null)
                return false;

            pedido.Id = obj.Id;
            return true;
        }
    }
}

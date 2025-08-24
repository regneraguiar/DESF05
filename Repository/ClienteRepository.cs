using DESF05.Model;
using DESF05.Repository.Interface;
using Microsoft.AspNetCore.Mvc;

namespace DESF05.Repository
{
    public class ClienteRepository : IClienteRepository
    {
        private static List<Cliente> _clientes = [];
        private static int _nextId = 1;

        public int Count()
        {
            return _clientes.Count;
        }

        public bool Create([FromBody] Cliente obj)
        {
            if (obj == null || string.IsNullOrWhiteSpace(obj.Name))
                return false;

            obj.Id = _nextId++;
            _clientes.Add(obj);
            return true;
        }

        public bool Delete([FromBody] int id)
        {
            var cliente = _clientes.FirstOrDefault(p => p.Id == id);
            if (cliente == null)
                return false;

            _clientes.Remove(cliente);
            return true;
        }

        public IEnumerable<Cliente> GetAll()
        {
            return _clientes;
        }

        public Cliente? GetById([FromBody] int id)
        {
            return _clientes.FirstOrDefault(p => p.Id == id);
        }

        public Cliente? GetByName([FromBody] string name)
        {
            return _clientes.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? null;
        }

        public bool Update([FromBody] Cliente obj)
        {
            var cliente = _clientes.FirstOrDefault(p => p.Id == obj.Id);
            if (cliente == null)
                return false;

            cliente.Name = obj.Name;
            return true;
        }
    }
}

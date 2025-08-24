using DESF05.Model.Interface;

namespace DESF05.Model
{
    public class Pedido : IPedido
    {
        public int Id { get; set; }
        public required Cliente Cliente { get; set; }
        public required IEnumerable<PedidoProduto> PedidoProduto { get; set; }
    }
}

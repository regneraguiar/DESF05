namespace DESF05.Model.Interface
{
    public interface IPedido : IEntityBase
    {
        Cliente Cliente { get; set; }
        IEnumerable<PedidoProduto> PedidoProduto { get; set; }
    }
}

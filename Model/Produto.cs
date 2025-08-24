using DESF05.Model.Interface;

namespace DESF05.Model
{
    public class Produto : IProduto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}

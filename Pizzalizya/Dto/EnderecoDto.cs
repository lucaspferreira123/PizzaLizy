using Pizzalizya.Domain.Entities;
using Pizzalizya.Domain.Enums;

namespace Pizzalizya.Dto
{
    public class EnderecoDto
    {
        public Guid IdExterno { get; set; }
        public string Rua { get; set; }
        public string Bairo { get; set; }
        public string Cidade { get; set; }
        public int Numero { get; set; }
    }
}

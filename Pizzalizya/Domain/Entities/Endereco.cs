using Pizzalizya.Domain.Entities.Base;
using Pizzalizya.Domain.Enums;
using Pizzalizya.Dto;
using System.Runtime.CompilerServices;

namespace Pizzalizya.Domain.Entities
{
    public class Endereco : Entity
    {
        public string Rua { get; set; }
        public string Bairo { get; set; }
        public string Cidade { get; set; }
        public int Numero { get; set; }

        private Endereco() { }
        protected Endereco(Guid IdEmpresa, Guid IdUsuario, string Rua, string Bairo, string Cidade, int Numero) : base(IdEmpresa, IdUsuario)
        {
            this.Rua = Rua;
            this.Bairo = Bairo;
            this.Cidade = Cidade;
        }

        public static Endereco Criar(
            Guid IdEmpresa,
            Guid IdUsuario,
            string Rua,
            string Bairo,
            string Cidade,
            int Numero)
        {
            var endereco = new Endereco(IdEmpresa, IdUsuario, Rua, Bairo, Cidade, Numero);

            return new Endereco(IdEmpresa, IdUsuario, Rua, Bairo, Cidade, Numero);
        }
    }
}



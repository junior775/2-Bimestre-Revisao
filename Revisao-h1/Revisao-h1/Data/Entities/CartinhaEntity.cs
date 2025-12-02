using System;

namespace PapaiNoel.Data.Entities
{
    public class CartinhaEntity
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = null!;
        public string Rua { get; set; } = null!;
        public string Numero { get; set; } = null!;
        public string Bairro { get; set; } = null!;
        public string Cidade { get; set; } = null!;
        public string Estado { get; set; } = null!;
        public string Cep { get; set; } = null!;
        public int Idade { get; set; }
        public string TextoCarta { get; set; } = null!;
    }
}
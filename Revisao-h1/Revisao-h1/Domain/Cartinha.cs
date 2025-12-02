
using System;

namespace PapaiNoel.Domain
{
    public sealed class Cartinha
    {
        public Guid Id { get; private set; }
        public string Nome { get; }
        public Endereco Endereco { get; }
        public int Idade { get; }
        public string TextoCarta { get; }

        public Cartinha(string nome, Endereco endereco, int idade, string textoCarta)
        {
            if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório.");
            if (nome.Length < 3 || nome.Length > 255) throw new ArgumentException("Nome deve ter entre 3 e 255 caracteres.");
            if (endereco == null) throw new ArgumentException("Endereço é obrigatório.");
            if (idade < 0) throw new ArgumentException("Idade inválida.");
            if (idade >= 15) throw new ArgumentException("Crianças maiores de 14 anos não são aceitas.");
            if (string.IsNullOrWhiteSpace(textoCarta)) throw new ArgumentException("Texto da carta é obrigatório.");
            if (textoCarta.Length > 500) throw new ArgumentException("Texto da carta deve ter no máximo 500 caracteres.");

            Id = Guid.NewGuid();
            Nome = nome;
            Endereco = endereco;
            Idade = idade;
            TextoCarta = textoCarta;
        }

        internal Cartinha(Guid id, string nome, Endereco endereco, int idade, string textoCarta)
        {
            Id = id;
            Nome = nome;
            Endereco = endereco;
            Idade = idade;
            TextoCarta = textoCarta;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using PapaiNoel.Data.Entities;
using PapaiNoel.Domain;

namespace PapaiNoel.Data
{
    public class CartinhaRepositoryEf : ICartinhaRepository
    {
        private readonly PapaiNoelDbContext _db;

        public CartinhaRepositoryEf(PapaiNoelDbContext db)
        {
            _db = db;
        }

        public async Task<Cartinha> CreateAsync(Cartinha cartinha)
        {
            var entity = new CartinhaEntity
            {
                Id = cartinha.Id,
                Nome = cartinha.Nome,
                Rua = cartinha.Endereco.Rua,
                Numero = cartinha.Endereco.Numero,
                Bairro = cartinha.Endereco.Bairro,
                Cidade = cartinha.Endereco.Cidade,
                Estado = cartinha.Endereco.Estado,
                Cep = cartinha.Endereco.Cep,
                Idade = cartinha.Idade,
                TextoCarta = cartinha.TextoCarta
            };

            _db.Cartinhas.Add(entity);
            await _db.SaveChangesAsync();

            var endereco = new Endereco(entity.Rua, entity.Numero, entity.Bairro, entity.Cidade, entity.Estado, entity.Cep);
            return new Cartinha(entity.Id, entity.Nome, endereco, entity.Idade, entity.TextoCarta);
        }

        public async Task<IEnumerable<Cartinha>> GetAllAsync()
        {
            var list = await _db.Cartinhas.AsNoTracking().ToListAsync();
            return list.Select(e =>
            {
                var endereco = new Endereco(e.Rua, e.Numero, e.Bairro, e.Cidade, e.Estado, e.Cep);
                return new Cartinha(e.Id, e.Nome, endereco, e.Idade, e.TextoCarta);
            }).ToList();
        }
    }
}
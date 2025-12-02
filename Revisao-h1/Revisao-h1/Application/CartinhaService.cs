using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PapaiNoel.Data;
using PapaiNoel.Domain;

namespace PapaiNoel.Application
{
    public class CartinhaService
    {
        private readonly ICartinhaRepository _repository;

        public CartinhaService(ICartinhaRepository repository)
        {
            _repository = repository;
        }

        public async Task<Cartinha> CreateCartinhaAsync(Cartinha cartinha)
        {
            if (cartinha == null) throw new ArgumentNullException(nameof(cartinha));


            return await _repository.CreateAsync(cartinha);
        }

        public async Task<IEnumerable<Cartinha>> GetAllCartinhasAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}

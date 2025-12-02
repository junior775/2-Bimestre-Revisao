using System.Collections.Generic;
using System.Threading.Tasks;
using PapaiNoel.Domain;

namespace PapaiNoel.Data
{
    public interface ICartinhaRepository
    {
        Task<Cartinha> CreateAsync(Cartinha cartinha);
        Task<IEnumerable<Cartinha>> GetAllAsync();
    }
}
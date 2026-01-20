using ConcertApiJwt.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConcertApiJwt.Services.Interfaces
{
    public interface IBandService
    {
        Task<IEnumerable<Band>> GetAllAsync();
        Task<Band> CreateAsync(Band band);
        Task<Band> UpdateAsync(int id, Band band);
        Task<bool> DeleteAsync(int id);
    }
}

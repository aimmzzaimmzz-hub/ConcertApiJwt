using ConcertApiJwt.Data;
using ConcertApiJwt.Models;
using ConcertApiJwt.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConcertApiJwt.Services
{
    public class BandService : IBandService
    {
        private readonly AppDbContext _context;

        public BandService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Band>> GetAllAsync()
        {
            return await _context.Bands.ToListAsync();
        }

        public async Task<Band> CreateAsync(Band band)
        {
            _context.Bands.Add(band);
            await _context.SaveChangesAsync();
            return band;
        }

        public async Task<Band> UpdateAsync(int id, Band band)
        {
            var existingBand = await _context.Bands.FindAsync(id);
            if (existingBand == null)
            {
                throw new KeyNotFoundException($"Band with id {id} not found.");
            }

            existingBand.Name = band.Name;
            existingBand.Genre = band.Genre;
            await _context.SaveChangesAsync();
            return existingBand;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var band = await _context.Bands.FindAsync(id);
            if (band == null)
            {
                return false;
            }

            _context.Bands.Remove(band);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

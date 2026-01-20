using ConcertApiJwt.Data;
using ConcertApiJwt.Models;
using ConcertApiJwt.Services.Interfaces;

namespace ConcertApiJwt.Services
{
    public class ConcertService : IConcertService
    {
        private readonly AppDbContext _context;

        public ConcertService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Concert> GetAll()
        {
            return _context.Concerts.ToList();
        }

        public bool Delete(int id)
        {
            var concert = _context.Concerts.Find(id);
            if (concert != null)
            {
                _context.Concerts.Remove(concert);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public Concert Update(int id, Concert concert)
        {
            var existingConcert = _context.Concerts.Find(id);
            if (existingConcert == null)
            {
                throw new KeyNotFoundException($"Concert with id {id} not found.");
            }
            _context.Entry(existingConcert).CurrentValues.SetValues(concert);
            _context.SaveChanges();
            return existingConcert;
        }

        public Concert Create(Concert concert)
        {
            _context.Concerts.Add(concert);
            _context.SaveChanges();
            return concert;
        }
    }
}

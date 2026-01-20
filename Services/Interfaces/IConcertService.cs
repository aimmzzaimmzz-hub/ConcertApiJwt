using ConcertApiJwt.Models;

namespace ConcertApiJwt.Services.Interfaces
{
    public interface IConcertService
    {
        // ----------------------
        // READ
        // ----------------------
        IEnumerable<Concert> GetAll();           // Get all concerts

        // ----------------------
        // CREATE
        // ----------------------
        Concert Create(Concert concert);         // Create a new concert

        // ----------------------
        // UPDATE
        // ----------------------
        Concert Update(int id, Concert concert); // Update concert by ID

        // ----------------------
        // DELETE
        // ----------------------
        bool Delete(int id);                     // Delete concert by ID, return true if success
    }
}

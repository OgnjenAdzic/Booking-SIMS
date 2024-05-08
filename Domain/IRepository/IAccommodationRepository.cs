using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.IRepository
{
    public interface IAccommodationRepository
    {
        List<Accommodation> GetAll();
        List<Accommodation> GetAllWithOwners();
        Accommodation Save(Accommodation accommodation);
        Accommodation GetById(int id);
        void AddAccommodation(Accommodation accommodation);
        List<Accommodation> SearchAccommodation(string name, string location, string type, int numGuests, int minDays);
        List<Accommodation> SearchAccommodationWithSuperUsers(string name, string location, string type, int numGuests, int minDays);
        void Delete(Accommodation accommodation);
        Accommodation Update(Accommodation accommodation);
        List<Accommodation> GetAllByOwnerId(int ownerId);
        
        
    }
}

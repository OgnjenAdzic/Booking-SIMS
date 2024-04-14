using BookingApp.Domain.Model;
using BookingApp.Serializer;
using BookingApp.Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BookingApp.Repository
{
    public class AccommodationRepository
    {

        private const string filePath = "../../../Resources/Data/accommodations.csv";
        private readonly Serializer<Accommodation> _serializer;
        private List<Accommodation> _accommodations;
        private AccommodationService _service;

        public AccommodationRepository()
        {
            _serializer = new Serializer<Accommodation>();
            _accommodations = _serializer.FromCSV(filePath);
        }

        public List<Accommodation> BindLocations()
        {
            LocationRepository locationRepository = new LocationRepository();
            _accommodations.ForEach(acc => { acc.location = locationRepository.GetById(acc.location.id); });
            return _accommodations;
        }

        public List<Accommodation> BindOwners()
        {
            UserRepository userRepository = new UserRepository();
            _accommodations.ForEach(acc => { acc.owner = userRepository.GetById(acc.owner.Id); });
            return _accommodations;
        }

        public List<Accommodation> GetAll()
        {
            _accommodations = _serializer.FromCSV(filePath);
            BindLocations();
            BindOwners();



            List<Accommodation> accommodations = _accommodations.OrderBy(acc => !acc.owner.IsSuperUser).ToList();

            return accommodations;
        }

        public List<Accommodation> GetAllWithOwners()
        {
            _accommodations = _serializer.FromCSV(filePath);
            BindLocations();
            BindOwners();
            return _accommodations;
        }


       
       

        public Accommodation Save(Accommodation accommodation)
        {
            accommodation.id = NextId();
            _accommodations = _serializer.FromCSV(filePath);
            _accommodations.Add(accommodation);
            _serializer.ToCSV(filePath, _accommodations);
            return accommodation;

            
        }

        public int NextId()
        {
            _accommodations = _serializer.FromCSV(filePath);
            if (_accommodations.Count < 1)
            {
                return 1;
            }
            return _accommodations.Max(c => c.id) + 1;
        }

        public Accommodation GetById(int id)
        {
            _accommodations = _serializer.FromCSV(filePath);
            BindLocations();
            return _accommodations.FirstOrDefault(a => a.id == id);
        }
       

        public void AddAccommodation(Accommodation accommodation)
        {
            accommodation.id = NextId();
            _accommodations.Add(accommodation);
            _serializer.ToCSV(filePath, _accommodations);
        }



        public List<Accommodation> SearchAccommodationWithSuperUsers(string name, string location, string type, int numGuests,
            int minDays)
        {
            List<Accommodation> accommodations = _service.SearchAccommodation(name, location, type, numGuests, minDays);
            accommodations = accommodations.OrderBy(acc => !acc.owner.IsSuperUser).ToList();

            return accommodations;
        }



        public void Delete(Accommodation accommodation)
        {
            _accommodations.Remove(accommodation);
            _serializer.ToCSV(filePath, _accommodations);
        }

        public Accommodation Update(Accommodation accommodation)
        {
            var existingAccommodation = _accommodations.FirstOrDefault(a => a.id == accommodation.id);
            if (existingAccommodation == null) return accommodation;
            int index = _accommodations.IndexOf(existingAccommodation);
            _accommodations[index] = accommodation;
            _serializer.ToCSV(filePath, _accommodations);

            return accommodation;
        }
        

    }
}

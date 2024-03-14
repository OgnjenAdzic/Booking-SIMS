using BookingApp.Model;
using BookingApp.Serializer;
using BookingApp.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository
{
    public class AccommodationRepository
    {
    
        private const string FilePath = "../../../Resources/Data/accommodations.csv";

        private readonly Serializer<Accommodation> _serializer;

        private List<Accommodation> _accommodations;

        public AccommodationRepository()
        {
            _serializer = new Serializer<Accommodation>();
            _accommodations = _serializer.FromCSV(FilePath);
        }

        public List<Accommodation> BindLocations()
        {
            LocationRepository locationRepository = new LocationRepository();
            _accommodations.ForEach(acc => { acc.Location = locationRepository.GetById(acc.Location.Id); });
            return _accommodations;
        }

        public List<Accommodation> BindOwners()
        {
            UserRepository userRepository = new UserRepository();
            _accommodations.ForEach(acc => { acc.Owner =userRepository.GetById(acc.Owner.Id); });
            return _accommodations;
        }

        public List<Accommodation> GetAll()
        {
            _accommodations = _serializer.FromCSV(FilePath);
            BindLocations();
            return _accommodations;
        }

        public List<Accommodation> GetAllWithOwners()
        {
            _accommodations = _serializer.FromCSV(FilePath);
            BindLocations();
            BindOwners();
            return _accommodations;
        }

        public Accommodation Save(Accommodation accommodation)
        {
            accommodation.Id = NextId();
            _accommodations = _serializer.FromCSV(FilePath);
            _accommodations.Add(accommodation);
            _serializer.ToCSV(FilePath, _accommodations);
            return accommodation;

            
        }

        public int NextId()
        {
            _accommodations = _serializer.FromCSV(FilePath);
            if (_accommodations.Count < 1)
            {
                return 1;
            }
            return _accommodations.Max(c => c.Id) + 1;
        }

        public Accommodation GetById(int id)
        {
            _accommodations = _serializer.FromCSV(FilePath);
            return _accommodations.FirstOrDefault(a => a.Id == id);
        }
    }
}

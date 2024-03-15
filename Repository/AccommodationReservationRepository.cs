using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BookingApp.Repository
{
    public class AccommodationReservationRepository
    {

        private const string FilePath = "../../../Resources/Data/reservations.csv";

        private readonly Serializer<AccommodationReservation> _serializer;

        private List<AccommodationReservation> _accommodationReservation;

        public AccommodationReservationRepository()
        {
            _serializer = new Serializer<AccommodationReservation>();
            _accommodationReservation = _serializer.FromCSV(FilePath);
        }
        public List<AccommodationReservation> BindUser()
        {
            UserRepository userRepository = new UserRepository();
            _accommodationReservation.ForEach(acc => { acc.User = userRepository.GetById(acc.User.Id); });
            return _accommodationReservation;
        }

        public List<AccommodationReservation> BindAccommodation()
        {
            AccommodationRepository accommodationRepository = new AccommodationRepository();
            _accommodationReservation.ForEach(acc => { acc.Accommodation = accommodationRepository.GetById(acc.Accommodation.Id); });
            return _accommodationReservation;
        }

        public List<AccommodationReservation> GetAll()
        {
            _accommodationReservation = _serializer.FromCSV(FilePath);
            BindUser();
            return _accommodationReservation;
        }

        public List<AccommodationReservation> GetAllWithAccommodations()
        {
            _accommodationReservation = _serializer.FromCSV(FilePath);
            BindUser();
            BindAccommodation();
            return _accommodationReservation;
        }

        public AccommodationReservation Save(AccommodationReservation accommodationReservation)
        {
            accommodationReservation.Id = NextId();
            _accommodationReservation = _serializer.FromCSV(FilePath);
            _accommodationReservation.Add(accommodationReservation);
            _serializer.ToCSV(FilePath, _accommodationReservation);
            return accommodationReservation;


        }

        public int NextId()
        {
            _accommodationReservation = _serializer.FromCSV(FilePath);
            if (_accommodationReservation.Count < 1)
            {
                return 1;
            }
            
            return _accommodationReservation.Max(c => c.Id) + 1;
        }

        public List<AccommodationReservation> GetByOwner(int ownerId)
        {
            _accommodationReservation = _serializer.FromCSV(FilePath);
            BindUser();
            BindAccommodation();
            return _accommodationReservation.FindAll(ar => ar.Accommodation.Owner.Id == ownerId);
        }
        public AccommodationReservation GetById(int id)
        {
            _accommodationReservation = _serializer.FromCSV(FilePath);
            
            return _accommodationReservation.FirstOrDefault(a => a.Id == id);
        }

    }
}


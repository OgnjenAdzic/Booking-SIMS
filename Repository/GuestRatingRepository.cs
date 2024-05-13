using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.IRepository;

namespace BookingApp.Doamin.Repository
{
    public class GuestRatingRepository : IGuestRatingRepository
    {

        private const string FilePath = "../../../Resources/Data/guestRatings.csv";

        private readonly Serializer<GuestRating> _serializer;

        private List<GuestRating> _guestRating;

        public GuestRatingRepository()
        {
            _serializer = new Serializer<GuestRating>();
            _guestRating = _serializer.FromCSV(FilePath);
        }
        
        public List<GuestRating> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }
        public List<GuestRating> BindReservation()
        {
            IAccommodationReservationRepository accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _guestRating.ForEach(guestRating => { guestRating.reservation = accommodationReservationRepository.GetById(guestRating.reservation.id); });
            return _guestRating;
        }

        public GuestRating Save(GuestRating location)
        {
            location.id = NextId();
            _guestRating = _serializer.FromCSV(FilePath);
            _guestRating.Add(location);
            _serializer.ToCSV(FilePath, _guestRating);
            return location;
        }

        public int NextId()
        {
            _guestRating = _serializer.FromCSV(FilePath);
            if (_guestRating.Count < 1)
            {
                return 1;
            }
            return _guestRating.Max(c => c.id) + 1;
        }

        public GuestRating GetById(int id)
        {
            _guestRating = _serializer.FromCSV(FilePath);
            return _guestRating.FirstOrDefault(g => g.id == id);
        }


        public GuestRating GetByReservationId(int reservationId)
        {
            _guestRating = _serializer.FromCSV(FilePath);
            return _guestRating.FirstOrDefault(gr => gr.reservation.id == reservationId);
        }

        public List<GuestRating> GetAllById(int guestId)
        {
            _guestRating = _serializer.FromCSV(FilePath);
            BindReservation();
            return _guestRating.FindAll(g => g.reservation.user.Id == guestId);

        }
    }
}

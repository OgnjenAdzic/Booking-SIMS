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
    public class OwnerAccommodationRatingRepositroy : IOwnerAccommodationRatingRepository
    {
        private const string FilePath = "../../../Resources/Data/ownerRatings.csv";

        private readonly Serializer<OwnerAccommodationRating> _serializer;

        private List<OwnerAccommodationRating> _ownerRating;
        private AccommodationReservationRepository _accommodationReservationRepository;
        private GuestRatingRepository _guestRatingRepository;

        public OwnerAccommodationRatingRepositroy()
        {
            _serializer = new Serializer<OwnerAccommodationRating>();
            _ownerRating = _serializer.FromCSV(FilePath);
            _accommodationReservationRepository = new AccommodationReservationRepository();
            _guestRatingRepository = new GuestRatingRepository();
        }
        public List<OwnerAccommodationRating> BindLocations()
        {
            ILocationRepository locationRepository = Injector.CreateInstance<ILocationRepository>();
            _ownerRating.ForEach(acc => { acc.accommodation.location = locationRepository.GetById(acc.accommodation.location.id); });
            return _ownerRating;
        }


        public List<OwnerAccommodationRating> BindOwners()
        {
            IUserRepository userRepository = Injector.CreateInstance<IUserRepository>();
            _ownerRating.ForEach(acc => { acc.owner = userRepository.GetById(acc.owner.Id); });
            return _ownerRating;
        }
        public List<OwnerAccommodationRating> BindReservation()
        {
            AccommodationReservationRepository accommodationReservationRepository = new AccommodationReservationRepository();
            _ownerRating.ForEach(acc => { acc.reservations = accommodationReservationRepository.GetById(acc.reservations.id); });
            return _ownerRating;
        }
        public List<OwnerAccommodationRating> BindOwner()
        {
            UserRepository userRepository = new UserRepository();
            _ownerRating.ForEach(acc => { acc.accommodation.owner = userRepository.GetById(acc.accommodation.owner.Id); });
            return _ownerRating;
        }
        public List<OwnerAccommodationRating> BindAccommodation()
        {
            IAccommodationRepository accommodationRepository = Injector.CreateInstance<IAccommodationRepository>();
            _ownerRating.ForEach(acc => { acc.accommodation = accommodationRepository.GetById(acc.accommodation.id); });
            return _ownerRating;
        }
        public OwnerAccommodationRating AddRating(OwnerAccommodationRating rating)
        {
            rating.id = NextId();
            _ownerRating = _serializer.FromCSV(FilePath);
            _ownerRating.Add(rating);
            _serializer.ToCSV(FilePath, _ownerRating);
            return rating;
        }

        public int NextId()
        {
            _ownerRating = _serializer.FromCSV(FilePath);
            if (_ownerRating.Count < 1)
            {
                return 1;
            }
            return _ownerRating.Max(c => c.id) + 1;
        }

        public OwnerAccommodationRating Create(OwnerAccommodationRating ownerRating)
        {
            DateTime checkOut = ownerRating.reservations.checkOut;
            if (DateTime.Now < checkOut)
            {
                return null;
            }
            if (DateTime.Now.AddDays(-5) > checkOut)
            {
                return null;
            }
            ownerRating = AddRating(ownerRating);
            return ownerRating;
        }




        public OwnerAccommodationRating GetByReservationId(int reservationId)
        {
            _ownerRating = _serializer.FromCSV(FilePath);
            return _ownerRating.FirstOrDefault(g => g.reservations.id == reservationId);
        }

        public List<OwnerAccommodationRating> GetAllByOwnerId(int ownerId)
        {
            _ownerRating = _serializer.FromCSV(FilePath);
            BindAccommodation();
            BindOwners();
            BindReservation();

            return _ownerRating.FindAll(g => g.owner.Id == ownerId);

        }

        public List<OwnerAccommodationRating> GetAllByAccommodationId(int accommodationId)
        {
            _ownerRating = _serializer.FromCSV(FilePath);
            BindAccommodation();
            BindOwners();
            BindReservation();

            return _ownerRating.FindAll(g => g.accommodation.id == accommodationId);

        }
        

        public List<OwnerAccommodationRating> GetAlMonthslByAccommodationId(int accommodationId, int year)
        {
            _ownerRating = _serializer.FromCSV(FilePath);
            BindAccommodation();
            BindOwners();
            BindReservation();

            return _ownerRating.FindAll(g => g.accommodation.id == accommodationId && g.reservations.checkIn.Year == year);

        }
        public List<OwnerAccommodationRating> GetAccommodationByOwnerId(int ownerId)
        {
            _ownerRating = _serializer.FromCSV(FilePath);
            BindAccommodation();
            BindOwners();
            BindReservation();

            return _ownerRating.FindAll(g => g.accommodation.owner.Id == ownerId);

        }


    }
}

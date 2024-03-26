using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository
{
    public class OwnerAccommodationRatingRepositroy
    {
        private const string FilePath = "../../../Resources/Data/ownerRatings.csv";

        private readonly Serializer<OwnerAccommodationRating> _serializer;

        private List<OwnerAccommodationRating> _ownerRating;
        private AccommodationReservationRepository _accommodationReservationRepository;

        public OwnerAccommodationRatingRepositroy()
        {
            _serializer = new Serializer<OwnerAccommodationRating>();
            _ownerRating = _serializer.FromCSV(FilePath);
            _accommodationReservationRepository = new AccommodationReservationRepository();
        }

        public OwnerAccommodationRating AddRating(OwnerAccommodationRating rating)
        {
            rating.id = NextId();
            _ownerRating = _serializer.FromCSV(FilePath);
            _ownerRating.Add(rating);
            _serializer.ToCSV( FilePath,_ownerRating);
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

        public List<AccommodationReservation> GetAllOwnerReservationsForRating(int ownerId)
        {
            List<AccommodationReservation> ownerReservations = _accommodationReservationRepository.GetByGuest(ownerId);
            List<AccommodationReservation> reservationsForRating = new List<AccommodationReservation>();

            foreach (AccommodationReservation accommodationReservation in ownerReservations)
            {
                if (GetByReservationId(accommodationReservation.id) != null)
                {
                    continue;
                }

                if (DateTime.Now.AddDays(-5) > accommodationReservation.checkOut) continue;
                if (DateTime.Now >= accommodationReservation.checkOut)
                {
                    reservationsForRating.Add(accommodationReservation);
                }
            }
            return reservationsForRating;

        }

        public OwnerAccommodationRating GetByReservationId(int reservationId)
        {
            _ownerRating = _serializer.FromCSV(FilePath);
            return _ownerRating.FirstOrDefault(g => g.reservations.id == reservationId);
        }

    }
}

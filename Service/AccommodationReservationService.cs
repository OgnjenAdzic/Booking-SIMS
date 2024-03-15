using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service
{
    public class AccommodationReservationService
    {
        private AccommodationReservationRepository _accommodationReservationRepository;
        private GuestRatingRepository _guestRatingRepository;
        public AccommodationReservationService()
        {
            _accommodationReservationRepository = new AccommodationReservationRepository();
            _guestRatingRepository = new GuestRatingRepository();
        }

        public List<AccommodationReservation> GetAllOwnerReservationsForRating(int ownerId)
        {
            List<AccommodationReservation> ownerReservations = _accommodationReservationRepository.GetByOwner(ownerId);
            List<AccommodationReservation> reservationsForRating = new List<AccommodationReservation>();

            foreach (AccommodationReservation accommodationReservation in ownerReservations)
            {
                if(_guestRatingRepository.GetByReservationId(accommodationReservation.Id) != null)
                {
                    continue;
                }
                if (DateTime.Now.AddDays(-5) <= accommodationReservation.CheckOut)
                {
                    if (DateTime.Now >= accommodationReservation.CheckOut)
                    {
                        reservationsForRating.Add(accommodationReservation);
                    }
                }
            }
            return reservationsForRating;

        }
    }

} 

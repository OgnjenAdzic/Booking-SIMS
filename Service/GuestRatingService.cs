using BookingApp.Doamin.Repository;
using BookingApp.IRepository;
using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service
{
    public class GuestRatingService
    {
        private IGuestRatingRepository _guestRatingRepository;
        private IOwnerAccommodationRatingRepository _ownerAccommodationRatingRepository;
        public GuestRatingService(IGuestRatingRepository guestRatingRepository, IOwnerAccommodationRatingRepository ownerAccommodationRatingRepository) { 
            _guestRatingRepository = guestRatingRepository;
            _ownerAccommodationRatingRepository = ownerAccommodationRatingRepository;
        }


        public GuestRating Create(GuestRating guestRating)
        {
            DateTime checkOut = guestRating.reservation.checkOut;
            if(DateTime.Now < checkOut)
            {
                return null;
            }
            if(DateTime.Now.AddDays(-5) > checkOut)
            {
                return null;
            }
            guestRating = _guestRatingRepository.Save(guestRating);
            return guestRating;
        }

        public List<GuestRating> GetGuestRatings(int guestId)
        {
            List<GuestRating> guestRatings = _guestRatingRepository.GetAllById(guestId);
            List<GuestRating> ownerGuestRated = new List<GuestRating>();

            foreach (GuestRating guestRating in guestRatings)
            {
                int reservationId = guestRating.reservation.id;
                if (_ownerAccommodationRatingRepository.GetByReservationId(reservationId) != null)
                {
                    ownerGuestRated.Add(guestRating);;
                }
            }

            return ownerGuestRated;
        }
    }
}

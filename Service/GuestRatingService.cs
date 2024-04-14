using BookingApp.Domain.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service
{
    public class GuestRatingService
    {
        private GuestRatingRepository _guestRatingRepository;
        public GuestRatingService() { 
            _guestRatingRepository = new GuestRatingRepository();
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
    }
}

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
        public GuestRatingService(IGuestRatingRepository guestRatingRepository) { 
            _guestRatingRepository = guestRatingRepository;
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

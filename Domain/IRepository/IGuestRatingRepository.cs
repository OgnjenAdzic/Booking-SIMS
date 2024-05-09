using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.IRepository
{
    public interface IGuestRatingRepository
    {
        List<GuestRating> GetAll();
        List<GuestRating> BindReservation();
        GuestRating Save(GuestRating location);
        int NextId();
        GuestRating GetById(int id);
        GuestRating GetByReservationId(int reservationId);
        List<GuestRating> GetAllById(int guestId);
    }
}

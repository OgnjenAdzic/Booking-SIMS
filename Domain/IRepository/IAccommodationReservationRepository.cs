using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.IRepository
{
    public interface IAccommodationReservationRepository
    {
        List<AccommodationReservation> GetAll();
        List<AccommodationReservation> GetAllWithAccommodations();
        AccommodationReservation Save(AccommodationReservation accommodationReservation);
        AccommodationReservation Update(AccommodationReservation accommodationReservation);
        int NextId();
        List<AccommodationReservation> GetByOwner(int ownerId);
        AccommodationReservation GetById(int id);
        List<AccommodationReservation> GetByGuest(int guestId);
        List<AccommodationReservation> GetReservationsForAccommodation(int accommodationId);
        void RemoveReservation(int reservationId);
        public List<AccommodationReservation> BindAccommodation() ;
        public List<AccommodationReservation> GetByAccommodation(int accId);

    }
}

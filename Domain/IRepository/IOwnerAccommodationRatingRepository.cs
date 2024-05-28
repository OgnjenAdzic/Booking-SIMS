using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.IRepository
{
    public interface IOwnerAccommodationRatingRepository
    {
        List<OwnerAccommodationRating> BindLocations();
        List<OwnerAccommodationRating> BindOwners();
        List<OwnerAccommodationRating> BindReservation();
        List<OwnerAccommodationRating> BindOwner();
        List<OwnerAccommodationRating> BindAccommodation();
        OwnerAccommodationRating AddRating(OwnerAccommodationRating rating);
        int NextId();
        OwnerAccommodationRating Create(OwnerAccommodationRating ownerRating);
        OwnerAccommodationRating GetByReservationId(int reservationId);
        List<OwnerAccommodationRating> GetAllByAccommodationId(int accommodationId);
        List<OwnerAccommodationRating> GetAlMonthslByAccommodationId(int accommodationId, int year);
        List<OwnerAccommodationRating> GetAllByOwnerId(int ownerId);
        public List<OwnerAccommodationRating> GetAccommodationByOwnerId(int ownerId);


    }
}

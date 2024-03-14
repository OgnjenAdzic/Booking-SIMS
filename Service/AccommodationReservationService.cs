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
        public AccommodationReservationService()
        {
        }

        public List<AccommodationReservation> GetAllOwnerReservationsForRating(int ownerId)
        {
            List<AccommodationReservation> ownerReservations = _accommodationReservationRepository.GetByOwner(ownerId);
            List<AccommodationReservation> reservationsForRating = new List<AccommodationReservation>();

            foreach (AccommodationReservation accommodationReservations in ownerReservations)
            {

                if (DateTime.Now.AddDays(-5) <= accommodationReservations.CheckOut)
                {
                    if (DateTime.Now >= accommodationReservations.CheckOut)
                    {
                        reservationsForRating.Add(accommodationReservations);
                    }
                }
            }
            return reservationsForRating;



        }
    }

} 

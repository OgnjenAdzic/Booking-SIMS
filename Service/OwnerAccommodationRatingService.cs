using BookingApp.Doamin.Repository;
using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service
{
    public class OwnerAccommodationRatingService
    {
        private OwnerAccommodationRatingRepositroy _ownerAccommodationRatingRepositroy;
        private AccommodationReservationRepository _accommodationReservationRepository;
        private GuestRatingRepository _guestRatingRepository;
        private UserRepository _userRepository;
        public OwnerAccommodationRatingService()
        {
            _ownerAccommodationRatingRepositroy = new OwnerAccommodationRatingRepositroy();
            _guestRatingRepository = new GuestRatingRepository();
            _userRepository = new UserRepository();
            _accommodationReservationRepository = new AccommodationReservationRepository();
        }


        public void UpdateUserSuperStar(int userId)
        {
            User user = _userRepository.GetById(userId);

            List<OwnerAccommodationRating> ownerRatings = _ownerAccommodationRatingRepositroy.GetAllByOwnerId(userId);

            double averageHospitality = ownerRatings.Average(r => r.hospitality);
            double averageCleanliness = ownerRatings.Average(r => r.cleanliness);

            double averageGrade = (averageCleanliness + averageHospitality) / 2;
            int numOfGrades = ownerRatings.Count();

            if (numOfGrades < 4 || averageGrade < 4.5) {
                user.IsSuperUser = false;
                _userRepository.Update(user);
                return; 
            }
            user.IsSuperUser = true;
            _userRepository.Update(user);
            
            
        }

        public List<OwnerAccommodationRating> GetAllByOwnerId(int ownerId)
        {
            List<OwnerAccommodationRating> ownerReservations = _ownerAccommodationRatingRepositroy.GetAllByOwnerId(ownerId);

            List<OwnerAccommodationRating> ownerRatingsRatedByBothSides = new List<OwnerAccommodationRating>();

            foreach(OwnerAccommodationRating rating in ownerReservations)
            {
                int reservationId = rating.reservations.id;
                if (_guestRatingRepository.GetByReservationId(reservationId) != null)
                {
                    ownerRatingsRatedByBothSides.Add(rating);
                }
            }

            return ownerRatingsRatedByBothSides;
        }

        public List<AccommodationReservation> GetAllReservationsForRating(int guestId)
        {
            List<AccommodationReservation> guestReservations = _accommodationReservationRepository.GetByGuest(guestId);
            List<AccommodationReservation> reservationsForRating = new List<AccommodationReservation>();

            foreach (AccommodationReservation accommodationReservation in guestReservations)
            {
                if (_ownerAccommodationRatingRepositroy.GetByReservationId(accommodationReservation.id) != null)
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
    }
}

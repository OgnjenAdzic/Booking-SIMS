using BookingApp.Domain.Model;
using BookingApp.Repository;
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
        private GuestRatingRepository _guestRatingRepository;
        private UserRepository _userRepository;
        public OwnerAccommodationRatingService()
        {
            _ownerAccommodationRatingRepositroy = new OwnerAccommodationRatingRepositroy();
            _guestRatingRepository = new GuestRatingRepository();
            _userRepository = new UserRepository();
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

    }
}

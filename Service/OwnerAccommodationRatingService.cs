using BookingApp.Doamin.Repository;
using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.IRepository;

namespace BookingApp.Service
{
    public class OwnerAccommodationRatingService
    {
        private IOwnerAccommodationRatingRepository _ownerAccommodationRatingRepositroy;
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository;
        public OwnerAccommodationRatingService(IOwnerAccommodationRatingRepository ownerAccommodationRatingRepositroy, IAccommodationReservationRepository accommodationReservationRepository, IGuestRatingRepository guestRatingRepository, IUserRepository userRepository)
        {
            _ownerAccommodationRatingRepositroy = ownerAccommodationRatingRepositroy;
            _guestRatingRepository = guestRatingRepository;
            _userRepository = userRepository;
            _accommodationReservationRepository = accommodationReservationRepository;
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
        public List<OwnerAccommodationRating> GetAccommodationByOwnerId(int ownerId) { 
        
            return _ownerAccommodationRatingRepositroy.GetAccommodationByOwnerId(ownerId);
        }
        public User GetById(int userId)
        {
            return _userRepository.GetById(userId);
        }
    }
}

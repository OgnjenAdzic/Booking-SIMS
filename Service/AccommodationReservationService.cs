using BookingApp.Doamin.Repository;
using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.WPF.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service
{
    public class AccommodationReservationService
    {
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository;
        public AccommodationReservationService(IAccommodationReservationRepository accommodationReservationRepository, IGuestRatingRepository guestRatingRepository, IUserRepository userRepository )
        {
            _accommodationReservationRepository = accommodationReservationRepository;
            _guestRatingRepository = guestRatingRepository;
            _userRepository = userRepository;
        }

        public List<AccommodationReservation> GetAllOwnerReservationsForRating(int ownerId)
        {
            List<AccommodationReservation> ownerReservations = _accommodationReservationRepository.GetByOwner(ownerId);
            List<AccommodationReservation> reservationsForRating = new List<AccommodationReservation>();

            foreach (AccommodationReservation accommodationReservation in ownerReservations)
            {
                if (_guestRatingRepository.GetByReservationId(accommodationReservation.id) != null)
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
        public List<AccommodationReservation> GetAllReservations()
        {
            List<AccommodationReservation> ownerReservations = _accommodationReservationRepository.GetAll();
            return ownerReservations;
        }
        public List<AccommodationReservation> GetAllReservationsByAccommodationId(Accommodation accommodation)
        {
            List<AccommodationReservation> ownerReservations = _accommodationReservationRepository.GetByAccommodation(accommodation.id);
            return ownerReservations;
        }


        public List<AccommodationReservation> GetAllReservationsForOwner(int ownerId)
        {
            List<AccommodationReservation> ownerReservations = _accommodationReservationRepository.GetByOwner(ownerId);
            return ownerReservations;
        }

        public List<AccommodationReservation> GetCancellationReservations(int guestId)
        {
            List<AccommodationReservation> allReservations = _accommodationReservationRepository.GetByGuest(guestId);
            List<AccommodationReservation> availableForCancelation = new List<AccommodationReservation>();

            foreach (var reservation in allReservations)
            {
                if (IsCancellationAllowed(reservation))
                {
                    availableForCancelation.Add(reservation);
                }
            }
            return availableForCancelation;
        }

        private bool IsCancellationAllowed(AccommodationReservation reservation)
        {
            return (reservation.checkIn - DateTime.Now).TotalHours >= 24 && (reservation.checkIn - DateTime.Now).TotalDays >= reservation.accommodation.cancelationDays;

        }


        public List<AccommodationReservation> GetReservations(int guestId)
        {
            List<AccommodationReservation> allReservations = _accommodationReservationRepository.GetByGuest(guestId);
            List<AccommodationReservation> availableForCancelation = new List<AccommodationReservation>();

            foreach (var reservation in allReservations)
            {
                if (reservation.checkIn > DateTime.Now)
                {
                    availableForCancelation.Add(reservation);
                }
            }
            return availableForCancelation;
        }

        public List<(DateTime, DateTime)> GetAvailablePeriods(DateTime startDate, DateTime endDate, int numGuests, int numDays, Accommodation selectedAccommodation, List<AccommodationReservation> reservations)
        {
            List<(DateTime, DateTime)> availablePeriods = new List<(DateTime, DateTime)>();

            DateTime today = DateTime.Today;
            if (today.Date > startDate.Date)
            {
                startDate = today;
            }

            FindAvailablePeriods(startDate, endDate, numDays, selectedAccommodation, reservations, availablePeriods);

            return availablePeriods;
        }

        private static void FindAvailablePeriods(DateTime startDate, DateTime endDate, int numDays,
            Accommodation selectedAccommodation, List<AccommodationReservation> reservations, List<(DateTime, DateTime)> availablePeriods)
        {
            for (DateTime start = startDate; start <= endDate.AddDays(-numDays + 1); start = start.AddDays(1))
            {
                DateTime end = start.AddDays(numDays);
                bool isAvailable = reservations.All(reservation => !IsAvailable(selectedAccommodation, reservation, start, end));

                if (isAvailable)
                {
                    availablePeriods.Add((start, end));
                }
            }
        }

        private static bool IsAvailable(Accommodation selectedAccommodation, AccommodationReservation reservation, DateTime start, DateTime end)
        {
            return reservation.accommodation.id == selectedAccommodation.id &&
                   ((start >= reservation.checkIn && start < reservation.checkOut) ||
                    (end > reservation.checkIn && end <= reservation.checkOut) ||
                    (start <= reservation.checkIn && end >= reservation.checkOut));
        }
        public bool DatesIntertwin(DateTime firstStart, DateTime firstEnd, DateTime secondStart, DateTime secondEnd)
        {
            if (secondStart > firstEnd || secondEnd < firstStart)
            {
                return false;
            }
            return true;
        }

        public List<DateRange> GetFreeDateRanges(DateTime startDate, DateTime endDate, int accommodationId, int duartionInDays)
        {
            List<AccommodationReservation> reservations = _accommodationReservationRepository.GetByAccommodation(accommodationId);
            List<DateRange> dateRanges = new List<DateRange>();

            DateTime iter = startDate;
            if (iter < DateTime.Now) {
                iter = DateTime.Now;
            }
            while (iter.AddDays(duartionInDays) < endDate)
            {
                
                DateTime endDateIter = iter.AddDays(duartionInDays);
                if(!reservations.Any(r => DatesIntertwin(r.checkIn, r.checkOut, iter, endDateIter)))
                {
                    dateRanges.Add(new DateRange() { Start = iter, End = endDateIter});
                }

                iter = iter.AddDays(1);
            }

            
            return dateRanges;
        }

        public void SuperGuest(int guestId)
        {
            User guest = _userRepository.GetById(guestId);

            List<AccommodationReservation> reservations = _accommodationReservationRepository.GetByGuest(guestId);
            List<AccommodationReservation> lastYearReservations = new List<AccommodationReservation>();

            DateTime currentDate = DateTime.Now;
            DateTime lastYeareDate = currentDate.AddYears(-1);
            DateTime endOfSuperGuestTitle = guest.startOfSuperGuestTitle.AddYears(1);

            if (!guest.superGuest)
            {
                lastYearReservations = reservations.Where(r => r.checkIn >= lastYeareDate).ToList();

                guest.UpdateGuestSuperStatus(lastYearReservations, guest);
                _userRepository.Update(guest);
            }
            else
            {
                if (endOfSuperGuestTitle <= DateTime.Now)
                {
                    lastYearReservations = reservations.Where(r => r.checkIn <= endOfSuperGuestTitle).ToList();

                    guest.UpdateGuestSuperStatus(lastYearReservations, guest);
                    _userRepository.Update(guest);
                }
            }

        }


        public User GetById(int userId)
        {
            return _userRepository.GetById(userId);
        }

        public List<AccommodationReservation> GetReservationsForAccommodation(int id)
        {
           return _accommodationReservationRepository.GetReservationsForAccommodation(id);
        }

        public void Save(AccommodationReservation newReservation)
        {
           _accommodationReservationRepository.Save(newReservation);
        }
        public List<AccommodationReservation> GetCanceledByAccommodation(int accId)
        {
            return _accommodationReservationRepository.GetCanceledByAccommodation(accId);
        }

        public void Update(User guest)
        {
            _userRepository.Update(guest);
        }
    }

}

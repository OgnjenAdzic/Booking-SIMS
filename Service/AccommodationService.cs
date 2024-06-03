using BookingApp.Doamin.Repository;
using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Serializer;
using BookingApp.WPF.DTO;
using BookingApp.WPF.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace BookingApp.Service
{
    public class AccommodationService
    {

        private IAccommodationRepository _accommodationRepository;

        private ILocationRepository _locationRepository;
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IRescheduleReservationsRepository _rescheduleReservationsRepository;
        private IOwnerAccommodationRatingRepository _ownerAccommodationRatingRepository;
        public AccommodationService(IAccommodationRepository accommodationRepository, ILocationRepository locationRepository)
        {
            _accommodationRepository = accommodationRepository;
            _locationRepository = locationRepository;
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _rescheduleReservationsRepository = Injector.CreateInstance<IRescheduleReservationsRepository>();
            _ownerAccommodationRatingRepository = Injector.CreateInstance<IOwnerAccommodationRatingRepository>();
        }

        public List<Accommodation> GetAllByOwnerId(int ownerId)
        {
            return _accommodationRepository.GetAllByOwnerId(ownerId);
        }

        public Accommodation Create(Accommodation accommodation)
        {
            Location location = accommodation.location;
            location = _locationRepository.Save(location);

            if (accommodation.cancelationDays < 0)
            {
                accommodation.cancelationDays = 1;
            }

            accommodation.location = location;
            accommodation = _accommodationRepository.Save(accommodation);

            return accommodation;

        }

        public List<Accommodation> GetAll()
        {
            return _accommodationRepository.GetAll();
        }

        public List<Accommodation> SearchAccommodation(string name, string location, string type, int numGuests,
            int minDays)
        {
            return _accommodationRepository.SearchAccommodation(name, location, type, numGuests, minDays);
        }

        public List<AccommodationStatistic> GetStatisticsByAccommodation(int accommodationId)
        {
            List<AccommodationStatistic> statistics = new List<AccommodationStatistic>();

            AddReservationStatistics(accommodationId, statistics);
            AddRescheduleStatistics(accommodationId, statistics);
            AddRecommendationStatistics(accommodationId, statistics);
            AddCanceledReservationStatistics(accommodationId, statistics);

            return statistics;
        }

        private void AddReservationStatistics(int accommodationId, List<AccommodationStatistic> statistics)
        {
            List<AccommodationReservation> reservations = _accommodationReservationRepository.GetByAccommodation(accommodationId);
            foreach (var reservation in reservations)
            {
                AccommodationStatistic stat = statistics.FirstOrDefault(s => s.Year == reservation.checkIn.Year);
                if (stat == null)
                {
                    stat = new AccommodationStatistic() { Year = reservation.checkIn.Year, NumberOfReservations = 1, NumberOfCanceledReservations = 0, NumberOfRecomendationsOfRenovations = 0, NumberOfRescheduledReservations = 0 };
                    statistics.Add(stat);
                }
                else
                {
                    stat.NumberOfReservations += 1;
                }
            }
        }

        private void AddRescheduleStatistics(int accommodationId, List<AccommodationStatistic> statistics)
        {
            List<RescheduleReservations> reschedules = _rescheduleReservationsRepository.GetByAccommodationId(accommodationId);
            foreach (var reschedule in reschedules)
            {
                AccommodationStatistic stat = statistics.FirstOrDefault(s => s.Year == reschedule.Reservation.checkIn.Year);
                if (stat == null)
                {
                    stat = new AccommodationStatistic() { Year = reschedule.Reservation.checkIn.Year, NumberOfReservations = 0, NumberOfCanceledReservations = 0, NumberOfRecomendationsOfRenovations = 0, NumberOfRescheduledReservations = 1 };
                    statistics.Add(stat);
                }
                else
                {
                    stat.NumberOfRescheduledReservations += 1;
                }
            }
        }

        private void AddRecommendationStatistics(int accommodationId, List<AccommodationStatistic> statistics)
        {
            List<OwnerAccommodationRating> ratings = _ownerAccommodationRatingRepository.GetAllByAccommodationId(accommodationId);
            foreach (var rating in ratings)
            {
                AccommodationStatistic stat = statistics.FirstOrDefault(s => s.Year == rating.reservations.checkIn.Year);
                if (stat == null)
                {
                    stat = new AccommodationStatistic() { Year = rating.reservations.checkIn.Year, NumberOfReservations = 0, NumberOfCanceledReservations = 0, NumberOfRecomendationsOfRenovations = 1, NumberOfRescheduledReservations = 0 };
                    statistics.Add(stat);
                }
                else
                {
                    stat.NumberOfRecomendationsOfRenovations += 1;
                }
            }
        }

        private void AddCanceledReservationStatistics(int accommodationId, List<AccommodationStatistic> statistics)
        {
            List<AccommodationReservation> canceledReservations = _accommodationReservationRepository.GetCanceledByAccommodation(accommodationId);
            foreach (var canceledReservation in canceledReservations)
            {
                AccommodationStatistic stat = statistics.FirstOrDefault(s => s.Year == canceledReservation.checkIn.Year);
                if (stat == null)
                {
                    stat = new AccommodationStatistic() { Year = canceledReservation.checkIn.Year, NumberOfReservations = 0, NumberOfCanceledReservations = 1, NumberOfRecomendationsOfRenovations = 0, NumberOfRescheduledReservations = 0 };
                    statistics.Add(stat);
                }
                else
                {
                    stat.NumberOfCanceledReservations += 1;
                }
            }
        }


        public List<AccommodationMonthStatistics> GetMonthStatisticsByAccommodation(int accommodationId, int year)
        {
            List<AccommodationMonthStatistics> statistics = InitializeMonthStatistics();

            AddReservationMonthStatistics(accommodationId, year, statistics);
            AddRescheduleMonthStatistics(accommodationId, year, statistics);
            AddRecommendationMonthStatistics(accommodationId, year, statistics);
            AddCanceledReservationMonthStatistics(accommodationId, year, statistics);

            return statistics;
        }

        private List<AccommodationMonthStatistics> InitializeMonthStatistics()
        {
            List<AccommodationMonthStatistics> statistics = new List<AccommodationMonthStatistics>();
            for (int i = 1; i <= 12; i++)
            {
                AccommodationMonthStatistics accommodationStatistic = new AccommodationMonthStatistics(i);
                statistics.Add(accommodationStatistic);
            }
            return statistics;
        }

        private void AddReservationMonthStatistics(int accommodationId, int year, List<AccommodationMonthStatistics> statistics)
        {
            List<AccommodationReservation> reservations = _accommodationReservationRepository.GetByAccommodationAndYear(accommodationId, year);
            foreach (var reservation in reservations)
            {
                AccommodationMonthStatistics stat = GetMonthStatistic(statistics, reservation.checkIn.Month);
                stat.NumberOfReservations++;
            }
        }

        private void AddRescheduleMonthStatistics(int accommodationId, int year, List<AccommodationMonthStatistics> statistics)
        {
            List<RescheduleReservations> reschedules = _rescheduleReservationsRepository.GetMonthByAccommodationId(accommodationId, year);
            foreach (var reschedule in reschedules)
            {
                AccommodationMonthStatistics stat = GetMonthStatistic(statistics, reschedule.Reservation.checkIn.Month);
                stat.NumberOfRescheduledReservations++;
            }
        }

        private void AddRecommendationMonthStatistics(int accommodationId, int year, List<AccommodationMonthStatistics> statistics)
        {
            List<OwnerAccommodationRating> ratings = _ownerAccommodationRatingRepository.GetAlMonthslByAccommodationId(accommodationId, year);
            foreach (var rating in ratings)
            {
                AccommodationMonthStatistics stat = GetMonthStatistic(statistics, rating.reservations.checkIn.Month);
                stat.NumberOfRecomendationsOfRenovations++;
            }
        }

        private void AddCanceledReservationMonthStatistics(int accommodationId, int year, List<AccommodationMonthStatistics> statistics)
        {
            List<AccommodationReservation> canceledReservations = _accommodationReservationRepository.GetCanceledByAccommodationMonths(accommodationId, year);
            foreach (var canceledReservation in canceledReservations)
            {
                AccommodationMonthStatistics stat = GetMonthStatistic(statistics, canceledReservation.checkIn.Month);
                stat.NumberOfCanceledReservations++;
            }
        }

        private AccommodationMonthStatistics GetMonthStatistic(List<AccommodationMonthStatistics> statistics, int month)
        {
            return statistics.FirstOrDefault(s => s.Month == month);
        }


        public AccommodationBussynessStatistic GetBestYear(int accommodationId)
        {
            List<AccommodationBussynessStatistic> statistics = new List<AccommodationBussynessStatistic>();


            List<AccommodationReservation> reservations = _accommodationReservationRepository.GetByAccommodation(accommodationId);
            foreach (var reservation in reservations)
            {
                AccommodationBussynessStatistic stat = statistics.FirstOrDefault(s => s.Year == reservation.checkIn.Year);
                if (stat == null)
                {
                    stat = new AccommodationBussynessStatistic() { Year = reservation.checkIn.Year, ReservedDaysNum = reservation.reservationDays };
                    statistics.Add(stat);
                }
                else
                {
                    stat.ReservedDaysNum += reservation.reservationDays;
                }
            }
            if(statistics.Count == 0)
            {
                return null;
            }
            int bestYear = statistics.Max(stat => stat.ReservedDaysNum);
            AccommodationBussynessStatistic bestStatistic = statistics.FirstOrDefault(st => st.ReservedDaysNum == bestYear);

            return bestStatistic;
        }

        public List<Accommodation> SearchAvailableAccommodations(int numGuests, DateTime? startDate, DateTime? endDate, int numDays)
        {
            List<Accommodation> allAccommodations = GetAll();
            List<Accommodation> availableAccommodations = new List<Accommodation>();

            foreach (var accommodation in allAccommodations)
            {
                if (accommodation.maxGuests < numGuests || accommodation.minReservationDays > numDays)
                {
                    continue;
                }
                List<AccommodationReservation> reservations = _accommodationReservationRepository.GetByAccommodation(accommodation.id);
                if (startDate.HasValue && endDate.HasValue)
                {
                    DateTime start = startDate.Value;
                    DateTime end = endDate.Value;

                    List<(DateTime, DateTime)> availablePeriods = GetAvailablePeriods(start, end, numGuests, numDays, accommodation, reservations);

                    if (availablePeriods.Count > 0)
                    {
                        availableAccommodations.Add(accommodation);
                    }
                }
                else
                {
                    DateTime start = DateTime.Today;
                    DateTime end = DateTime.Today.AddDays(30);

                    List<(DateTime, DateTime)> availablePeriods = GetAvailablePeriods(start, end, numGuests, numDays, accommodation, reservations);

                    if (availablePeriods.Count > 0)
                    {
                        availableAccommodations.Add(accommodation);
                    }

                }
                
            }
            return availableAccommodations;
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
    }
}

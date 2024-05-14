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

            return statistics;
        }

        public List<AccommodationMonthStatistics> GetMonthStatisticsByAccommodation(int accommodationId, int year)
        {
            List<AccommodationMonthStatistics> statistics = new List<AccommodationMonthStatistics>();
            //..izmeniti kada bude enum
            for (int i = 1; i <= 12; i++)
            {
                AccommodationMonthStatistics accommodationStatistic = new AccommodationMonthStatistics(i);
                statistics.Add(accommodationStatistic);
            }


            List<AccommodationReservation> reservations = _accommodationReservationRepository.GetByAccommodationAndYear(accommodationId, year);
            foreach (var reservation in reservations)
            {
                AccommodationMonthStatistics stat = statistics.FirstOrDefault(s => s.Month == reservation.checkIn.Month);
                stat.NumberOfReservations += 1;



            }
            List<RescheduleReservations> reschedules = _rescheduleReservationsRepository.GetMonthByAccommodationId(accommodationId,year);
            foreach (var reschedule in reschedules)
            {
                AccommodationMonthStatistics stat = statistics.FirstOrDefault(s => s.Month == reschedule.Reservation.checkIn.Month);


                stat.NumberOfRescheduledReservations += 1;

            }
            List<OwnerAccommodationRating> ratings = _ownerAccommodationRatingRepository.GetAlMonthslByAccommodationId(accommodationId,year);
            foreach (var rating in ratings)
            {
                AccommodationMonthStatistics stat = statistics.FirstOrDefault(s => s.Month == rating.reservations.checkIn.Month);

                stat.NumberOfRecomendationsOfRenovations += 1;

            }


            List<AccommodationReservation> canceledReservations = _accommodationReservationRepository.GetCanceledByAccommodationMonths(accommodationId, year);
            foreach (var canceledReservation in canceledReservations)
            {
                AccommodationMonthStatistics stat = statistics.FirstOrDefault(s => s.Month == canceledReservation.checkIn.Month);

                stat.NumberOfCanceledReservations += 1;

            }
            return statistics;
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
    }
}

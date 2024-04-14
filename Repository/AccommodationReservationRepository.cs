using BookingApp.Domain.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.IO;


namespace BookingApp.Repository
{
    public class AccommodationReservationRepository
    {

        private const string reservationFilePath = "../../../Resources/Data/accommodationReservation.csv";
        private const string canceldReservationFilePath = "../../../Resources/Data/canceledAccommodationReservation.csv";
        private readonly Serializer<AccommodationReservation> _serializer;
        private List<AccommodationReservation> _accommodationReservations;
        private List<AccommodationReservation> _canceledAccommodationReservations;

        public AccommodationReservationRepository()
        {
            _serializer = new Serializer<AccommodationReservation>();

            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            _canceledAccommodationReservations = new List<AccommodationReservation>();
        }
        public List<AccommodationReservation> BindUser()
        {
            UserRepository userRepository = new UserRepository();
            _accommodationReservations.ForEach(acc => { acc.user = userRepository.GetById(acc.user.Id); });
            return _accommodationReservations;
        }

        public List<AccommodationReservation> BindOwner()
        {
            UserRepository userRepository = new UserRepository();
            _accommodationReservations.ForEach(acc => { acc.accommodation.owner = userRepository.GetById(acc.accommodation.owner.Id); });
            return _accommodationReservations;
        }
        public List<AccommodationReservation> BindAccommodation()
        {
            AccommodationRepository accommodationRepository = new AccommodationRepository();
            _accommodationReservations.ForEach(acc => { acc.accommodation = accommodationRepository.GetById(acc.accommodation.id); });
            return _accommodationReservations;
        }

        public List<AccommodationReservation> BindLocation()
        {
            LocationRepository locationRepository = new LocationRepository();
            _accommodationReservations.ForEach(acc =>
            {
                acc.accommodation.location = locationRepository.GetById(acc.accommodation.location.id);});
            return _accommodationReservations;
        }

        public List<AccommodationReservation> GetAll()
        {
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            BindUser();
            return _accommodationReservations;
        }

        public List<AccommodationReservation> GetAllWithAccommodations()
        {
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            BindUser();
            BindAccommodation();
            return _accommodationReservations;
        }

        public AccommodationReservation Save(AccommodationReservation accommodationReservation)
        {
            accommodationReservation.id = NextId();
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            _accommodationReservations.Add(accommodationReservation);
            _serializer.ToCSV(reservationFilePath, _accommodationReservations);
            return accommodationReservation;
        }

        public AccommodationReservation Update(AccommodationReservation accommodationReservation)
        {
            var existingAccommodationReservation = _accommodationReservations.FirstOrDefault(a => a.id == accommodationReservation.id);
            if (existingAccommodationReservation == null) return accommodationReservation;
            int index = _accommodationReservations.IndexOf(existingAccommodationReservation);
            _accommodationReservations[index] = accommodationReservation;
            _serializer.ToCSV(reservationFilePath, _accommodationReservations);

            return accommodationReservation;
        }

        public int NextId()
        {
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            if (_accommodationReservations.Count < 1)
            {
                return 1;
            }
            
            return _accommodationReservations.Max(c => c.id) + 1;
        }

        public List<AccommodationReservation> GetByOwner(int ownerId)
        {
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            BindUser();
            BindAccommodation();
            return _accommodationReservations.FindAll(ar => ar.accommodation.owner.Id == ownerId);
        }
        public AccommodationReservation GetById(int id)
        {
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            BindAccommodation();
            BindUser(); 
            return _accommodationReservations.FirstOrDefault(a => a.id == id);
        }

        public List<AccommodationReservation> GetByGuest(int guestId)
        {
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            BindUser();
            BindAccommodation();
            BindLocation();
            BindOwner();
            return _accommodationReservations.FindAll(ar => ar.user.Id == guestId);
        }

        

        public List<AccommodationReservation> GetReservationsForAccommodation(int accommodationId)
        {
            List<AccommodationReservation> reservations = new List<AccommodationReservation>();

            try
            {
                using StreamReader sr = new StreamReader(reservationFilePath);
                while (sr.ReadLine() is { } line)
                {
                    string[] parts = line.Split('|');

                    if (parts.Length < 7) continue;
                    AccommodationReservation reservation = new AccommodationReservation();
                    CheckingAgruments(reservation, parts);

                    if (reservation.accommodation.id == accommodationId)
                    {
                        reservations.Add(reservation);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return reservations;
        }

        private static void CheckingAgruments(AccommodationReservation reservation, string[] parts)
        {
            reservation.id = int.Parse(parts[1]);
            reservation.accommodation.id = int.Parse(parts[2]);
            reservation.user.Id = int.Parse(parts[0]);
            reservation.checkIn = DateTime.Parse(parts[3]);
            reservation.checkOut = DateTime.Parse(parts[4]);
            reservation.numGuests = int.Parse(parts[5]);
            reservation.reservationDays = int.Parse(parts[6]);
        }

        public List<AccommodationReservation> GetCancellationReservations(int guestId)
        {
            List<AccommodationReservation> allReservations = GetByGuest(guestId);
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
        public void RemoveReservation(int reservationId)
        {
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            _canceledAccommodationReservations = _serializer.FromCSV(canceldReservationFilePath);
            AccommodationReservation founded = _accommodationReservations.Find(r => r.id == reservationId);
            _accommodationReservations.Remove(founded);
            _canceledAccommodationReservations.Add(founded);
            _serializer.ToCSV(canceldReservationFilePath, _canceledAccommodationReservations);
            _serializer.ToCSV(reservationFilePath, _accommodationReservations);
        }

        public List<AccommodationReservation> GetReservations(int guestId)
        {
            List<AccommodationReservation> allReservations = GetByGuest(guestId);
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



    }
}


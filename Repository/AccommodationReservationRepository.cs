using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.IO;
using BookingApp.IRepository;


namespace BookingApp.Doamin.Repository
{
    public class AccommodationReservationRepository : IAccommodationReservationRepository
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
            _canceledAccommodationReservations = _serializer.FromCSV(canceldReservationFilePath);

        }
        public List<AccommodationReservation> BindUser()
        {
            IUserRepository userRepository = Injector.CreateInstance<IUserRepository>();
            _accommodationReservations.ForEach(acc => { acc.user = userRepository.GetById(acc.user.Id); });
            return _accommodationReservations;
        }

        public List<AccommodationReservation> BindOwner()
        {
            IUserRepository userRepository = Injector.CreateInstance<IUserRepository>();
            _accommodationReservations.ForEach(acc => { acc.accommodation.owner = userRepository.GetById(acc.accommodation.owner.Id); });
            return _accommodationReservations;
        }
        public List<AccommodationReservation> BindAccommodation()
        {
            IAccommodationRepository accommodationRepository = Injector.CreateInstance<IAccommodationRepository>();
            _accommodationReservations.ForEach(acc => { acc.accommodation = accommodationRepository.GetById(acc.accommodation.id); });
            return _accommodationReservations;
        }

        public List<AccommodationReservation> BindLocation()
        {
            ILocationRepository locationRepository = Injector.CreateInstance<ILocationRepository>();
            _accommodationReservations.ForEach(acc =>
            {
                acc.accommodation.location = locationRepository.GetById(acc.accommodation.location.id);
            });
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
        public List<AccommodationReservation> GetByAccommodation(int accId)
        {
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            BindUser();
            BindAccommodation();
            BindLocation();
            BindOwner();
            return _accommodationReservations.FindAll(ar => ar.accommodation.id == accId);
        }

        public List<AccommodationReservation> GetByAccommodationAndYear(int accId, int year)
        {
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            BindUser();
            BindAccommodation();
            BindLocation();
            BindOwner();
            return _accommodationReservations.FindAll(ar => ar.accommodation.id == accId  && ar.checkIn.Year == year);
        }
        public List<AccommodationReservation> GetCanceledByAccommodation(int accId)
        {
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            BindUser();
            BindAccommodation();
            BindLocation();
            BindOwner();
            return _canceledAccommodationReservations.FindAll(ar => ar.accommodation.id == accId);
        }
        

        public List<AccommodationReservation> GetCanceledByAccommodationMonths(int accId, int year)
        {
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
            BindUser();
            BindAccommodation();
            BindLocation();
            BindOwner();
            return _canceledAccommodationReservations.FindAll(ar => ar.accommodation.id == accId && ar.checkIn.Year == year);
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

        
    }
}


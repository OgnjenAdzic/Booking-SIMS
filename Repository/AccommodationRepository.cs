using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository
{
    public class AccommodationRepository
    {
        private const string filePath = "../../../Resources/Data/accommodation.csv";
        private readonly Serializer<Accommodation> _serializer;
        private List<Accommodation> _accommodations;

        public AccommodationRepository()
        {
            _serializer = new Serializer<Accommodation>();
            _accommodations = _serializer.FromCSV(filePath);
        }

        public void AddAccommodation(Accommodation accommodation)
        {
            accommodation.id = NextId();
            _accommodations.Add(accommodation);
            _serializer.ToCSV(filePath, _accommodations);
        }

        public List<Accommodation> SearchAccommodation(string name, string location, string type, int numGuests,
            int minDays)
        {
            return _accommodations.Where(a =>
                (string.IsNullOrEmpty(name) || a.name.ToLower().Contains(name.ToLower())) &&
                (string.IsNullOrEmpty(location) || a.location.ToString().ToLower().Contains(location.ToLower())) &&
                (string.IsNullOrEmpty(type) || a.type.ToString().ToLower() == type.ToLower()) &&
                (numGuests == 0 || a.maxGuests >= numGuests) &&
                (minDays == 0 || a.minReservationDays <= minDays)
            ).ToList();
        }


        public List<Accommodation> GetAll()
        {
            return _accommodations;
        }

        public void Delete(Accommodation accommodation)
        {
            _accommodations.Remove(accommodation);
            _serializer.ToCSV(filePath, _accommodations);
        }

        public Accommodation Update(Accommodation accommodation)
        {
            var existingAccommodation = _accommodations.FirstOrDefault(a => a.id == accommodation.id);
            if (existingAccommodation != null)
            {
                int index = _accommodations.IndexOf(existingAccommodation);
                _accommodations[index] = accommodation;
                _serializer.ToCSV(filePath, _accommodations);
            }

            return accommodation;
        }
        private int NextId()
        {
            if (_accommodations.Count == 0)
                return 1;
            return _accommodations.Max(a => a.id) + 1;
        }

        /* public List<DateTime> SearchAvailableAccommodations(DateTime startDate, DateTime endDate, int numGuests, int numDays, Accommodation selectedAccommodation)
         {
             List<Accommodation> availableAccommodations = new List<Accommodation>();

             try
             {
                 foreach (Accommodation accommodation in _accommodations)
                 {
                     // Proveri da li smeštaj odgovara tipu smeštaja
                     if (accommodation.type == selectedAccommodation.type && accommodation.maxGuests >= numGuests && accommodation.minReservationDays <= numDays && accommodation.name == selectedAccommodation.name)
                     {
                         // Učitaj rezervacije za smeštaj
                         List<AccommodationReservation> reservations = GetReservationsForAccommodation(accommodation.id);

                         // Proveri da li smeštaj nije rezervisan za navedeni vremenski period
                         bool isAvailable = true;
                         foreach (AccommodationReservation reservation in reservations)
                         {
                             // Proveri da li postoji preklapanje sa postojećim rezervacijama
                             if (((startDate >= reservation.checkIn && startDate < reservation.checkOut) ||
                                   (endDate > reservation.checkIn && endDate <= reservation.checkOut) ||
                                   (startDate <= reservation.checkIn && endDate >= reservation.checkOut)))
                             {
                                 isAvailable = false;
                                 break;
                             }
                         }

                         if (isAvailable)
                         {
                             availableAccommodations.Add(accommodation);
                         }
                     }
                 }
             }
             catch (Exception ex)
             {
                 Console.WriteLine(ex.Message);
             }


             return availableAccommodations;
         }*/

       



    }
}

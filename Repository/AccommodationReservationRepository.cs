using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;

namespace BookingApp.Repository
{
    public class AccommodationReservationRepository
    {
        private const string reservationFilePath = "../../../Resources/Data/accommodationReservation.csv";
        private readonly Serializer<AccommodationReservation> _serializer;
        private List<AccommodationReservation> _accommodationReservations;

        public AccommodationReservationRepository()
        {
            _serializer = new Serializer<AccommodationReservation>();
            _accommodationReservations = _serializer.FromCSV(reservationFilePath);
        }

        // Metoda za dohvaćanje rezervacija za određeni smještaj
        public List<AccommodationReservation> GetReservationsForAccommodation(int accommodationId)
        {
            List<AccommodationReservation> reservations = new List<AccommodationReservation>();

            try
            {
                using (StreamReader sr = new StreamReader(reservationFilePath))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');

                        if (parts.Length >= 7)
                        {
                            AccommodationReservation reservation = new AccommodationReservation();
                            reservation.Id = int.Parse(parts[1]);
                            reservation.accommodationId = int.Parse(parts[2]);
                            reservation.userId = int.Parse(parts[0]);
                            reservation.checkIn = DateTime.Parse(parts[3]);
                            reservation.checkOut = DateTime.Parse(parts[4]);
                            reservation.NumGuests = int.Parse(parts[5]);
                            reservation.reservationDays = int.Parse(parts[6]);
                            // Učitaj ostale podatke o rezervaciji...

                            if (reservation.accommodationId == accommodationId)
                            {
                                reservations.Add(reservation);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return reservations;
        }
    }
}

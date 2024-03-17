using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Model
{
    public class AccommodationReservation : ISerializable
    {
        public int userId { get; set; }
        public int id { get; set; }
        public int accommodationId { get; set; }
        public DateTime checkIn { get; set; }
        public DateTime checkOut { get; set; }
        public int numGuests { get; set; }
        public int reservationDays { get; set; }

        // Default constructor
        public AccommodationReservation() { }

        // Constructor with parameters
        public AccommodationReservation(int userId, int id, int accommodationId, DateTime checkIn, DateTime checkOut, int numGuests, int reservationDays)
        {
            this.userId = userId;
            this.id = id;
            this.accommodationId = accommodationId;
            this.checkIn = checkIn;
            this.checkOut = checkOut;
            this.numGuests = numGuests;
            this.reservationDays = reservationDays;
        }

        // Getters and setters
        public int UserId
        {
            get { return userId; }
            set { userId = value; }
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public int AccommodationId
        {
            get { return accommodationId; }
            set { accommodationId = value; }
        }

        public DateTime CheckIn
        {
            get { return checkIn; }
            set { checkIn = value; }
        }

        public DateTime CheckOut
        {
            get { return checkOut; }
            set { checkOut = value; }
        }

        public int NumGuests
        {
            get { return numGuests; }
            set { numGuests = value; }
        }

        public int ReservationDays
        {
            get { return reservationDays; }
            set { reservationDays = value; }
        }

        // Serialization methods
        public string[] ToCSV()
        {
            string[] csvValues = {
                userId.ToString(),
                id.ToString(),
                accommodationId.ToString(),
                checkIn.ToString("yyyy-MM-dd"),
                checkOut.ToString("yyyy-MM-dd"),
                numGuests.ToString(),
                reservationDays.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            userId = Convert.ToInt32(values[0]);
            id = Convert.ToInt32(values[1]);
            accommodationId = Convert.ToInt32(values[2]);
            checkIn = DateTime.ParseExact(values[3], "yyyy-MM-dd", null);
            checkOut = DateTime.ParseExact(values[4], "yyyy-MM-dd", null);
            numGuests = Convert.ToInt32(values[5]);
            reservationDays = Convert.ToInt32(values[6]);
        }
    }
}
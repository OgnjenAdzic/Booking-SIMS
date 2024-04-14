
﻿using BookingApp.Domain.Model.Enums;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

        
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class AccommodationReservation : ISerializable
    {
        public User user { get; set; }
        public int id { get; set; }
        public Accommodation accommodation { get; set; }
        public DateTime checkIn { get; set; }
        public DateTime checkOut { get; set; }
        public int numGuests { get; set; }
        public int reservationDays { get; set; }

        public AccommodationReservation()
        {
            accommodation = new Accommodation();
            user = new User();
        }

        

        public AccommodationReservation(User user, int id, Accommodation accommodation, DateTime checkIn, DateTime checkOut, int numGuests, int reservationDays)
        {
            this.user = user;
            this.id = id;
            this.accommodation = accommodation;
            this.checkIn = checkIn;
            this.checkOut = checkOut;
            this.numGuests = numGuests;
            this.reservationDays = reservationDays;
        }
        
        public string[] ToCSV()
        {
            string[] csvValues = {
                user.Id.ToString(),
                id.ToString(),
                accommodation.id.ToString(),
                checkIn.ToString("yyyy-MM-dd"),
                checkOut.ToString("yyyy-MM-dd"),
                numGuests.ToString(),
                reservationDays.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            id = Convert.ToInt32(values[1]);
            user = new User() { Id = Convert.ToInt32(values[0]) };
            accommodation = new Accommodation() { id = Convert.ToInt32(values[2]) };
            checkIn = DateTime.ParseExact(values[3], "yyyy-MM-dd", null);
            checkOut = DateTime.ParseExact(values[4], "yyyy-MM-dd", null);
            numGuests = Convert.ToInt32(values[5]);
            reservationDays = Convert.ToInt32(values[6]);

        }

    }
}


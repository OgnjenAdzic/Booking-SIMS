using BookingApp.Model.Enums;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BookingApp.Model
{
    public  class AccommodationReservation : ISerializable
    {
            public int Id { get; set; }
            public User User {  get; set; }
            public Accommodation Accommodation { get; set; }    
            public DateTime CheckIn { get; set; }
            public DateTime CheckOut { get; set; }

            public int NumGuests { get; set; }

            public AccommodationReservation() { }
        public string[] ToCSV()
        {

            string[] csvValues = { User.Id.ToString(), Id.ToString(), Accommodation.Id.ToString(), CheckIn.ToString(), CheckOut.ToString(), NumGuests.ToString() };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {

            User = new User() { Id = Convert.ToInt32(values[0]) };
            Id = Convert.ToInt32(values[1]);
            Accommodation = new Accommodation() { Id = Convert.ToInt32(values[2]) };

            CheckIn = Convert.ToDateTime(values[3]);
            CheckOut = Convert.ToDateTime(values[4]);
            NumGuests = Convert.ToInt32(values[5]);

        }

    }
}

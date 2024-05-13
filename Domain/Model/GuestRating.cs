using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace BookingApp.Model
{
    //Vlasnik ocjenjuje gosta
    public class GuestRating: ISerializable
    {   
        public int id { get; set; } 
        public AccommodationReservation reservation { get; set; }
        public int cleanliness { get; set; }
        public int followingRules { get; set; }
        public string comment { get; set; }
       

        public GuestRating() { 
        
        }

        public string[] ToCSV()
        {
            string[] csvValues = { id.ToString(),reservation.id.ToString(), cleanliness.ToString(), followingRules.ToString(),comment };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            id = Convert.ToInt32(values[0]);    
            reservation = new AccommodationReservation() { id = Convert.ToInt32(values[1]) };
            cleanliness = Convert.ToInt32(values[2]);
            followingRules = Convert.ToInt32(values[3]);
            comment =values[4];
        }


        
    }
}

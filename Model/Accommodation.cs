using BookingApp.Model.Enums;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace BookingApp.Model
{
    public class Accommodation : ISerializable
    {
        public int Id{get;set;}
        public string Name { get;set;}
        public Location Location { get;set;}   
        
        public AccommodationType Type { get;set;}

        public int MaxGuests { get;set;}    
        public int MinReservationDays {get;set;}
        public int CancelationDays { get; set; }

        public User Owner { get; set; }

        public List<string> Pictures { get; set;}

        public Accommodation() { 
        
        
        }

        public string[] ToCSV()
        {
            
            string[] csvValues = { Id.ToString(), Name, Location.Id.ToString(), Type.ToString(), MaxGuests.ToString(), MinReservationDays.ToString(), CancelationDays.ToString(), Owner.Id.ToString(), string.Join(',', Pictures) };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Name = values[1];
            Location = new Location() { Id = Convert.ToInt32(values[2]) };
            Enum.TryParse(values[3], out AccommodationType Type);
            MaxGuests = Convert.ToInt32(values[4]);
            MinReservationDays = Convert.ToInt32(values[5]);
            CancelationDays = Convert.ToInt32(values[6]);
            Owner = new User() { Id = Convert.ToInt32(values[7]) };
            Pictures = values[8].Split(',').ToList();
        }

    }
}

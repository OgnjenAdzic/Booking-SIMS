using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model
{
    public class Location
    {
        public int id { get; set; }
        public string city { get; set; }
        public string country { get; set; }

        public Location() { }

        public Location(int id, string city, string country)
        {
            this.id = id;
            this.city = city;
            this.country = country;
        }

        
        public int GetId()
        {
            return id;
        }

        public void SetId(int id)
        {
            this.id = id;
        }

        public string GetCity()
        {
            return city;
        }

        public void SetCity(string city)
        {
            this.city = city;
        }

        public string GetCountry()
        {
            return country;
        }

        public void SetCountry(string country)
        {
            this.country = country;
        }
    }
}


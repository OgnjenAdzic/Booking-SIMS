
﻿using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.Model
{

    public class Location : ISerializable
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

         public string[] ToCSV()
        {
            string[] csvValues = { id.ToString(), city, country };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            id = Convert.ToInt32(values[0]);
            city = values[1];
            country = values[2];
        }


        public Location(string locationString)
        {
            var parts = locationString.Split(',');
            if (parts.Length == 2)
            {
                city = parts[0].Trim();
                country = parts[1].Trim();
            }
            else
            {
                throw new ArgumentException("Invalid location format. Use format: City, Country");
            }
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

        public override string ToString()
        {
            return city + " " + country;
        }
    }
}


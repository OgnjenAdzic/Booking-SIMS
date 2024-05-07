using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.IRepository
{
    public interface ILocationRepository
    {
        List<Location> GetAll();
        Location Save(Location location);
        int NextId();
        Location GetById(int id);
    }
}

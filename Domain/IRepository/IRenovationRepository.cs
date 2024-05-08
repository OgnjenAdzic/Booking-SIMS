using BookingApp.Domain.Model;
using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.IRepository
{
    public interface IRenovationReository
    {
        List<Renovation> GetAll();
        List<Renovation> GetAllWithOwners();
        Renovation Save(Renovation renovation);
        Renovation GetById(int id);
        void Delete(Renovation renovation);
        Renovation Update(Renovation renovation);
        List<Renovation> GetAllByOwnerId(int ownerId);
        List<Renovation> GetAllByAccomodationId(int id);
    }
}

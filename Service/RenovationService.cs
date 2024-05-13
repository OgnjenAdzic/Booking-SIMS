using BookingApp.Doamin.Repository;
using BookingApp.Domain.Model;
using BookingApp.IRepository;
using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BookingApp.Service
{
    public class RenovationService
    {
        private IRenovationReository _renovationRepository;
        private IAccommodationRepository _accommodationRepository;
        public RenovationService()
        {
            _renovationRepository = Injector.CreateInstance<IRenovationReository>();
            _accommodationRepository = Injector.CreateInstance<IAccommodationRepository>();
        }

        public List<Renovation> GetAll()
        {
            return _renovationRepository.GetAll();
        }
        public List<Renovation> GetAllByOwnerId(int ownerId) {
            return _renovationRepository.GetAllByOwnerId(ownerId);
        }
        public List<Renovation> GetAllByAccomodationId(int id) { 
            return _renovationRepository.GetAllByAccomodationId(id);
        }

        public Renovation DeclineRenovations(int renovationId)
        {
            Renovation renovation = _renovationRepository.GetById(renovationId);
            if(renovation == null)
            {
                return null;
            }
            
            DateTime endDate = renovation.EndDate;
            if (DateTime.Now.AddDays(5) > endDate)
            {
                return null;
            }

            renovation.Status = Domain.Model.Enums.StatusOfRenovation.CANCELED;

            _renovationRepository.Update(renovation);

            return renovation;
        }
        public Renovation Save(Renovation renovation) {
            return _renovationRepository.Save(renovation);
        
        }
    }
}

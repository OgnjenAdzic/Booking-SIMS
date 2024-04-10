using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service
{
    public class RescheduleReservationsService
    {
        private RescheduleReservationsRepository _rescheduleReservationsRepository;

        public RescheduleReservationsService()
        {
            _rescheduleReservationsRepository = new RescheduleReservationsRepository();
        }



        public List<RescheduleReservations> GetByOwnerAndStatusPending( int ownerId) {
            return _rescheduleReservationsRepository.GetByOwnerAndStatusPending(ownerId);
        }


    }
}

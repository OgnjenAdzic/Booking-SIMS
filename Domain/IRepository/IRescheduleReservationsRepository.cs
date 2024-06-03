using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.IRepository
{
    public interface IRescheduleReservationsRepository
    {
        List<RescheduleReservations> BindOwner();
        List<RescheduleReservations> BindAccommodation();
        List<RescheduleReservations> BindReservations();
        List<RescheduleReservations> BindLocation();
        List<RescheduleReservations> GetAll();
        RescheduleReservations Save(RescheduleReservations rescheduleReservations);
        int NextId();
        RescheduleReservations GetById(int id);
        void Delete(RescheduleReservations rescheduleReservations);
        RescheduleReservations Update(RescheduleReservations rescheduleReservations);
        List<RescheduleReservations> GetByOwnerAndStatusPending(int ownerId);
        List<RescheduleReservations> GetRescheduledAnswers(int guestId);
        List<RescheduleReservations> GetAllReservationsForReschedule(int guestId);
        
        public List<RescheduleReservations> GetByAccommodationId(int accommodationId);
        public List<RescheduleReservations> GetMonthByAccommodationId(int id,int year);
    }
}

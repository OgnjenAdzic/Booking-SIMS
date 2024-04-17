using BookingApp.Doamin.Repository;
using BookingApp.Model;
using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.WPF.ViewModel
{
    public class RescheduledOverviewViewModel: INotifyPropertyChanged
    {
        public ObservableCollection<RescheduleReservations> rescheduleReservations { get; set; }
        private RescheduleReservationsRepository _repository;
        public RescheduledOverviewViewModel()
        {

            _repository = new RescheduleReservationsRepository();
            int logedIn = SignInForm.LoggedUser.Id;
            rescheduleReservations = new ObservableCollection<RescheduleReservations>(_repository.GetAllReservationsForReschedule(logedIn));

        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

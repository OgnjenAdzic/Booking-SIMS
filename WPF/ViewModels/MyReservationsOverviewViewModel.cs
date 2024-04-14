using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.WPF.View;
using BookingApp.WPF.ViewModels;

namespace BookingApp.WPF.ViewModels
{
    public class MyReservationsOverviewViewModel : INotifyPropertyChanged
    {
        private AccommodationReservationRepository _accommodationReservationRepository;
        private AccommodationReservation _selectedReservation;
        private ObservableCollection<AccommodationReservation> _reservations;

        public MyReservationsOverviewViewModel()
        {
            _accommodationReservationRepository = new AccommodationReservationRepository();
            int loginId = SignInForm.LoggedUser.Id;
            Reservations = new ObservableCollection<AccommodationReservation>(_accommodationReservationRepository.GetReservations(loginId));
            RescheduleReservationCommand = new RelayCommand(RescheduleReservation);
        }

        public AccommodationReservation SelectedReservation
        {
            get { return _selectedReservation; }
            set
            {
                _selectedReservation = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<AccommodationReservation> Reservations
        {
            get { return _reservations; }
            set
            {
                _reservations = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand RescheduleReservationCommand { get; }

        private void RescheduleReservation(object parameter)
        {
            if (SelectedReservation != null)
            {
                
                RescheduleReservationOverview rescheduleReservation = new RescheduleReservationOverview(SelectedReservation);
                rescheduleReservation.Show();
            }
            else
            {
                MessageBox.Show("First select a reservation");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

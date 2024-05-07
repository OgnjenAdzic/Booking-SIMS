using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BookingApp.Doamin.Repository;
using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.WPF.View;
using BookingApp.WPF.ViewModel;

namespace BookingApp.WPF.ViewModel
{
    public class MyReservationsOverviewViewModel : INotifyPropertyChanged
    {
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;

        private AccommodationReservationService _service;
        private AccommodationReservation _selectedReservation;
        private ObservableCollection<AccommodationReservation> _reservations;

        public MyReservationsOverviewViewModel()
        {
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _service = new AccommodationReservationService(_accommodationReservationRepository, _guestRatingRepository);
            int loginId = SignInForm.LoggedUser.Id;
            Reservations = new ObservableCollection<AccommodationReservation>(_service.GetReservations(loginId));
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

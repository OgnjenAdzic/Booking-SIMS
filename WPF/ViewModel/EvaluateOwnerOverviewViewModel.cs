using BookingApp.Model;
using BookingApp.WPF.View;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Service;
using BookingApp.Doamin.Repository;
using BookingApp.IRepository;

namespace BookingApp.WPF.ViewModel
{
    public class EvaluateOwnerOverviewViewModel : INotifyPropertyChanged
    {
        private IOwnerAccommodationRatingRepository _ownerAccommodationRatingRepositroy;
        private OwnerAccommodationRatingService _service;
        private AccommodationReservation _selectedReservation;
        private ObservableCollection<AccommodationReservation> _reservations;

        public ICommand RateOwnerCommand { get; private set; }

        public ObservableCollection<AccommodationReservation> Reservations
        {
            get { return _reservations; }
            set
            {
                _reservations = value;
                OnPropertyChanged();
            }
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

        public EvaluateOwnerOverviewViewModel()
        {
            _ownerAccommodationRatingRepositroy = Injector.CreateInstance<IOwnerAccommodationRatingRepository>();
            _service = new OwnerAccommodationRatingService();

            RateOwnerCommand = new RelayCommand(param => RateOwner());
            LoadReservations();
        }

        private void LoadReservations()
        {
            int loginId = SignInForm.LoggedUser.Id;
            Reservations = new ObservableCollection<AccommodationReservation>(_service.GetAllReservationsForRating(loginId));
        }

        private void RateOwner()
        {
            if (SelectedReservation == null)
            {
                MessageBoxResult result = MessageBox.Show("Must Select Reservation");
                return;
            }

            RatingOwnerForm ratingOwnerForm = new RatingOwnerForm(SelectedReservation);
            ratingOwnerForm.ShowDialog();
            UpdateWindow();
        }

        private void UpdateWindow()
        {
            int loggedId = SignInForm.LoggedUser.Id;
            Reservations.Clear();

            foreach (AccommodationReservation reservation in _service.GetAllReservationsForRating(loggedId))
            {
                Reservations.Add(reservation);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

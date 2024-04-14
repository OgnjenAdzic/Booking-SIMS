using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.WPF.View;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.ViewModels
{
    public class EvaluateOwnerOverviewViewModel : INotifyPropertyChanged
    {
        private OwnerAccommodationRatingRepositroy _ownerAccommodationRatingRepositroy;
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
            _ownerAccommodationRatingRepositroy = new OwnerAccommodationRatingRepositroy();
            RateOwnerCommand = new RelayCommand(param => RateOwner());
            LoadReservations();
        }

        private void LoadReservations()
        {
            int loginId = SignInForm.LoggedUser.Id;
            Reservations = new ObservableCollection<AccommodationReservation>(_ownerAccommodationRatingRepositroy.GetAllReservationsForRating(loginId));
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

            foreach (AccommodationReservation reservation in _ownerAccommodationRatingRepositroy.GetAllReservationsForRating(loggedId))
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

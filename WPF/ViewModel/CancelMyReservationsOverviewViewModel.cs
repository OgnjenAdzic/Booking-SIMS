using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Doamin.Repository;
using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.Utility;
using BookingApp.WPF.View;

namespace BookingApp.WPF.ViewModel
{
    public class CancelMyReservationsOverviewViewModel : INotifyPropertyChanged
    {
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository;

        private AccommodationReservationService _service;
        private AccommodationReservation _selectedReservation;
        private ObservableCollection<AccommodationReservation> _reservations;

        public event PropertyChangedEventHandler PropertyChanged;

        private int points;
        private bool _superGuest;
        private string status;
        private string logedIn;
        public string Status
        {
            get { return status; }
            set
            {
                status = value;
                OnPropertyChanged();
            }
        }

        public string LogedUser
        {
            get { return logedIn; }
            set
            {
                logedIn = value;
                OnPropertyChanged();
            }
        }

        public bool SuperGuest
        {
            get { return _superGuest; }
            set
            {
                _superGuest = value;
                OnPropertyChanged();
            }
        }
        public int Points
        {
            get { return points; }
            set
            {
                points = value;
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

        public ObservableCollection<AccommodationReservation> Reservations
        {
            get { return _reservations; }
            set
            {
                _reservations = value;
                OnPropertyChanged();
            }
        }

        public ICommand CancelReservationCommand { get; }

        public CancelMyReservationsOverviewViewModel()
        {
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();
            _service = new AccommodationReservationService(_accommodationReservationRepository, _guestRatingRepository, _userRepository);

            int loginId = SignInForm.LoggedUser.Id;
            Reservations = new ObservableCollection<AccommodationReservation>(_service.GetCancellationReservations(loginId));

            CancelReservationCommand = new RelayCommand(CancelReservation);
        }

        private void CancelReservation(object parameter)
        {
            if (SelectedReservation != null)
            {
                _accommodationReservationRepository.RemoveReservation(SelectedReservation.id);
                MessageBox.Show("Reservation successfully cancelled.");
                RefreshReservations();
            }
            else
            {
                MessageBox.Show("Please select a reservation to cancel.");
            }
        }

        private void RefreshReservations()
        {
            int loginId = SignInForm.LoggedUser.Id;
            Reservations.Clear();
            foreach (var reservation in _service.GetCancellationReservations(loginId))
            {
                Reservations.Add(reservation);
            }
        }
        private void LoadUser()
        {
            LogedUser = SignInForm.LoggedUser.Username;
            int loginId = SignInForm.LoggedUser.Id;
            User guest = new User();
            guest = _service.GetById(loginId);
            Points = guest.points;
            SuperGuest = guest.superGuest;
            if (SuperGuest)
            {
                Status = "Super guest";
            }
            else
            {
                Status = "Guest";
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

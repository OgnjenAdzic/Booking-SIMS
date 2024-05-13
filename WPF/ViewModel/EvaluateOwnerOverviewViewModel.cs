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
using System.Linq;

namespace BookingApp.WPF.ViewModel
{
    public class EvaluateOwnerOverviewViewModel : INotifyPropertyChanged
    {
        private IOwnerAccommodationRatingRepository _ownerAccommodationRatingRepositroy;
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository;

        private OwnerAccommodationRatingService _service;
        private AccommodationReservation _selectedReservation;
        private ObservableCollection<AccommodationReservation> _reservations;

        private string logedIn;
        private string status;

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

        public ICommand RateOwnerCommand { get; private set; }
        public ICommand LogoutCommand { get; set; }
        public ICommand EvaluateCommand { get; set; }
        public ICommand SeeReservationsCommand { get; set; }
        public ICommand RescheduleReservationsCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        public ICommand ReviewsCommand { get; set; }



        public EvaluateOwnerOverviewViewModel()
        {
            _ownerAccommodationRatingRepositroy = Injector.CreateInstance<IOwnerAccommodationRatingRepository>();
            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();

            _service = new OwnerAccommodationRatingService(_ownerAccommodationRatingRepositroy, _accommodationReservationRepository, _guestRatingRepository, _userRepository);

            RateOwnerCommand = new RelayCommand(param => RateOwner());
            LogoutCommand = new RelayCommand(param => Logout());
            EvaluateCommand = new RelayCommand(param => Evaluate());
            SeeReservationsCommand = new RelayCommand(param => SeeReservations());
            RescheduleReservationsCommand = new RelayCommand(param => RescheduleReservations());
            HomeCommand = new RelayCommand(param => Home());
            ReviewsCommand = new RelayCommand(param => Reviews());

            LoadReservations();
            LoadUser();
        }

        private void LoadReservations()
        {
            int loginId = SignInForm.LoggedUser.Id;
            Reservations = new ObservableCollection<AccommodationReservation>(_service.GetAllReservationsForRating(loginId));
        }
        private void LoadUser()
        {
            LogedUser = SignInForm.LoggedUser.Username;
            if (SignInForm.LoggedUser.Type == UserType.OWNER)
            {
                Status = "Owner";
            }
            else if (SignInForm.LoggedUser.Type == UserType.GUEST)
            {
                Status = "Guest";
            }
            else
            {
                Status = "Tourist";
            }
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
        public void Logout()
        {
            SignInForm signIn = new SignInForm();
            signIn.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();

        }

        public void Home()
        {
            Window1 w1 = new Window1();
            w1.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }

        public void Evaluate()
        {
            EvaluateOwnerOverview evaluateOwner = new EvaluateOwnerOverview();
            evaluateOwner.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }



        public void SeeReservations()
        {
            MyReservationsOverview myReservations = new MyReservationsOverview();
            myReservations.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }

        public void RescheduleReservations()
        {
            RescheduledOverview rescheduled = new RescheduledOverview();
            rescheduled.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }
        private void Reviews()
        {
            ReviewsOverview reviewsOverview = new ReviewsOverview();
            reviewsOverview.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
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
        private IUserRepository _userRepository;


        private AccommodationReservationService _service;

        private AccommodationReservation _selectedReservation;

        private ObservableCollection<AccommodationReservation> _reservations;

        private string logedIn;
        private string status;

        public ICommand CancelReservationCommand { get; }
        public ICommand LogoutCommand { get; set; }
        public ICommand EvaluateCommand { get; set; }
        public ICommand SeeReservationsCommand { get; set; }
        public ICommand RescheduleReservationsCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        public ICommand RescheduleReservationCommand { get; }
        public ICommand ReviewsCommand { get; set; }
        public MyReservationsOverviewViewModel()
        {
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();

            _service = new AccommodationReservationService(_accommodationReservationRepository, _guestRatingRepository, _userRepository);

            int loginId = SignInForm.LoggedUser.Id;
            LoadUser();

            Reservations = new ObservableCollection<AccommodationReservation>(_service.GetReservations(loginId));

            RescheduleReservationCommand = new RelayCommand(RescheduleReservation);
            CancelReservationCommand = new RelayCommand(CancelReservation);
            LogoutCommand = new RelayCommand(param => Logout());
            EvaluateCommand = new RelayCommand(param => Evaluate());
            SeeReservationsCommand = new RelayCommand(param => SeeReservations());
            RescheduleReservationsCommand = new RelayCommand(param => RescheduleReservations());
            HomeCommand = new RelayCommand(param => Home());
            ReviewsCommand = new RelayCommand(param => Reviews());
        }

        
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


        
        public void Logout()
        {
            SignInForm signIn = new SignInForm();
            signIn.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();

        }

        public void Home()
        {
            Window1 w1 = new Window1();
            w1.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }

        public void Evaluate()
        {
            EvaluateOwnerOverview evaluateOwner = new EvaluateOwnerOverview();
            evaluateOwner.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }

        

        public void SeeReservations()
        {
            MyReservationsOverview myReservations = new MyReservationsOverview();
            myReservations.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }
        private void Reviews()
        {
            ReviewsOverview reviewsOverview = new ReviewsOverview();
            reviewsOverview.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }

        public void RescheduleReservations()
        {
            RescheduledOverview rescheduled = new RescheduledOverview();
            rescheduled.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }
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
            foreach (var reservation in _service.GetReservations(loginId))
            {
                Reservations.Add(reservation);
            }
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

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

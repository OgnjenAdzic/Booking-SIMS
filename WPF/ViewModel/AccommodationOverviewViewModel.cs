using BookingApp.Doamin.Repository;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.WPF.View;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.IRepository;

namespace BookingApp.WPF.ViewModel
{
    public class AccommodationOverviewViewModel : INotifyPropertyChanged
    {
        
        private IAccommodationRepository _accommodationRepository;
        private ILocationRepository _locationRepository;
        private ObservableCollection<Accommodation> _accommodations;
        private Accommodation _selectedAccommodation;
        private AccommodationService _serivce;
        private string logedIn;
        private string status;

        public ObservableCollection<Accommodation> Accommodations
        {
            get { return _accommodations; }
            set
            {
                _accommodations = value;
                OnPropertyChanged();
            }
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
        public Accommodation SelectedAccommodation
        {
            get { return _selectedAccommodation; }
            set
            {
                _selectedAccommodation = value;
                OnPropertyChanged();
            }
        }

        private string _searchText;
        public string SearchText
        {
            get { return _searchText; }
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        public ICommand MakeReservationCommand { get; set; }
        public ICommand SearchCommand { get; set; }
        public ICommand LogoutCommand { get; set; }
        public ICommand EvaluateCommand { get; set; }
        public ICommand CancelReservationsCommand { get; set; }
        public ICommand SeeReservationsCommand { get; set; }
        public ICommand RescheduleReservationsCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        public ICommand ReviewsCommand { get; set; }

        public AccommodationOverviewViewModel()
        {

            _accommodationRepository = Injector.CreateInstance<IAccommodationRepository>();
            _locationRepository = Injector.CreateInstance<ILocationRepository>();
            _serivce = new AccommodationService(_accommodationRepository, _locationRepository);

            LoadUser();
            LoadAccommodations();

            SearchCommand = new RelayCommand(param => Search(SearchText));
            MakeReservationCommand = new RelayCommand(param => MakeReservation());
            LogoutCommand = new RelayCommand(param => Logout());
            EvaluateCommand = new RelayCommand(param => Evaluate());
            CancelReservationsCommand = new RelayCommand(param => CancelReservations());
            SeeReservationsCommand = new RelayCommand(param => SeeReservations());
            RescheduleReservationsCommand = new RelayCommand(param => RescheduleReservations());
            HomeCommand = new RelayCommand(param => Home());
            ReviewsCommand = new RelayCommand(param => Reviews());
        }

        

        private void LoadAccommodations()
        {
            Accommodations = new ObservableCollection<Accommodation>(_serivce.GetAll());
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


        public void Search(string searchText)
        {
            if (string.IsNullOrEmpty(searchText))
            {
                LoadAccommodations();
            }
            else
            {
                string[] parameters = searchText.Split(',');

                string name = parameters.Length > 0 ? parameters[0].Trim() : "";
                string location = parameters.Length > 1 ? parameters[1].Trim() : "";
                string type = parameters.Length > 2 ? parameters[2].Trim() : "";
                int numGuests = parameters.Length > 3 ? int.TryParse(parameters[3].Trim(), out int result) ? result : 0 : 0;
                int minDays = parameters.Length > 4 ? int.TryParse(parameters[4].Trim(), out int minResult) ? minResult : 0 : 0;

                Accommodations = new ObservableCollection<Accommodation>(
                    _serivce.SearchAccommodation(name, location, type, numGuests, minDays));
            }
        }

        public void MakeReservation()
        {
            if (SelectedAccommodation == null)
            {
                MessageBox.Show("Please select an accommodation before making a reservation.");
            }
            else
            {
                ReservationOverview reservationOverview = new ReservationOverview(SelectedAccommodation);
                reservationOverview.Show();
            }
        }

        public void Logout()
        {
            SignInForm signIn = new SignInForm();
            signIn.Show();
            Application.Current.Windows.OfType<Window1>().FirstOrDefault()?.Close();
            
        }

        public void Home()
        {
            Window1 w1 = new Window1();
            w1.Show();
            Application.Current.Windows.OfType<Window1>().FirstOrDefault()?.Close();
        }

        public void Evaluate()
        {
            EvaluateOwnerOverview evaluateOwner = new EvaluateOwnerOverview();
            evaluateOwner.Show();
            Application.Current.Windows.OfType<Window1>().FirstOrDefault()?.Close();
        }

        public void CancelReservations()
        {
            CancelMyReservationsOverview seeReservations = new CancelMyReservationsOverview();
            seeReservations.Show();
        }

        public void SeeReservations()
        {
            MyReservationsOverview myReservations = new MyReservationsOverview();
            myReservations.Show();
            Application.Current.Windows.OfType<Window1>().FirstOrDefault()?.Close();
        }

        public void RescheduleReservations()
        {
            RescheduledOverview rescheduled = new RescheduledOverview();
            rescheduled.Show();
            Application.Current.Windows.OfType<Window1>().FirstOrDefault()?.Close();
        }
        private void Reviews()
        {
            ReviewsOverview reviewsOverview = new ReviewsOverview();
            reviewsOverview.Show();
            Application.Current.Windows.OfType<Window1>().FirstOrDefault()?.Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}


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
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Controls;
using BookingApp.Domain;
using BookingApp.Utility;

namespace BookingApp.WPF.ViewModel
{
    public class AccommodationOverviewViewModel : INotifyPropertyChanged
    {
        private const string PlaceholderImagePath = "/Resources/Images/file_piribv.jpg";

        private IAccommodationRepository _accommodationRepository;
        private ILocationRepository _locationRepository;
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository ;

        private ObservableCollection<Accommodation> _accommodations;
        private Accommodation _selectedAccommodation;
        private AccommodationService _accommodationService;
        private AccommodationReservationService _accommodationReservationService;

        private string logedIn;
        private string status;
        private int points;
        private int userId;
        private bool _superGuest;
        private bool _isAccommodationSelected;

        private ReservationOverviewViewModel _reservationOverviewViewModel;
        public bool SuperGuest
        {
            get { return _superGuest; }
            set
            {
                _superGuest = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Accommodation> Accommodations
        {
            get { return _accommodations; }
            set
            {
                _accommodations = value;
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
                IsAccommodationSelected = _selectedAccommodation != null;
            }
        }
        public bool IsAccommodationSelected
        {
            get { return _isAccommodationSelected; }
            set
            {
                _isAccommodationSelected = value;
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
        public ICommand CleareCommand { get; }
        public ICommand LogoutCommand { get; set; }
        public ICommand EvaluateCommand { get; set; }
        public ICommand CancelReservationsCommand { get; set; }
        public ICommand SeeReservationsCommand { get; set; }
        public ICommand RescheduleReservationsCommand { get; set; }
        public ICommand AnywhereCommand { get; }
        public ICommand ForumCommand { get; }
        public ICommand HomeCommand { get; set; }
        public ICommand ReviewsCommand { get; set; }
        public ICommand FocusAccommodationsCommand { get; }
        public ICommand FocusSearchTextBoxCommand { get; }
        public ICommand OpenOptionsCommand { get; }
        public ICommand OpenShortcutCommand { get; }

        public AccommodationOverviewViewModel()
        {

            _accommodationRepository = Injector.CreateInstance<IAccommodationRepository>();
            _locationRepository = Injector.CreateInstance<ILocationRepository>();
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();

            _accommodationService = new AccommodationService(_accommodationRepository, _locationRepository);
            _accommodationReservationService =
                new AccommodationReservationService(_accommodationReservationRepository, _guestRatingRepository, _userRepository);

            GetUserId();
            LoadAccommodations();

            _accommodationReservationService.SuperGuest(userId);

            SearchCommand = new RelayCommand(param => Search(SearchText));
            CleareCommand = new RelayCommand(param => Cleare());
            MakeReservationCommand = new RelayCommand(param => MakeReservation());
            LogoutCommand = new RelayCommand(param => Logout());
            EvaluateCommand = new RelayCommand(param => Evaluate());
            CancelReservationsCommand = new RelayCommand(param => CancelReservations());
            SeeReservationsCommand = new RelayCommand(param => SeeReservations());
            RescheduleReservationsCommand = new RelayCommand(param => RescheduleReservations());
            HomeCommand = new RelayCommand(param => Home());
            ReviewsCommand = new RelayCommand(param => Reviews());
            FocusAccommodationsCommand = new RelayCommand(FocusAccommodations);
            FocusSearchTextBoxCommand = new RelayCommand(FocusSearchTextBox);
            OpenOptionsCommand = new RelayCommand(OpenOptions);
            OpenShortcutCommand = new RelayCommand(param => OpenShortcut());
            AnywhereCommand = new RelayCommand(param => Anywhere());
            ForumCommand = new RelayCommand(param => OpenForum());

            LoadUser();

    
        }

        

 
        private void LoadAccommodations()
        {
            Accommodations = new ObservableCollection<Accommodation>(_accommodationService.GetAll());
            
        }

        private void GetUserId()
        {
            userId = SignInForm.LoggedUser.Id;
        }

        private void LoadUser()
        {
            LogedUser = SignInForm.LoggedUser.Username;
            User guest = new User();
            guest = _accommodationReservationService.GetById(userId);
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
                    _accommodationService.SearchAccommodation(name, location, type, numGuests, minDays));
            }
        }
        public void Cleare()
        {
            LoadAccommodations();
            SearchText = "";
        }

        public void MakeReservation()
        {
            if (SelectedAccommodation == null)
            {
                MessageBox.Show("Please select an accommodation before making a reservation.");
            }
            else
            {
                ReservationOverview reservationOverview = new ReservationOverview(SelectedAccommodation, userId);
                reservationOverview.ShowDialog();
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
        private void Anywhere()
        {
            AnywhereOverview anywhere = new AnywhereOverview();
            anywhere.Show();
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
        private void OpenForum()
        {
            ForumOverview forumOverview = new ForumOverview();
            forumOverview.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }
        private void OpenShortcut()
        {
            ShortcutOverview shortcutOverview = new ShortcutOverview();
            shortcutOverview.ShowDialog();
        }
        private void FocusAccommodations(object parameter)
        {
            if (Accommodations != null && Accommodations.Any())
            {
                SelectedAccommodation = Accommodations.First();
                var mainWindow = Application.Current.MainWindow;
                if (mainWindow != null)
                {
                    var accommodationsListView = mainWindow.FindName("AccommodationsListView") as IInputElement;
                    if (accommodationsListView != null)
                    {
                        Keyboard.Focus(accommodationsListView);
                    }
                }
            }
        }

        private void FocusSearchTextBox(object parameter)
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null)
            {
                var searchTextBox = UIHelpr.FindChild<TextBox>(mainWindow, "SearchTextBox");
                if (searchTextBox != null)
                {
                    Keyboard.Focus(searchTextBox);
                }
            }
        }
        private void OpenOptions(object parameter)
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null)
            {
                var optionsMenu = UIHelpr.FindChild<MenuItem>(mainWindow, "OptionsMenu");
                if (optionsMenu != null)
                {
                    optionsMenu.IsSubmenuOpen = true;
                    optionsMenu.Focus();
                }
            }
        }
        

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}


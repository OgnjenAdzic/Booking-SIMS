using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.Utility;
using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows;

namespace BookingApp.WPF.ViewModel
{
    public class AnywhereOverviewViewModel : INotifyPropertyChanged
    {

        private IAccommodationRepository _accommodationRepository;
        private ILocationRepository _locationRepository;
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository;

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
        private DateTime? _startDate;
        private DateTime? _endDate;
        private int _numGuests = 1;
        private int _numDays = 1;
        private int _userId;

        public DateTime? StartDate
        {
            get { return _startDate; }
            set
            {
                if (_startDate != value)
                {
                    _startDate = value;
                    OnPropertyChanged(nameof(StartDate));
                }
            }
        }

        public DateTime? EndDate
        {
            get { return _endDate; }
            set
            {
                if (_endDate != value)
                {
                    _endDate = value;
                    OnPropertyChanged(nameof(EndDate));
                }
            }
        }

        public int NumGuests
        {
            get { return _numGuests; }
            set
            {
                if (_numGuests != value)
                {
                    _numGuests = value;
                    OnPropertyChanged(nameof(NumGuests));
                }
            }
        }

        public int NumDays
        {
            get { return _numDays; }
            set
            {
                if (value != _numDays)
                {
                    _numDays = value;
                    OnPropertyChanged(nameof(NumGuests));
                }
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


        public ICommand MakeReservationCommand { get; set; }
        public ICommand LogoutCommand { get; set; }
        public ICommand EvaluateCommand { get; set; }
        public ICommand CancelReservationsCommand { get; set; }
        public ICommand SeeReservationsCommand { get; set; }
        public ICommand RescheduleReservationsCommand { get; set; }
        public ICommand AnywhereCommand { get; }
        public ICommand HomeCommand { get; set; }
        public ICommand ReviewsCommand { get; set; }
        public ICommand FocusAccommodationsCommand { get; }       
        public ICommand OpenOptionsCommand { get; }
        public ICommand OpenShortcutCommand { get; }
        public ICommand SeeAvailableCommand { get; }
        public ICommand ForumCommand { get; }

        public AnywhereOverviewViewModel()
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
            LoadUser();

            StartDate = null;
            EndDate = null;

            _accommodationReservationService.SuperGuest(userId);

            
            MakeReservationCommand = new RelayCommand(param => MakeReservation());
            LogoutCommand = new RelayCommand(param => Logout());
            EvaluateCommand = new RelayCommand(param => Evaluate());
            CancelReservationsCommand = new RelayCommand(param => CancelReservations());
            SeeReservationsCommand = new RelayCommand(param => SeeReservations());
            RescheduleReservationsCommand = new RelayCommand(param => RescheduleReservations());
            HomeCommand = new RelayCommand(param => Home());
            ReviewsCommand = new RelayCommand(param => Reviews());
            FocusAccommodationsCommand = new RelayCommand(FocusAccommodations);
            
            OpenOptionsCommand = new RelayCommand(OpenOptions);
            OpenShortcutCommand = new RelayCommand(param => OpenShortcut());
            AnywhereCommand = new RelayCommand(param => Anywhere());
            SeeAvailableCommand = new RelayCommand(param => SeeAvailable());
            ForumCommand = new RelayCommand(param => OpenForum());
        }

        private void SeeAvailable()
        {
            Accommodations = new ObservableCollection<Accommodation>(_accommodationService.SearchAvailableAccommodations(NumGuests, StartDate, EndDate, NumDays));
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


        
    

        public void MakeReservation()
        {
            if (SelectedAccommodation == null)
            {
                MessageBox.Show("Please select an accommodation before making a reservation.");
            }
            else
            {
                if (StartDate.HasValue && EndDate.HasValue)
                {
                    DateTime start = StartDate.Value; 
                    DateTime end = EndDate.Value;

                    CholseDateForReservationOverview choseDate = new CholseDateForReservationOverview(SelectedAccommodation, userId, start, end, NumGuests, NumDays);
                    choseDate.ShowDialog();
                }
                else
                {
                    DateTime start = DateTime.Today;
                    DateTime end = DateTime.Today.AddDays(30);

                    CholseDateForReservationOverview choseDate = new CholseDateForReservationOverview(SelectedAccommodation, userId, start, end, NumGuests, NumDays);
                    choseDate.ShowDialog();
                }
                
            }
        }

        public void Logout()
        {
            SignInForm signIn = new SignInForm();
            signIn.Show();
            Application.Current.Windows.OfType<AnywhereOverview>().FirstOrDefault()?.Close();

        }

        public void Home()
        {
            Window1 w1 = new Window1();
            w1.Show();
            Application.Current.Windows.OfType<AnywhereOverview>().FirstOrDefault()?.Close();
        }
        private void OpenForum()
        {
            ForumOverview forumOverview = new ForumOverview();
            forumOverview.Show();
            Application.Current.Windows.OfType<AnywhereOverview>().FirstOrDefault()?.Close();
        }
        private void Anywhere()
        {
            AnywhereOverview anywhere = new AnywhereOverview();
            anywhere.Show();
            Application.Current.Windows.OfType<AnywhereOverview>().FirstOrDefault()?.Close();
        }
        public void Evaluate()
        {
            EvaluateOwnerOverview evaluateOwner = new EvaluateOwnerOverview();
            evaluateOwner.Show();
            Application.Current.Windows.OfType<AnywhereOverview>().FirstOrDefault()?.Close();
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
            Application.Current.Windows.OfType<AnywhereOverview>().FirstOrDefault()?.Close();
        }

        public void RescheduleReservations()
        {
            RescheduledOverview rescheduled = new RescheduledOverview();
            rescheduled.Show();
            Application.Current.Windows.OfType<AnywhereOverview>().FirstOrDefault()?.Close();
        }
        private void Reviews()
        {
            ReviewsOverview reviewsOverview = new ReviewsOverview();
            reviewsOverview.Show();
            Application.Current.Windows.OfType<AnywhereOverview>().FirstOrDefault()?.Close();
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

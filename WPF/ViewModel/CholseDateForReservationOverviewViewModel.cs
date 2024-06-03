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
    public class CholseDateForReservationOverviewViewModel : INotifyPropertyChanged
    {
        private DateTime _startDate;
        private DateTime _endDate;
        private int _numGuests = 1;
        private int _numDays = 1;
        private int _userId;
        private bool _isSelected;
        private Accommodation _selectedAccommodation;
        private ObservableCollection<AvailablePeriodViewModel> _availablePeriods { get; set; }
        private AvailablePeriodViewModel _selectedAvailablePeriod;

        private readonly AccommodationReservationService _accommodationReservationService;

        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository;

        public event EventHandler ReservationClosed;

        public DateTime StartDate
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

        public DateTime EndDate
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
        public Accommodation SelectedAccommodation
        {
            get { return _selectedAccommodation; }
            set
            {
                if (value != _selectedAccommodation)
                {
                    _selectedAccommodation = value;
                    OnPropertyChanged(nameof(SelectedAccommodation));

                }
            }
        }
        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                _isSelected = value;
                OnPropertyChanged();
            }
        }
        public AvailablePeriodViewModel SelectedAvailablePeriod
        {
            get { return _selectedAvailablePeriod; }
            set
            {
                _selectedAvailablePeriod = value;
                OnPropertyChanged();
                IsSelected = _selectedAvailablePeriod != null;
            }
        }

        public ObservableCollection<AvailablePeriodViewModel> AvailablePeriods
        {
            get { return _availablePeriods; }
            set
            {
                _availablePeriods = value;
                OnPropertyChanged(nameof(AvailablePeriods));
            }
        }
        public ICommand MakeReservationCommand { get; set; }
       
        public ICommand FocusAccommodationsCommand { get; }
      
        public ICommand CloseWindowCommand { get; private set; }
        public ICommand OpenOptionsCommand { get; }
        public ICommand OpenShortcutCommand { get; }


        public CholseDateForReservationOverviewViewModel()
        {

        }
        public CholseDateForReservationOverviewViewModel(Accommodation selectedAccommodation, int userId, DateTime start, DateTime end, int numGuest, int numDays)
        {
            SelectedAccommodation = selectedAccommodation;
            _userId = userId;
            _availablePeriods = new ObservableCollection<AvailablePeriodViewModel>();

            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();

            _accommodationReservationService = new AccommodationReservationService(_accommodationReservationRepository, _guestRatingRepository, _userRepository);

            StartDate = start;
            EndDate = end;

            Search(null);

            MakeReservationCommand = new RelayCommand(MakeReservation);        
            FocusAccommodationsCommand = new RelayCommand(FocusAccommodations);        
            CloseWindowCommand = new RelayCommand(CloseWindow);
            OpenOptionsCommand = new RelayCommand(OpenOptions);
            OpenShortcutCommand = new RelayCommand(param => OpenShortcut());
        }



        private void Search(object obj)
        {

            List<AccommodationReservation> reservations = _accommodationReservationService.GetReservationsForAccommodation(SelectedAccommodation.id);
            List<(DateTime, DateTime)> availablePeriods = _accommodationReservationService.GetAvailablePeriods(StartDate, EndDate, NumGuests, NumDays, SelectedAccommodation, reservations);

            AddAvailable(NumGuests, NumDays, availablePeriods);    

            
        }
        private void AddAvailable(int numGuests, int numDays, List<(DateTime, DateTime)> availablePeriods)
        {
            
            AvailablePeriods.Clear();
            foreach (var period in availablePeriods)
            {
                DateTime endDateOfPeriod = period.Item1.AddDays(numDays);
                AvailablePeriods.Add(new AvailablePeriodViewModel { CheckIn = period.Item1.ToShortDateString(), CheckOut = period.Item2.ToShortDateString() });
            }

        }

        private void MakeReservation(object obj)
        {
            User guest = _accommodationReservationService.GetById(_userId);

            if (SelectedAvailablePeriod != null)
            {

                DateTime checkIn = DateTime.Parse(SelectedAvailablePeriod.CheckIn);
                DateTime checkOut = DateTime.Parse(SelectedAvailablePeriod.CheckOut);

                AccommodationReservation newReservation = new AccommodationReservation()
                {
                    user = SignInForm.LoggedUser,
                    id = 0,
                    accommodation = SelectedAccommodation,
                    checkIn = checkIn,
                    checkOut = checkOut,
                    numGuests = NumGuests,
                    reservationDays = NumDays
                };

                if (guest.superGuest)
                {
                    ProcessReservationWithDiscount(guest, newReservation);
                }
                else
                {
                    _accommodationReservationService.Save(newReservation);

                    MessageBox.Show("Reservation successfully saved!");

                    Search(null);
                }
                OpenMyReservationWindow(newReservation);
            }
            else
            {
                MessageBox.Show("Please select a period before making a reservation.");
            }
        }

        private void ProcessReservationWithDiscount(User guest, AccommodationReservation newReservation)
        {
            if (guest.points >= 1)
            {
                guest.points -= 1;

                _accommodationReservationService.Update(guest);
                _accommodationReservationService.Save(newReservation);

                MessageBox.Show("Reservation successfully saved!");

                Search(null);
            }
            else
            {
                MessageBox.Show("You don't have enough bonus points for a discount, But reservation is still successfully saved!");
                _accommodationReservationService.Save(newReservation);

                Search(null);
            }
        }
        private void OpenMyReservationWindow(AccommodationReservation newReservation)
        {
            MyReservationsOverview myReservationsOverview = new MyReservationsOverview(newReservation);
            myReservationsOverview.Show();
            Application.Current.Windows.OfType<CholseDateForReservationOverview>().FirstOrDefault()?.Close();
            Application.Current.Windows.OfType<AnywhereOverview>().FirstOrDefault()?.Close();
        }

        private void FocusAccommodations(object parameter)
        {
            if (AvailablePeriods != null && AvailablePeriods.Any())
            {
                SelectedAvailablePeriod = AvailablePeriods.First();
                var mainWindow = Application.Current.MainWindow;
                if (mainWindow != null)
                {
                    var periodsListView = mainWindow.FindName("AvailableDatesListView") as IInputElement;
                    if (periodsListView != null)
                    {
                        Keyboard.Focus(periodsListView);
                    }
                }
            }
        }
        
        private void CloseWindow(object e)
        {
            Application.Current.Windows.OfType<ReservationOverview>().FirstOrDefault()?.Close();
        }
        private void OpenShortcut()
        {
            ShortcutOverview shortcutOverview = new ShortcutOverview();
            shortcutOverview.ShowDialog();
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


        public void OnReservationWindowClosed(object sender, EventArgs e)
        {
            ReservationClosed?.Invoke(this, EventArgs.Empty); ;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

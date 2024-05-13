using BookingApp.Model;
using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BookingApp.Service;
using BookingApp.Doamin.Repository;
using BookingApp.IRepository;

namespace BookingApp.WPF.ViewModel
{
    public class ReservationOverviewViewModel : INotifyPropertyChanged
    {
        private DateTime _startDate;
        private DateTime _endDate;
        private int _numGuests;
        private int _numDays;
        private int _userId;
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
                if(_startDate != value)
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
                if(_endDate != value)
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
                if(_numGuests != value)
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
                if(value != _numDays)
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
                if(value != _selectedAccommodation)
                {
                    _selectedAccommodation = value;
                    OnPropertyChanged(nameof(SelectedAccommodation));
                }
            }
        }
        public AvailablePeriodViewModel SelectedAvailablePeriod
        {
            get { return _selectedAvailablePeriod; }
            set
            {
                _selectedAvailablePeriod = value;
                OnPropertyChanged();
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
        public ICommand SearchCommand { get; set; }

        public ReservationOverviewViewModel()
        {

        }
        public ReservationOverviewViewModel(Accommodation selected, int userId)
        {
            SelectedAccommodation = selected;
            _userId = userId;
            _availablePeriods = new ObservableCollection<AvailablePeriodViewModel>();

            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();

            _accommodationReservationService = new AccommodationReservationService(_accommodationReservationRepository, _guestRatingRepository, _userRepository);

            StartDate = DateTime.Today;
            EndDate = DateTime.Today;

            MakeReservationCommand = new RelayCommand(MakeReservation);
            SearchCommand = new RelayCommand(Search);
        }

        private void Search(object obj)
        {
            List<AccommodationReservation> reservations = _accommodationReservationService.GetReservationsForAccommodation(SelectedAccommodation.id);
            List<(DateTime, DateTime)> availablePeriods = _accommodationReservationService.GetAvailablePeriods(StartDate, EndDate, NumGuests, NumDays, SelectedAccommodation, reservations);

            if (availablePeriods.Count == 0)
            {
                MessageBox.Show("No available dates for the selected criteria, here are other dates.");

                StartDate = StartDate.AddDays(-5);
                if(StartDate < DateTime.Today)
                {
                    StartDate = DateTime.Today;
                }
                EndDate = EndDate.AddDays(5);
                availablePeriods = _accommodationReservationService.GetAvailablePeriods(StartDate, EndDate, NumGuests, NumDays, SelectedAccommodation, reservations);


            }

            AddAvailable(NumGuests, NumDays, availablePeriods);
        }
        private void AddAvailable(int numGuests, int numDays, List<(DateTime, DateTime)> availablePeriods)
        {
            if (!(_selectedAccommodation.maxGuests < numGuests || _selectedAccommodation.minReservationDays > numDays))
            {
                AvailablePeriods.Clear();
                foreach (var period in availablePeriods)
                {
                    DateTime endDateOfPeriod = period.Item1.AddDays(numDays);
                    AvailablePeriods.Add(new AvailablePeriodViewModel { CheckIn = period.Item1.ToShortDateString(), CheckOut = period.Item2.ToShortDateString() });
                }
            }
            else
            {
                AvailablePeriods.Clear();
                MessageBox.Show("Max number of guests is: " + _selectedAccommodation.maxGuests + " Min reservation days is: " + _selectedAccommodation.minReservationDays);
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
            }
        }

        public void OnReservationWindowClosed(object sender, EventArgs e)
        {
            ReservationClosed?.Invoke(this, EventArgs.Empty);;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

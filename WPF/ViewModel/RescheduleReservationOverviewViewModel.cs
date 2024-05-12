using BookingApp.Model;
using BookingApp.Model.Enums;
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
    public class RescheduleReservationOverviewViewModel : INotifyPropertyChanged
    {
        public AccommodationReservation selectedReservation;
        private DateTime _startDate;
        private DateTime _endDate;
        private ObservableCollection<AvailablePeriodViewModel> _availablePeriods { get; set; }  
        private AvailablePeriodViewModel _selectedAvailablePeriod;

        private readonly IAccommodationReservationRepository _reservationRepository;
        private readonly IRescheduleReservationsRepository _rescheduleReservationsRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository;

        private readonly AccommodationReservationService _service;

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
        public AccommodationReservation SelectedReservation
        {
            get { return selectedReservation; }
            set
            {
                selectedReservation = value;
                OnPropertyChanged();
            }
        }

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

        public ICommand RescheduleReservationCommand { get; set; }
        public ICommand SearchCommand { get; set; }

        public RescheduleReservationOverviewViewModel(AccommodationReservation selected)
        {
            SelectedReservation = selected;
            _reservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _rescheduleReservationsRepository = Injector.CreateInstance<IRescheduleReservationsRepository>();
            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();

            _availablePeriods = new ObservableCollection<AvailablePeriodViewModel>();

            _service = new AccommodationReservationService(_reservationRepository, _guestRatingRepository, _userRepository);

            StartDate = DateTime.Today;
            EndDate = DateTime.Today;

            SearchCommand = new RelayCommand(ShowAvailable);
            RescheduleReservationCommand = new RelayCommand(RescheduleReservation);
        }

        private void RescheduleReservation(object obj)
        {
            if (SelectedAvailablePeriod != null)
            {
                DateTime checkIn = DateTime.Parse(SelectedAvailablePeriod.CheckIn);
                DateTime checkOut = DateTime.Parse(SelectedAvailablePeriod.CheckOut);

                RescheduleReservations rescheduleReservations = new RescheduleReservations()
                {
                    Id = 0,
                    Reservation = SelectedReservation,
                    Status = StatusOfReschedule.PENDING,
                    NewCheckIn = checkIn,
                    NewCheckOut = checkOut,
                    Owner = SelectedReservation.accommodation.owner
                };

                _rescheduleReservationsRepository.Save(rescheduleReservations);

                MessageBox.Show("Reschedule successfully sent!");

            }
            else
            {
                MessageBox.Show("Please select a period before making a reservation.");
            }
        }

        private void ShowAvailable(object obj)
        {
            List<AccommodationReservation> reservations = _reservationRepository.GetReservationsForAccommodation(SelectedReservation.accommodation.id);
            reservations = reservations.Where(reservation => reservation.id != SelectedReservation.id).ToList();
            List<(DateTime, DateTime)> availablePeriods = _service.GetAvailablePeriods(StartDate, EndDate, SelectedReservation.numGuests, SelectedReservation.reservationDays, SelectedReservation.accommodation, reservations);

            if (availablePeriods.Count == 0)
            {
                MessageBox.Show("No available dates for the selected criteria, here are other dates.");
                
                StartDate = StartDate.AddDays(-5);
                if (StartDate < DateTime.Today)
                {
                    StartDate = DateTime.Today;
                }
                EndDate =  EndDate.AddDays(5);
                availablePeriods = _service.GetAvailablePeriods(StartDate, EndDate, SelectedReservation.numGuests, SelectedReservation.reservationDays, SelectedReservation.accommodation, reservations);


            }

            AddAvailable(SelectedReservation.reservationDays, availablePeriods);
        }

        private void AddAvailable(int numDays, List<(DateTime, DateTime)> availablePeriods)
        {
            AvailablePeriods.Clear();
            foreach (var period in availablePeriods)
            {
                DateTime endDateOfPeriod = period.Item1.AddDays(numDays);
                AvailablePeriods.Add(new AvailablePeriodViewModel { CheckIn = period.Item1.ToShortDateString(), CheckOut = period.Item2.ToShortDateString() });
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookingApp.Model;
using BookingApp.Model.Enums;
using BookingApp.Repository;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for RescheduleReservationOverview.xaml
    /// </summary>
    public partial class RescheduleReservationOverview : Window
    {
        public AccommodationReservation SelectedReservation;
        private readonly AccommodationReservationRepository _reservationRepository;
        private readonly RescheduleReservationsRepository _rescheduleReservations;
        public RescheduleReservationOverview(AccommodationReservation selected)
        {
            InitializeComponent();
            this.DataContext = this;
            SelectedReservation = selected;
            _reservationRepository = new AccommodationReservationRepository();
            _rescheduleReservations = new RescheduleReservationsRepository();

        }

        private void ShowAvailable_Click(object sender, RoutedEventArgs e)
        {
            if (DateTime.TryParse(dpStartDate.Text, out DateTime startDate) &&
                DateTime.TryParse(dpEndDate.Text, out DateTime endDate))
            {
                ShowAvailable(startDate, endDate, SelectedReservation.numGuests, SelectedReservation.reservationDays);
            }
            else
            {
                MessageBox.Show("Invalid input. Please enter valid dates, number of guests, and number of days.");
            }
        }
        private void ShowAvailable(DateTime startDate, DateTime endDate, int numGuests, int numDays)
        {
            List<AccommodationReservation> reservations = _reservationRepository.GetReservationsForAccommodation(SelectedReservation.accommodation.id);
            reservations = reservations.Where(reservation => reservation.id != SelectedReservation.id).ToList();
            List<(DateTime, DateTime)> availablePeriods = GetAvailablePeriods(startDate, endDate, numGuests, numDays, SelectedReservation.accommodation, reservations);

            AddAvailable(numDays, availablePeriods);

            if (availablePeriods.Count == 0)
            {
                MessageBox.Show("No available dates for the selected criteria, here are other dates.");
                ShowAvailable(startDate.AddDays(-5), endDate.AddDays(5), numGuests, numDays);
            }
        }
        private List<(DateTime, DateTime)> GetAvailablePeriods(DateTime startDate, DateTime endDate, int numGuests, int numDays, Accommodation selectedAccommodation, List<AccommodationReservation> reservations)
        {
            List<(DateTime, DateTime)> availablePeriods = new List<(DateTime, DateTime)>();

            DateTime today = DateTime.Today;
            if (today.Date > startDate.Date)
            {
                startDate = today;
            }

            FindAvailablePeriods(startDate, endDate, numDays, selectedAccommodation, reservations, availablePeriods);

            return availablePeriods;
        }

        private static void FindAvailablePeriods(DateTime startDate, DateTime endDate, int numDays,
            Accommodation selectedAccommodation, List<AccommodationReservation> reservations, List<(DateTime, DateTime)> availablePeriods)
        {
            for (DateTime start = startDate; start <= endDate.AddDays(-numDays + 1); start = start.AddDays(1))
            {
                DateTime end = start.AddDays(numDays);
                bool isAvailable = reservations.All(reservation => !IsAvailable(selectedAccommodation, reservation, start, end));

                if (isAvailable)
                {
                    availablePeriods.Add((start, end));
                }
            }
        }

        private static bool IsAvailable(Accommodation selectedAccommodation, AccommodationReservation reservation, DateTime start, DateTime end)
        {
            return reservation.accommodation.id == selectedAccommodation.id &&
                   ((start >= reservation.checkIn && start < reservation.checkOut) ||
                    (end > reservation.checkIn && end <= reservation.checkOut) ||
                    (start <= reservation.checkIn && end >= reservation.checkOut));
        }


        private void AddAvailable(int numDays, List<(DateTime, DateTime)> availablePeriods)
        {
            AvailableDatesListView.Items.Clear();
            foreach (var period in availablePeriods)
            {
                DateTime endDateOfPeriod = period.Item1.AddDays(numDays);
                AvailableDatesListView.Items.Add(new { checkIn = period.Item1.ToShortDateString(), checkOut = period.Item2.ToShortDateString() });
            }

        }

        private void Confirme(object sender, RoutedEventArgs e)
        {
            if (AvailableDatesListView.SelectedItem != null)
            {
                var selectedPeriod = (dynamic)AvailableDatesListView.SelectedItem;
                DateTime checkIn = DateTime.Parse(selectedPeriod.checkIn);
                DateTime checkOut = DateTime.Parse(selectedPeriod.checkOut);

                RescheduleReservations rescheduleReservations = new RescheduleReservations()
                {
                    Id = 0,
                    Reservation = SelectedReservation,
                    Status = StatusOfReschedule.PENDING,
                    NewCheckIn = checkIn,
                    NewCheckOut = checkOut,
                    Owner = SelectedReservation.accommodation.owner
                };

                _rescheduleReservations.Save(rescheduleReservations);

                MessageBox.Show("Reschedule successfully sent!");
                
                ShowAvailable(DateTime.Parse(dpStartDate.Text), DateTime.Parse(dpEndDate.Text), SelectedReservation.numGuests, SelectedReservation.reservationDays);
            }
            else
            {
                MessageBox.Show("Please select a period before making a reservation.");
            }
        }
    }
}

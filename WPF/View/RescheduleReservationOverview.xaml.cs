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
using BookingApp.Domain.Model;
using BookingApp.Domain.Model.Enums;
using BookingApp.Repository;
using BookingApp.WPF.ViewModels;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for RescheduleReservationOverview.xaml
    /// </summary>


    /*public partial class RescheduleReservationOverview : Window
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

            List<(DateTime, DateTime)> availablePeriods = _reservationRepository.GetAvailablePeriods(startDate, endDate, numGuests, numDays, SelectedReservation.accommodation, reservations);

            AddAvailable(numDays, availablePeriods);

            if (availablePeriods.Count == 0)
            {
                MessageBox.Show("No available dates for the selected criteria, here are other dates.");
                ShowAvailable(startDate.AddDays(-5), endDate.AddDays(5), numGuests, numDays);
            }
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
    }*/

    public partial class RescheduleReservationOverview : Window
    {
        private readonly RescheduleReservationOverviewViewModel _viewModel;

        public RescheduleReservationOverview(AccommodationReservation selected)
        {
            InitializeComponent();
            _viewModel = new RescheduleReservationOverviewViewModel(selected);
            DataContext = _viewModel;
        }
    }
}

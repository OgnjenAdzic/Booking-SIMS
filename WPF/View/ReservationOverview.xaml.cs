using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.WPF.View;
using BookingApp.WPF.ViewModels;

namespace BookingApp.WPF.View
{
    public partial class ReservationOverview : Window
    {
        /* private readonly AccommodationReservationRepository _reservationRepository;
         private Accommodation _selectedAccommodation;


         public ReservationOverview(Accommodation selectedAccommodation)
         {
             InitializeComponent();
             _reservationRepository = new AccommodationReservationRepository();
             _selectedAccommodation = selectedAccommodation;
         }






         private void ShowAvailable_Click(object sender, RoutedEventArgs e)
         {
             if (DateTime.TryParse(dpStartDate.Text, out DateTime startDate) &&
                 DateTime.TryParse(dpEndDate.Text, out DateTime endDate) &&
                 int.TryParse(NumberOfGuestsTextBox.Text, out int numGuests) &&
                 int.TryParse(NumberOfDaysTextBox.Text, out int numDays))
             {
                 ShowAvailable(startDate, endDate, numGuests, numDays);
             }
             else
             {
                 MessageBox.Show("Invalid input. Please enter valid dates, number of guests, and number of days.");
             }
         }

         private void ShowAvailable(DateTime startDate, DateTime endDate, int numGuests, int numDays)
         {
             List<AccommodationReservation> reservations = _reservationRepository.GetReservationsForAccommodation(_selectedAccommodation.id);

             List<(DateTime, DateTime)> availablePeriods = GetAvailablePeriods(startDate, endDate, numGuests, numDays, _selectedAccommodation, reservations);

             AddAvailable(numGuests, numDays, availablePeriods);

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


         private void AddAvailable(int numGuests, int numDays, List<(DateTime, DateTime)> availablePeriods)
         {
             if (!(_selectedAccommodation.maxGuests < numGuests || _selectedAccommodation.minReservationDays > numDays))
             {
                 AvailableDatesListView.Items.Clear();
                 foreach (var period in availablePeriods)
                 {
                     DateTime endDateOfPeriod = period.Item1.AddDays(numDays);
                     AvailableDatesListView.Items.Add(new { checkIn = period.Item1.ToShortDateString(), checkOut = period.Item2.ToShortDateString() });
                 }

             }
             else
             {
                 AvailableDatesListView.Items.Clear();
                 MessageBox.Show("Max number of guests is: " + _selectedAccommodation.maxGuests + " Min reservation days is: " + _selectedAccommodation.minReservationDays);
             }
         }


         private void MakeReservation(object sender, RoutedEventArgs e)
         {
             if (AvailableDatesListView.SelectedItem != null)
             {
                 var selectedPeriod = (dynamic)AvailableDatesListView.SelectedItem;
                 DateTime checkIn = DateTime.Parse(selectedPeriod.checkIn);
                 DateTime checkOut = DateTime.Parse(selectedPeriod.checkOut);

                 AccommodationReservation newReservation = new AccommodationReservation()
                 {
                     user = SignInForm.LoggedUser,
                     id = 0,
                     accommodation = _selectedAccommodation,
                     checkIn = checkIn,
                     checkOut = checkOut,
                     numGuests = int.Parse(NumberOfGuestsTextBox.Text),
                     reservationDays = int.Parse(NumberOfDaysTextBox.Text)
                 };

                 _reservationRepository.Save(newReservation);

                 MessageBox.Show("Reservation successfully saved!");

                 ShowAvailable(DateTime.Parse(dpStartDate.Text), DateTime.Parse(dpEndDate.Text), int.Parse(NumberOfGuestsTextBox.Text), int.Parse(NumberOfDaysTextBox.Text));
             }
             else
             {
                 MessageBox.Show("Please select a period before making a reservation.");
             }
         }
        */

        public ReservationOverview(Accommodation selectedAccommodation)
        {
            InitializeComponent();
            this.DataContext = new ReservationOverviewViewModel(selectedAccommodation);
        }
    }
}
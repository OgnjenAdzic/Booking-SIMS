using System;
using System.Collections.Generic;
using System.Windows;
using BookingApp.Model;
using BookingApp.Repository;

namespace BookingApp.View
{
    public partial class ReservationOverview : Window
    {
        private readonly AccommodationReservationRepository _reservationRepository;
        private Accommodation _selectedAccommodation;

        public ReservationOverview(Accommodation selectedAccommodation)
        {
            InitializeComponent();
            _reservationRepository = new AccommodationReservationRepository();
            _selectedAccommodation = selectedAccommodation;
        }

        
        private List<(DateTime, DateTime)> GetAvailablePeriods(DateTime startDate, DateTime endDate, int numGuests, int numDays, Accommodation selectedAccommodation, List<AccommodationReservation> reservations)
        {
            List<(DateTime, DateTime)> availablePeriods = new List<(DateTime, DateTime)>();

            DateTime today = DateTime.Today;
            if (today.Date > startDate.Date)
            {
                startDate = today;
            }

            // Provjera opsega datuma za zadani broj dana
            for (DateTime start = startDate; start <= endDate.AddDays(-numDays + 1); start = start.AddDays(1))
            {
                DateTime end = start.AddDays(numDays);
                bool isAvailable = true;

                // Provjera svake rezervacije da li se poklapa s trenutnim opsegom datuma
                foreach (var reservation in reservations)
                {
                    if (reservation.accommodation.id == selectedAccommodation.id &&
                        ((start >= reservation.checkIn && start < reservation.checkOut) ||
                         (end > reservation.checkIn && end <= reservation.checkOut) ||
                         (start <= reservation.checkIn && end >= reservation.checkOut)))
                    {
                        isAvailable = false;
                        break;
                    }
                }

                // Ako je opseg datuma dostupan, dodajemo ga u listu dostupnih perioda
                if (isAvailable)
                {
                    availablePeriods.Add((start, end));
                }
            }

            return availablePeriods;
        }



        private void ShowAvailable_Click(object sender, RoutedEventArgs e)
        {
            if (DateTime.TryParse(dpStartDate.Text, out DateTime startDate) &&
                DateTime.TryParse(dpEndDate.Text, out DateTime endDate) &&
                int.TryParse(NumberOfGuestsTextBox.Text, out int numGuests) &&
                int.TryParse(NumberOfDaysTextBox.Text, out int numDays))
            {
                // Poziv metode za prikaz dostupnih termina
                ShowAvailable(startDate, endDate, numGuests, numDays);
            }
            else
            {
                MessageBox.Show("Invalid input. Please enter valid dates, number of guests, and number of days.");
            }
        }

        private void ShowAvailable(DateTime startDate, DateTime endDate, int numGuests, int numDays)
        {
            // Pozivamo metodu GetReservationsForAccommodation kako bismo dobili sve rezervacije za odabrani smještaj
            List<AccommodationReservation> reservations = _reservationRepository.GetReservationsForAccommodation(_selectedAccommodation.id);

            // Pozivamo metodu GetAvailablePeriods kako bismo dobili dostupne periode za rezervaciju
            List<(DateTime, DateTime)> availablePeriods = GetAvailablePeriods(startDate, endDate, numGuests, numDays, _selectedAccommodation, reservations);

            if (!(_selectedAccommodation.maxGuests < numGuests || _selectedAccommodation.minReservationDays > numDays))
            {
                // Prikažemo dostupne periode u ListView kontrolu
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
            

            // Ako nema dostupnih perioda, prikažemo poruku korisniku
            if (availablePeriods.Count == 0)
            {
                MessageBox.Show("No available dates for the selected criteria, here are other dates.");
                ShowAvailable(startDate.AddDays(-5), endDate.AddDays(5), numGuests, numDays);
            }
        }



    }
}
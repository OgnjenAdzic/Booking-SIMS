using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BookingApp.WPF.ViewModel
{
    public class OwnerHomePageViewModel
    {
        public OwnerHomePageViewModel()
        {
         
        }

        private void Create_Accommodation_Click(object sender, RoutedEventArgs e)
        {
            AccommodationForm accommodationForm = new AccommodationForm();
            accommodationForm.ShowDialog();
        }

        private void Reservations_For_Rating(object sender, RoutedEventArgs e)
        {
            ReservationsForRatingOverview reservationsForRatingOverview = new ReservationsForRatingOverview();
            reservationsForRatingOverview.Show();
            // Close();
        }

        private void Reservations_For_Rescheduling(object sender, RoutedEventArgs e)
        {
            ReschaduleReservationsForm reschaduleReservationsForm = new ReschaduleReservationsForm();
            reschaduleReservationsForm.Show();

        }

        private void All_Reservations(object sender, RoutedEventArgs e)
        {
            OwnerReservationsOverview overview = new OwnerReservationsOverview();
            overview.Show();

        }
        private void Rated_Reservations(object sender, RoutedEventArgs e)
        {
            OwnerAccommodationRatingOverview overview = new OwnerAccommodationRatingOverview();
            overview.Show();
        }
        private void My_Profile(object sender, RoutedEventArgs e)
        {
            OwnerProfile profile = new OwnerProfile();
            profile.Show();
        }
    }
}

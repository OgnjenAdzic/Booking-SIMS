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

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for OwnerHomePage.xaml
    /// </summary>
    public partial class OwnerHomePage : Window
    {
        public OwnerHomePage()
        {
            InitializeComponent();
            this.DataContext = this;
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

        private void Reservations_For_Rescheduling(object sender, RoutedEventArgs e) {
            ReschaduleReservationsForm reschaduleReservationsForm = new ReschaduleReservationsForm();
            reschaduleReservationsForm.Show();

        }
        
        private void All_Reservations(object sender, RoutedEventArgs e)
        {
            OwnerReservationsOverview overview = new OwnerReservationsOverview();
            overview.Show();

        }
        private void Rated_Reservations(object sender, RoutedEventArgs e) { 
            OwnerAccommodationRatingOverview overview =new OwnerAccommodationRatingOverview();
            overview.Show();
        }
        private void My_Profile(object sender, RoutedEventArgs e)
        {
            OwnerProfile profile = new OwnerProfile();
            profile.Show();
        }

    }
}

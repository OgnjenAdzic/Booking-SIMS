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
        public RelayCommand CreateAccommodationCommand { get; set; }
        public RelayCommand ReservationsForRatingCommand { get; set; }
        public RelayCommand ReservationsForReschedulingCommand { get; set; }
        public RelayCommand AllReservationsCommand { get; set; }
        public RelayCommand RatedReservationsCommand { get; set; }
        public RelayCommand MyProfileCommand { get; set; }
        public RelayCommand MyAccommodationsCommand { get; set; }
        public OwnerHomePageViewModel()
        {
            CreateAccommodationCommand = new RelayCommand(Create_Accommodation_Click);
            ReservationsForRatingCommand =new RelayCommand(Reservations_For_Rating);
            ReservationsForReschedulingCommand = new RelayCommand(Reservations_For_Rescheduling);
            AllReservationsCommand = new RelayCommand(All_Reservations);
            RatedReservationsCommand = new RelayCommand(Rated_Reservations);
            MyProfileCommand = new RelayCommand(My_Profile);
            MyAccommodationsCommand = new RelayCommand(My_Accommodations);
        }

        private void Create_Accommodation_Click(object sender)
        {
            AccommodationForm accommodationForm = new AccommodationForm();
            accommodationForm.ShowDialog();
        }
        private void My_Accommodations(object sender)
        {
            AllAccommodationsView accommodationForm = new AllAccommodationsView();
            accommodationForm.ShowDialog();
        }
        private void Reservations_For_Rating(object sender)
        {
            ReservationsForRatingOverview reservationsForRatingOverview = new ReservationsForRatingOverview();
            reservationsForRatingOverview.Show();
            // Close();
        }

        private void Reservations_For_Rescheduling(object sender)
        {
            ReschaduleReservationsForm reschaduleReservationsForm = new ReschaduleReservationsForm();
            reschaduleReservationsForm.Show();

        }

        private void All_Reservations(object sender)
        {
            OwnerReservationsOverview overview = new OwnerReservationsOverview();
            overview.Show();

        }
        private void Rated_Reservations(object sender)
        {
            OwnerAccommodationRatingOverview overview = new OwnerAccommodationRatingOverview();
            overview.Show();
        }
        private void My_Profile(object sender)
        {
            OwnerProfile profile = new OwnerProfile();
            profile.Show();
        }
    }
}

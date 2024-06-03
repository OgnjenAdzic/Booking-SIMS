using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BookingApp.Utility;
using System.Windows.Navigation;

namespace BookingApp.WPF.ViewModel
{
    public class OwnerHomePageViewModel : BindableBase
    {
        private bool isMenuOpened;

        public bool IsMenuOpened
        {
            get { return isMenuOpened; }
            set
            {
                isMenuOpened = value;
                OnPropertyChanged();
            }
        }
       

        public RelayCommand CreateAccommodationCommand { get; set; }
        public RelayCommand ReservationsForRatingCommand { get; set; }
        public RelayCommand ReservationsForReschedulingCommand { get; set; }
        public RelayCommand AllReservationsCommand { get; set; }
        public RelayCommand RatedReservationsCommand { get; set; }
        public RelayCommand MyProfileCommand { get; set; }
        public RelayCommand MyAccommodationsCommand { get; set; }
        public RelayCommand OpenMenuCommand { get; set; }
        public RelayCommand RenovateCommand { get; set; }
        public NavigationService NavService { get; set; }
        public OwnerHomePageViewModel(NavigationService navService)
        {
            CreateAccommodationCommand = new RelayCommand(Create_Accommodation_Click);
            ReservationsForRatingCommand = new RelayCommand(Reservations_For_Rating);
            ReservationsForReschedulingCommand = new RelayCommand(Reservations_For_Rescheduling);
            AllReservationsCommand = new RelayCommand(All_Reservations);
            RatedReservationsCommand = new RelayCommand(Rated_Reservations);
            MyProfileCommand = new RelayCommand(My_Profile);
            MyAccommodationsCommand = new RelayCommand(My_Accommodations);
            OpenMenuCommand = new RelayCommand(OpenMenu_Action);
            RenovateCommand = new RelayCommand(Renovate_Command);
            NavService = navService;
            //IsMenuOpened = true;
            IsMenuOpened = false;
        }
        
        private void Create_Accommodation_Click(object sender)
        {
            AccommodationForm accommodationForm = new AccommodationForm();
            accommodationForm.ShowDialog();
        }
        private void My_Accommodations(object sender)
        {
            MyAccommodationsView myAccommodationsView = new MyAccommodationsView();
            this.NavService.Navigate(myAccommodationsView);

        }
        

        private void OpenMenu_Action(object sender)
        {
            IsMenuOpened = !IsMenuOpened;
           
        }

        
        private void Reservations_For_Rating(object sender)
        {
            ReservationsForRatingOverview reservationsForRatingOverview = new ReservationsForRatingOverview();
            reservationsForRatingOverview.Show();
        }

        private void Reservations_For_Rescheduling(object sender)
        {
            this.NavService.Navigate(
               new Uri("WPF/View/OwnerRescheduleReservationsView.xaml", UriKind.Relative));

        }

        private void All_Reservations(object sender)
        {
            
            this.NavService.Navigate(
                new Uri("WPF/View/MyReservationsView.xaml", UriKind.Relative));

        }
        
        private void Rated_Reservations(object sender)
        {
            OwnerAccommodationRatingOverview overview = new OwnerAccommodationRatingOverview();
            overview.Show();
        }
        private void My_Profile(object sender)
        {
            this.NavService.Navigate(
                new Uri("WPF/View/OwnerProfile.xaml", UriKind.Relative));
        }
        private void Renovate_Command(object sender)
        {
            this.NavService.Navigate(
                new Uri("WPF/View/OwnerRenovationsView.xaml", UriKind.Relative));
        }
    }
}

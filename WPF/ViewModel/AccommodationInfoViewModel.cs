using BookingApp.Model;
using BookingApp.Service;
using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;
using System.Windows;
using System.Reflection.Metadata;
using BookingApp.IRepository;

namespace BookingApp.WPF.ViewModel
{
    public class AccommodationInfoViewModel
    {
        public ObservableCollection<Accommodation> Accommodations { get; set; }

        private AccommodationService _accommodationService;
        public RelayCommand RenovateClickCommand { get; set; }
        public RelayCommand ViewRenovationsClickCommand { get; set; }
        public RelayCommand StatisticsCommand { get; set; }
        public NavigationService NavService { get; set; }
        public Accommodation SelectedAccommodation { get; set; }
        public RelayCommand Button_Command { get; set; }
        private ILocationRepository _locationRepository;
        private IAccommodationRepository _accommodationRepository;


        public AccommodationInfoViewModel(NavigationService navigation, Accommodation accommodation)
        {
            _locationRepository = Injector.CreateInstance<ILocationRepository>();
            _accommodationRepository = Injector.CreateInstance<IAccommodationRepository>();
            _accommodationService = new AccommodationService(_accommodationRepository, _locationRepository);
            RenovateClickCommand = new RelayCommand(Renovate_Click);
            SelectedAccommodation = accommodation;
            int loggedId = SignInForm.LoggedUser.Id;
            Accommodations = new ObservableCollection<Accommodation>(_accommodationService.GetAllByOwnerId(loggedId));
            NavService = navigation;
            ViewRenovationsClickCommand = new RelayCommand(ViewRenovations_Click);
            Button_Command = new RelayCommand(Button_Click);
            StatisticsCommand = new RelayCommand(Statistics_Click);
        }

        private void Button_Click(object obj)
        {
           
           this.NavService.Navigate( new Uri("WPF/View/AccommodationInfoView.xaml", UriKind.Relative));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void Renovate_Click(object sender)
        {
            if (SelectedAccommodation == null)
            {
                MessageBox.Show("You have to select accommodation");
                return;
            }
            CreateRenovationsView createRenovationView = new CreateRenovationsView(SelectedAccommodation);
            this.NavService.Navigate(createRenovationView);
        }
        private void ViewRenovations_Click(object sender)
        {
            if (SelectedAccommodation == null)
            {
                MessageBox.Show("You have to select accommodation");
                return;
            }
            OwnerRenovationsView ownerRenovationsView = new OwnerRenovationsView(SelectedAccommodation);
            this.NavService.Navigate(ownerRenovationsView);
        }

        private void Statistics_Click(object sender)
        {
            if (SelectedAccommodation == null)
            {
                MessageBox.Show("You have to select accommodation");
                return;
            }
            AccommodationSatisticsView accommodationStatisticsView = new AccommodationSatisticsView(NavService, SelectedAccommodation);
            this.NavService.Navigate(accommodationStatisticsView);
        }
    }
}

using BookingApp.Doamin.Repository;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.WPF.View;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.IRepository;

namespace BookingApp.WPF.ViewModel
{
    public class AllAccommodationViewModel : INotifyPropertyChanged
    {

        public ObservableCollection<Accommodation> Accommodations { get; set; }
        
        private AccommodationService _accommodationService;
        public RelayCommand RenovateClickCommand { get; set; }
        public RelayCommand ViewRenovationsClickCommand { get; set; }

        public Accommodation SelectedAccommodation { get; set; }
        private ILocationRepository _locationRepository;
        private IAccommodationRepository _accommodationRepository;
       
        public AllAccommodationViewModel()
        {
            _locationRepository = Injector.CreateInstance<ILocationRepository>();
            _accommodationRepository = Injector.CreateInstance<IAccommodationRepository>();
            _accommodationService = new AccommodationService(_accommodationRepository, _locationRepository);
            RenovateClickCommand = new RelayCommand(Renovate_Click);
            ViewRenovationsClickCommand = new RelayCommand(ViewRenovations_Click);
            int loggedId = SignInForm.LoggedUser.Id;
            Accommodations = new ObservableCollection<Accommodation>(_accommodationService.GetAllByOwnerId(loggedId));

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
                //TODO: messagebox morate selektovati accommodation
                return;
            }
           
        }
        private void ViewRenovations_Click(object sender)
        {
            if(SelectedAccommodation == null)
            {
                //TODO: messagebox morate selektovati accommodation
                return;
            }
            OwnerRenovationsView rescheduled = new OwnerRenovationsView(SelectedAccommodation);
            rescheduled.Show();
        }
    }
}


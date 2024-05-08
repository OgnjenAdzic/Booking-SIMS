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
using System.Windows.Navigation;

namespace BookingApp.WPF.ViewModel
{
    public class AllAccommodationViewModel
    {

        public ObservableCollection<Accommodation> Accommodations { get; set; }
        
        private AccommodationService _accommodationService;


        public Accommodation SelectedAccommodation { get; set; }
        private ILocationRepository _locationRepository;
        private IAccommodationRepository _accommodationRepository;
       
        public AllAccommodationViewModel()
        {
            _locationRepository = Injector.CreateInstance<ILocationRepository>();
            _accommodationRepository = Injector.CreateInstance<IAccommodationRepository>();
            _accommodationService = new AccommodationService(_accommodationRepository, _locationRepository);
            int loggedId = SignInForm.LoggedUser.Id;
            Accommodations = new ObservableCollection<Accommodation>(_accommodationService.GetAllByOwnerId(loggedId));
        }


    }
}


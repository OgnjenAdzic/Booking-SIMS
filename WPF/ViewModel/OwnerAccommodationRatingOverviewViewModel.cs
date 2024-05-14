using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.WPF.ViewModel
{
    public class OwnerAccommodationRatingOverviewViewModel
    {

        private OwnerAccommodationRatingService _ownerAccommodationRatingService;

        public ObservableCollection<OwnerAccommodationRating> OwnerAccommodationRatings { get; set; }

        public OwnerAccommodationRatingOverviewViewModel()
        {

            _ownerAccommodationRatingService = new OwnerAccommodationRatingService(Injector.CreateInstance<IOwnerAccommodationRatingRepository>(), Injector.CreateInstance<IAccommodationReservationRepository>(), Injector.CreateInstance<IGuestRatingRepository>(), Injector.CreateInstance<IUserRepository>());

            int loggedId = SignInForm.LoggedUser.Id;
            OwnerAccommodationRatings = new ObservableCollection<OwnerAccommodationRating>(_ownerAccommodationRatingService.GetAllByOwnerId(loggedId));
        }
    }
}

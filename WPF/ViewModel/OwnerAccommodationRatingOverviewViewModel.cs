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
        private IOwnerAccommodationRatingRepository _ownerAccommodationRatingRepositroy;
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository;

        private OwnerAccommodationRatingService _ownerAccommodationRatingService;

        public ObservableCollection<OwnerAccommodationRating> OwnerAccommodationRatings { get; set; }

        public OwnerAccommodationRatingOverviewViewModel()
        {
            _ownerAccommodationRatingRepositroy = Injector.CreateInstance<IOwnerAccommodationRatingRepository>();
            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();

            _ownerAccommodationRatingService = new OwnerAccommodationRatingService(_ownerAccommodationRatingRepositroy, _accommodationReservationRepository, _guestRatingRepository, _userRepository);

            int loggedId = SignInForm.LoggedUser.Id;
            OwnerAccommodationRatings = new ObservableCollection<OwnerAccommodationRating>(_ownerAccommodationRatingService.GetAllByOwnerId(loggedId));
        }
    }
}

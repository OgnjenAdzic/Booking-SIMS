using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Doamin.Repository;
using BookingApp.Domain.Repository;
using BookingApp.Service;

namespace BookingApp.IRepository
{
    public class Injector
    {
        private static Dictionary<Type, object> _implementations = new Dictionary<Type, object>
        {
            { typeof(IAccommodationRepository), new AccommodationRepository() },
            { typeof(IAccommodationReservationRepository), new AccommodationReservationRepository()},
            { typeof(ICommentRepository), new CommentRepository()},
            { typeof(IGuestRatingRepository), new GuestRatingRepository()},
            { typeof(ILocationRepository), new LocationRepository()},
            { typeof(IOwnerAccommodationRatingRepository), new OwnerAccommodationRatingRepositroy()},
            { typeof(IRescheduleReservationsRepository), new RescheduleReservationsRepository()},
            { typeof(IUserRepository), new UserRepository()},
            { typeof(IRenovationReository), new RenovationRepository()},
            
            // Add more implementations here
        };

        public static T CreateInstance<T>()
        {
            Type type = typeof(T);

            if (_implementations.ContainsKey(type))
            {
                return (T)_implementations[type];
            }

            throw new ArgumentException($"No implementation found for type {type}");
        }
    }
}

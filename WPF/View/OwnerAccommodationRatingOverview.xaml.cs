using BookingApp.Domain.Model;
using BookingApp.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    /// Interaction logic for OwnerAccommodationRatingOverview.xaml
    /// </summary>
    public partial class OwnerAccommodationRatingOverview : Window
    {
       

        private OwnerAccommodationRatingService _ownerAccommodationRatingService;

        public ObservableCollection<OwnerAccommodationRating> OwnerAccommodationRatings { get; set; }

        public OwnerAccommodationRatingOverview()
        {
            InitializeComponent();
            this.DataContext = this;
            _ownerAccommodationRatingService = new OwnerAccommodationRatingService();
            int loggedId = SignInForm.LoggedUser.Id;
            OwnerAccommodationRatings = new ObservableCollection<OwnerAccommodationRating>(_ownerAccommodationRatingService.GetAllByOwnerId(loggedId));
        }

       
    }
}

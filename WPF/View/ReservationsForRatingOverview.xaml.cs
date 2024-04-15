using BookingApp.Model;
using BookingApp.Service;
using BookingApp.WPF.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for ReservationsForRatingOverview.xaml
    /// </summary>
    public partial class ReservationsForRatingOverview : Window
    {
        public ReservationsForRatingOverview()
        {
            InitializeComponent();
            this.DataContext = new ReservationsForRatingOverviewViewModel();

        }

       

        
    }
}

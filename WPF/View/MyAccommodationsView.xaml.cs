using BookingApp.Model;
using BookingApp.WPF.ViewModel;
using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for MyAccommodationsView.xaml
    /// </summary>
    public partial class MyAccommodationsView : Page
    {
        public MyAccommodationsView()
        {
            InitializeComponent();
            DataContext = new AllAccommodationViewModel();

           
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var clickedItem = (sender as Button)?.DataContext;
            if (clickedItem == null)
            {
                return;
            }
            AccommodationInfoView accommodationInfoView = new AccommodationInfoView(this.NavigationService, (Accommodation)clickedItem);
            this.NavigationService.Navigate(accommodationInfoView);
        }
    }
}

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
    /// Interaction logic for CreateRenovationsView.xaml
    /// </summary>
    public partial class CreateRenovationsView : Page
    {
        public CreateRenovationsView(Accommodation accommodation)
        {
            InitializeComponent();
            this.DataContext = new CreateRenovationViewModel(accommodation);
        }
    }
}

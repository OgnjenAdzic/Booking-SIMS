using BookingApp.Model;
using BookingApp.Model.Enums;
using BookingApp.Service;
using BookingApp.WPF.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Interaction logic for ReschaduleReservationsForm.xaml
    /// </summary>

    public partial class ReschaduleReservationsForm : Window
    {
     
    public ReschaduleReservationsForm()
        {
            InitializeComponent();
            this.DataContext = new RescheduleReservationsFormViewModel();       
        }

    }
}

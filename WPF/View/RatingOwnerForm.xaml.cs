using BookingApp.Domain.Model;
using BookingApp.Service;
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
using BookingApp.Repository;
using BookingApp.WPF.ViewModels;
using Microsoft.Win32;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for RatingOwnerForm.xaml
    /// </summary>
    public partial class RatingOwnerForm : Window
    {
       

        public RatingOwnerForm(AccommodationReservation accommodationReservation)
        {
            InitializeComponent();
            this.DataContext = new RatingOwnerFormViewModel(accommodationReservation);
         
        }

      
    }
}

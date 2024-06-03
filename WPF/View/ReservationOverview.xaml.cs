using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BookingApp.Model;
using BookingApp.Doamin.Repository;
using BookingApp.WPF.View;
using BookingApp.WPF.ViewModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.WPF.View
{
    public partial class ReservationOverview : Window
    {

        public ReservationOverview(Accommodation selectedAccommodation, int userId)
        {
            InitializeComponent();
            this.DataContext = new ReservationOverviewViewModel(selectedAccommodation, userId);

            
        }
      
        
    }
}
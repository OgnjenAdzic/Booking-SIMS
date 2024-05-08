using BookingApp.Model;
using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Navigation;

namespace BookingApp.WPF.ViewModel
{
    public class OwnerProfileViewModel
    {
        public User LoggedUser { get; set; }
        public NavigationService NavService { get; set; }
        public Visibility StarVisibility { get; set; }

        public OwnerProfileViewModel(NavigationService navService)
        { 
            LoggedUser = SignInForm.LoggedUser;
            StarVisibility = (LoggedUser.IsSuperUser) ? Visibility.Visible : Visibility.Hidden;
            NavService = navService;

        }
    }
}

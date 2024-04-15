using BookingApp.Model;
using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BookingApp.WPF.ViewModel
{
    public class OwnerProfileViewModel
    {
        public User LoggedUser { get; set; }

        public Visibility StarVisibility { get; set; }

        public OwnerProfileViewModel()
        { 
            LoggedUser = SignInForm.LoggedUser;
            StarVisibility = (LoggedUser.IsSuperUser) ? Visibility.Visible : Visibility.Hidden;


        }
    }
}

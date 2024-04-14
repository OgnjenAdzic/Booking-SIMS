using BookingApp.Domain.Model;
using BookingApp.Service;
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
    /// Interaction logic for OwnerProfile.xaml
    /// </summary>
    public partial class OwnerProfile : Window
    {
      
         
        public User LoggedUser { get; set; }
        
        public Visibility StarVisibility { get; set; }
        
        public OwnerProfile()
        {
            InitializeComponent();
            this.DataContext = this;
            

            LoggedUser  = SignInForm.LoggedUser;
            StarVisibility = (LoggedUser.IsSuperUser) ? Visibility.Visible : Visibility.Hidden;
            

        }
    }
}

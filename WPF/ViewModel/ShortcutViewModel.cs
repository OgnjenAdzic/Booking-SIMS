using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BookingApp.Utility;

namespace BookingApp.WPF.ViewModel
{
    public class ShortcutViewModel
    {
        public ICommand CloseWindowCommand { get; }
        public ShortcutViewModel()
        {
            CloseWindowCommand = new RelayCommand(CloseWindow);
        } 
        



        private void CloseWindow(object e)
        {
            Application.Current.Windows.OfType<ShortcutOverview>().FirstOrDefault()?.Close();
        }
    }
}

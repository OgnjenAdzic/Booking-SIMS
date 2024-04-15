
﻿using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualBasic;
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
using System.Windows.Shapes;

namespace BookingApp.WPF.View
{
    public partial class AccommodationOverview : Window, INotifyPropertyChanged
    {
        private AccommodationRepository _repository;
        private ObservableCollection<Accommodation> _accommodations;
        private Accommodation _selectedAccommodation;

        public ObservableCollection<Accommodation> Accommodations
        {
            get { return _accommodations; }
            set
            {
                _accommodations = value;
                OnPropertyChanged();
            }
        }

        public Accommodation SelectedAccommodation
        {
            
            set
            {
                _selectedAccommodation = value;
                OnPropertyChanged();
            }
            get { return _selectedAccommodation; }
        }

        public AccommodationOverview()
        {
            InitializeComponent();
            _repository = new AccommodationRepository();
            LoadAccommodations();
            DataContext = this;
            //FillAccommodationTypes();
        }

      

        private void LoadAccommodations()
        {
            Accommodations = new ObservableCollection<Accommodation>(_repository.GetAll());
        }

        private void search(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                LoadAccommodations(); // Ponovo učitaj sve smeštaje
            }
            else
            {
                string[] parameters = txtSearch.Text.Split(','); // Razdvoji unete parametre koristeći zarez


                string name = parameters.Length > 0 ? parameters[0].Trim() : ""; // Naziv smeštaja
                string location = parameters.Length > 1 ? parameters[1].Trim() : ""; // Lokacija smeštaja
                string type = parameters.Length > 2 ? parameters[2].Trim() : ""; // Tip smeštaja
                int numGuests = parameters.Length > 3 ? int.TryParse(parameters[3].Trim(), out int result) ? result : 0 : 0; // Broj gostiju
                int minDays = parameters.Length > 4 ? int.TryParse(parameters[4].Trim(), out int minResult) ? minResult : 0 : 0; // Minimalni broj dana

                Accommodations = new ObservableCollection<Accommodation>(
                    _repository.SearchAccommodationWithSuperUsers(name, location, type, numGuests, minDays));

            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        
        private void MakeReservation(object sender, RoutedEventArgs e)
        {
            if (SelectedAccommodation == null)
            {
                MessageBox.Show("Please select an accommodation before making a reservation.");
            }
            else
            {
                ReservationOverview reservationOverview = new ReservationOverview(SelectedAccommodation);
                reservationOverview.Show();
            }
            
            

        }

        private void Logout(object sender, RoutedEventArgs e)
        {
            
            SignInForm signIn = new SignInForm();
            signIn.Show();
            this.Close();
        }

        private void Evaluate(object sender, RoutedEventArgs e)
        {
            EvaluateOwnerOverview evaluateOwner = new EvaluateOwnerOverview();
            evaluateOwner.Show();
        }

        private void CancelReservations(object sender, RoutedEventArgs e)
        {
            CancelMyReservationsOverview seeReservations = new CancelMyReservationsOverview();
            seeReservations.Show();
        }

        private void SeeReservations(object sender, RoutedEventArgs e)
        {
            MyReservationsOverview myReservations = new MyReservationsOverview();
            myReservations.Show();
        }

        private void RescheduleReservations(object sender, RoutedEventArgs e)
        {
            RescheduledOverview rescheduled = new RescheduledOverview();
            rescheduled.Show();
        }
    }
}

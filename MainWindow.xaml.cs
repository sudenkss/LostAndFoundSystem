using System;
using System.Windows;
using System.Windows.Threading;
using LostAndFoundApp.ViewModels;
using LostAndFoundApp.Models;

namespace LostAndFoundApp
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
            dtGrid.ItemsSource = AppVM.Items;

            timer.Interval = TimeSpan.FromMilliseconds(500);
            timer.Tick += (s, e) => AppVM.UpdateStatus();
            this.Loaded += (s, e) => timer.Start();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AppVM.AddItem(txtName.Text, txtLoc.Text, txtFinderName.Text, txtFinderPhone.Text);
                txtName.Clear(); txtLoc.Clear();
                txtFinderName.Clear(); txtFinderPhone.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDel_Click(object sender, RoutedEventArgs e)
        {
            if (dtGrid.SelectedItem is LostItem secilen)
            {
                AppVM.DeleteItem(secilen);
            }
            else
            {
                MessageBox.Show("Please select an item to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeliver_Click(object sender, RoutedEventArgs e)
        {
            if (dtGrid.SelectedItem is LostItem secilen)
            {
                secilen.MarkAsDelivered();
                dtGrid.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Please select an item to mark as delivered.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
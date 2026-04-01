using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Interakcija_Clovek_Racunalnik.ViewModels;

namespace Interakcija_Clovek_Racunalnik;

public partial class MainWindow : Window
{
    private EditContactWindow? editWindow;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void ContactsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        var selectedUser = (sender as ListView)?.SelectedItem as User;
        if (selectedUser != null)
        {
            MessageBox.Show(
                $"Nickname: {selectedUser.Nickname}\n" +
                $"Status: {selectedUser.Status}\n" +
                $"Image: {selectedUser.ImageSource}\n" +
                $"Email: {selectedUser.Email}\n" +
                $"Location: {selectedUser.Location}\n" +
                $"Last Seen: {selectedUser.LastSeen:g}",
                "Contact Details",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }
    }

    private void ClearContactSelectionOnEmptyClick(object sender, MouseButtonEventArgs e)
    {
        try
        {
            var listView = sender as ListView;
            if (listView == null) return;

            // Get click position
            var clickPoint = e.GetPosition(listView);

            // Check if clicked on item
            var hitTestResult = VisualTreeHelper.HitTest(listView, clickPoint);
            if (hitTestResult == null)
            {
                listView.SelectedItem = null;
                e.Handled = true;
                return;
            }

            // Find ListViewItem
            DependencyObject? current = hitTestResult.VisualHit;
            while (current != null && !(current is ListViewItem))
            {
                current = VisualTreeHelper.GetParent(current);
            }

            // Clear selection if clicked empty space
            if (current == null)
            {
                listView.SelectedItem = null;
                e.Handled = true;
            }
        }
        catch (Exception)
        {
            e.Handled = true;
        }
    }

    public void AddNewContact(User contact)
    {
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.Contacts.Add(contact);
        }
    }

    private void AddContact_Click(object sender, RoutedEventArgs e)
    {
        var addWindow = new AddContactWindow
        {
            Owner = this
        };

        if (addWindow.ShowDialog() == true)
        {
            // Contact was added successfully
        }
    }

    private void EditContact_Click(object sender, RoutedEventArgs e)
    {
        var selectedContact = ContactsList.SelectedItem as User;
        if (selectedContact == null)
        {
            MessageBox.Show("Please select a contact to edit.", "No Contact Selected", 
                          MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            if (editWindow == null || !editWindow.IsVisible)
            {
                editWindow = new EditContactWindow(selectedContact)
                {
                    Owner = this
                };
                editWindow.Show();
            }
            else
            {
                editWindow.UpdateContact(selectedContact);
                editWindow.Activate();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while editing the contact: {ex.Message}", 
                          "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            editWindow?.Close();
            editWindow = null;
        }
    }

    private void ContactsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (editWindow != null && editWindow.IsVisible)
        {
            try
            {
                var selectedContact = ContactsList.SelectedItem as User;
                if (selectedContact != null)
                {
                    editWindow.UpdateContact(selectedContact);
                }
            }
            catch (Exception)
            {
                editWindow.Close();
                editWindow = null;
            }
        }
    }
}
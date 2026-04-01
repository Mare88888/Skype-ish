using System.Windows;
using Microsoft.Win32;
using System.Text.RegularExpressions;

namespace Interakcija_Clovek_Racunalnik;

public partial class AddContactWindow : Window
{
    private string selectedImagePath = "pack://application:,,,/Assets/Images/default_avatar.png";
    private readonly Regex emailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public AddContactWindow()
    {
        InitializeComponent();
        StatusComboBox.SelectedIndex = 0; // Select "Online" by default
        LoadDefaultImage();
    }

    private void LoadDefaultImage()
    {
        try
        {
            ContactImage.Source = new System.Windows.Media.Imaging.BitmapImage(
                new System.Uri("pack://application:,,,/Assets/Images/default_avatar.png"));
        }
        catch (Exception)
        {
            // If default image fails to load, continue without it
        }
    }

    private void BrowseImage_Click(object sender, RoutedEventArgs e)
    {
        var openFileDialog = new OpenFileDialog
        {
            Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files (*.*)|*.*",
            Title = "Select Contact Image"
        };

        if (openFileDialog.ShowDialog() == true)
        {
            try
            {
                selectedImagePath = openFileDialog.FileName;
                ContactImage.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(selectedImagePath));
            }
            catch (Exception)
            {
                MessageBox.Show("Failed to load the selected image. Please try another image.", 
                              "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                LoadDefaultImage();
            }
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(NicknameTextBox.Text))
            {
                MessageBox.Show("Please enter a nickname.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Please enter an email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!emailRegex.IsMatch(EmailTextBox.Text))
            {
                MessageBox.Show("Please enter a valid email address (e.g., example@domain.com).", 
                              "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(LocationTextBox.Text))
            {
                MessageBox.Show("Please enter a location.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Create new contact
            var newContact = new User
            {
                Nickname = NicknameTextBox.Text,
                Status = (UserStatus)StatusComboBox.SelectedIndex,
                ImageSource = selectedImagePath,
                Email = EmailTextBox.Text,
                Location = LocationTextBox.Text,
                LastSeen = DateTime.Now
            };

            // Add contact to the main window's contact list
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.AddNewContact(newContact);
            }

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while adding the contact: {ex.Message}", 
                          "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
} 
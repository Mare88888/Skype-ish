using System.Windows;
using Microsoft.Win32;
using System.Text.RegularExpressions;

namespace Interakcija_Clovek_Racunalnik;

public partial class EditContactWindow : Window
{
    private User currentContact;
    private string selectedImagePath;
    private readonly Regex emailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public User CurrentContact => currentContact;

    public EditContactWindow(User contact)
    {
        InitializeComponent();
        currentContact = contact;
        selectedImagePath = contact.ImageSource;
        DataContext = this;
        LoadContactData();
    }

    private void LoadContactData()
    {
        try
        {
            if (string.IsNullOrEmpty(selectedImagePath))
            {
                ContactImage.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri("pack://application:,,,/Assets/Images/default_avatar.png"));
            }
            else if (System.IO.File.Exists(selectedImagePath))
            {
                ContactImage.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(selectedImagePath));
            }
            else if (selectedImagePath.StartsWith("pack://"))
            {
                ContactImage.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(selectedImagePath));
            }
            else
            {
                ContactImage.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri("pack://application:,,,/Assets/Images/default_avatar.png"));
            }
        }
        catch (Exception)
        {
            ContactImage.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri("pack://application:,,,/Assets/Images/default_avatar.png"));
        }

        NicknameTextBox.Text = currentContact.Nickname;
        StatusComboBox.SelectedIndex = (int)currentContact.Status;
        EmailTextBox.Text = currentContact.Email;
        LocationTextBox.Text = currentContact.Location;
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
            selectedImagePath = openFileDialog.FileName;
            try
            {
                ContactImage.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(selectedImagePath));
            }
            catch (Exception)
            {
                MessageBox.Show("Failed to load the selected image. Please try another image.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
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
                MessageBox.Show("Please enter a valid email address (e.g., example@domain.com).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(LocationTextBox.Text))
            {
                MessageBox.Show("Please enter a location.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Update contact
            currentContact.Nickname = NicknameTextBox.Text;
            currentContact.Status = (UserStatus)StatusComboBox.SelectedIndex;
            currentContact.Email = EmailTextBox.Text;
            currentContact.Location = LocationTextBox.Text;

            // Handle image source
            if (string.IsNullOrEmpty(selectedImagePath))
            {
                currentContact.ImageSource = "pack://application:,,,/Assets/Images/default_avatar.png";
            }
            else if (selectedImagePath.StartsWith("pack://"))
            {
                currentContact.ImageSource = selectedImagePath;
            }
            else if (System.IO.File.Exists(selectedImagePath))
            {
                currentContact.ImageSource = selectedImagePath;
            }
            else
            {
                currentContact.ImageSource = "pack://application:,,,/Assets/Images/default_avatar.png";
            }

            // Activate main window before closing
            if (Owner != null)
            {
                Owner.Activate();
            }

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while saving: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    public void UpdateContact(User newContact)
    {
        currentContact = newContact;
        selectedImagePath = newContact.ImageSource;
        LoadContactData();
    }
} 
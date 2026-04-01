using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Interakcija_Clovek_Racunalnik;

public class User : INotifyPropertyChanged
{
    private string nickname;
    private UserStatus status;
    private string imageSource;
    private string email;
    private DateTime lastSeen;
    private string location;

    public User()
    {
        nickname = string.Empty;
        status = UserStatus.Offline;
        imageSource = "pack://application:,,,/Assets/Images/default_avatar.png";
        email = string.Empty;
        lastSeen = DateTime.Now;
        location = string.Empty;
    }

    public string Nickname
    {
        get => nickname;
        set
        {
            if (nickname != value)
            {
                nickname = value;
                OnPropertyChanged();
            }
        }
    }

    public UserStatus Status
    {
        get => status;
        set
        {
            if (status != value)
            {
                status = value;
                OnPropertyChanged();
            }
        }
    }

    public string ImageSource
    {
        get => imageSource;
        set
        {
            if (imageSource != value)
            {
                imageSource = value;
                OnPropertyChanged();
            }
        }
    }

    public string Email
    {
        get => email;
        set
        {
            if (email != value)
            {
                email = value;
                OnPropertyChanged();
            }
        }
    }

    public DateTime LastSeen
    {
        get => lastSeen;
        set
        {
            if (lastSeen != value)
            {
                lastSeen = value;
                OnPropertyChanged();
            }
        }
    }

    public string Location
    {
        get => location;
        set
        {
            if (location != value)
            {
                location = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
} 
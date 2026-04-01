using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Interakcija_Clovek_Racunalnik.Commands;

namespace Interakcija_Clovek_Racunalnik.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private User? selectedContact;
    private string newMessage = string.Empty;
    private Dictionary<User, ObservableCollection<string>> conversations = new();
    private ObservableCollection<string> currentConversation = new();
    private UserStatus myStatus = UserStatus.Online;

    public ObservableCollection<User> Contacts { get; } = new();
    
    public UserStatus MyStatus
    {
        get => myStatus;
        set
        {
            if (myStatus != value)
            {
                myStatus = value;
                OnPropertyChanged();
            }
        }
    }

    public User? SelectedContact
    {
        get => selectedContact;
        set
        {
            if (selectedContact != value)
            {
                selectedContact = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanEditOrRemoveContact));
                // Update convo based on selected contact
                if (value != null)
                {
                    if (!conversations.ContainsKey(value))
                    {
                        conversations[value] = new ObservableCollection<string>();
                    }
                    CurrentConversation = conversations[value];
                }
                else
                {
                    CurrentConversation = new ObservableCollection<string>();
                }
                ((RelayCommand)RemoveContactCommand).RaiseCanExecuteChanged();
                ((RelayCommand)EditContactCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public string NewMessage
    {
        get => newMessage;
        set
        {
            if (newMessage != value)
            {
                newMessage = value;
                OnPropertyChanged();
                ((RelayCommand)SendMessageCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public ObservableCollection<string> CurrentConversation
    {
        get => currentConversation;
        set
        {
            if (currentConversation != value)
            {
                currentConversation = value;
                OnPropertyChanged();
            }
        }
    }

    public bool CanEditOrRemoveContact => SelectedContact != null;

    public ICommand AddStaticContactCommand { get; }
    public ICommand RemoveContactCommand { get; }
    public ICommand EditContactCommand { get; }
    public ICommand SendMessageCommand { get; }
    public ICommand ToggleStatusCommand { get; }

    public MainViewModel()
    {
        AddStaticContactCommand = new RelayCommand(AddStaticContact);
        RemoveContactCommand = new RelayCommand(RemoveContact, () => CanEditOrRemoveContact);
        EditContactCommand = new RelayCommand(EditContact, () => CanEditOrRemoveContact);
        SendMessageCommand = new RelayCommand(SendMessage, () => !string.IsNullOrWhiteSpace(NewMessage));
        ToggleStatusCommand = new RelayCommand(ToggleStatus);
        
        InitializeContacts();
    }

    private void ToggleStatus()
    {
        MyStatus = MyStatus switch
        {
            UserStatus.Online => UserStatus.Away,
            UserStatus.Away => UserStatus.Busy,
            UserStatus.Busy => UserStatus.Offline,
            UserStatus.Offline => UserStatus.Online,
            _ => UserStatus.Online
        };
    }

    private void InitializeContacts()
    {
        Contacts.Add(new User
        {
            Nickname = "Alice Smith",
            Status = UserStatus.Online,
            ImageSource = "pack://application:,,,/Assets/Images/avatar2.png",
            Email = "alice@gmail.com",
            LastSeen = DateTime.Now,
            Location = "New York"
        });

        Contacts.Add(new User
        {
            Nickname = "Bob Johnson",
            Status = UserStatus.Offline,
            ImageSource = "pack://application:,,,/Assets/Images/avatar1.png",
            Email = "bob@gmail.com",
            LastSeen = DateTime.Now.AddHours(-2),
            Location = "London"
        });

        Contacts.Add(new User
        {
            Nickname = "Carol Williams",
            Status = UserStatus.Away,
            ImageSource = "pack://application:,,,/Assets/Images/avatar3.png",
            Email = "carol@gmail.com",
            LastSeen = DateTime.Now.AddMinutes(-30),
            Location = "Paris"
        });
    }

    private void AddStaticContact()
    {
        Contacts.Add(new User
        {
            Nickname = "David Brown",
            Status = UserStatus.Online,
            ImageSource = "pack://application:,,,/Assets/Images/avatar1.png",
            Email = "david@gmail.com",
            LastSeen = DateTime.Now,
            Location = "Berlin"
        });
    }

    private void RemoveContact()
    {
        if (SelectedContact != null)
        {
            Contacts.Remove(SelectedContact);
            SelectedContact = null;
        }
    }

    private void EditContact()
    {
        if (SelectedContact != null)
        {
            SelectedContact.Nickname = "Updated " + SelectedContact.Nickname;
            SelectedContact.Status = UserStatus.Away;
        }
    }

    private void SendMessage()
    {
        if (!string.IsNullOrWhiteSpace(NewMessage) && SelectedContact != null)
        {
            if (!conversations.ContainsKey(SelectedContact))
            {
                conversations[SelectedContact] = new ObservableCollection<string>();
                CurrentConversation = conversations[SelectedContact];
            }
            CurrentConversation.Add($"You: {NewMessage}");

            CurrentConversation.Add($"{SelectedContact.Nickname}: Thanks for your message!");
            NewMessage = string.Empty;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
} 
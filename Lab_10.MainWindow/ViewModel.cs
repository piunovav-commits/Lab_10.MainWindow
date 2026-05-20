using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Lab_10.Model;
using Lab_10.Services;

namespace Lab_10;

public class ViewModel : INotifyPropertyChanged
{
    private readonly IDialogService _dialogService;

    private string _name = string.Empty;
    private string _phone = string.Empty;
    private Contact? _selectedContact;

    public ObservableCollection<Contact> Contacts { get; }

    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }

    public string Name
    {
        get => _name;
        set
        {
            _name = value;
            OnPropertyChanged();
        }
    }

    public string Phone
    {
        get => _phone;
        set
        {
            _phone = value;
            OnPropertyChanged();
        }
    }

    public Contact? SelectedContact
    {
        get => _selectedContact;
        set
        {
            _selectedContact = value;
            OnPropertyChanged();
        }
    }

    // Constructor Injection: DI-контейнер автоматически
    // передаёт реализацию IDialogService.
    public ViewModel(IDialogService dialogService)
    {
        _dialogService = dialogService;

        Contacts = new ObservableCollection<Contact>();

        AddCommand = new RelayCommand(AddContact);
        DeleteCommand = new RelayCommand(DeleteContact);
    }

    private void AddContact()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
        {
            _dialogService.ShowWarning("Введите имя и номер телефона.");
            return;
        }

        if (Contacts.Any(c => c.Phone == Phone))
        {
            _dialogService.ShowWarning("Контакт с таким номером уже существует!");
            return;
        }

        Contacts.Add(new Contact
        {
            Name = Name,
            Phone = Phone
        });

        _dialogService.ShowInfo("Контакт успешно добавлен!");

        Name = string.Empty;
        Phone = string.Empty;
    }

    private void DeleteContact()
    {
        if (SelectedContact == null)
        {
            _dialogService.ShowWarning("Выберите контакт для удаления.");
            return;
        }

        bool result = _dialogService.ShowConfirmation("Удалить выбранный контакт?");

        if (!result)
            return;

        Contacts.Remove(SelectedContact);
        SelectedContact = null;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
using MVVM.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Text.RegularExpressions;
using MVVM.Models;
using System.Linq;
using System.Xml.Linq;
using MVVM.Services;

namespace MVVM.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        private readonly IDialogService _dialogService;

        public MainViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        }

        private void AddContact()
        {
            try
            {
                if (Contacts.Any(c => c.Phone == Phone))
                {
                    _dialogService.ShowWarning("Контакт с таким номером телефона уже существует!", "Дубликат");
                    return;
                }

                var newContact = new Contact(Name, Phone);
                Contacts.Add(newContact);

                Name = string.Empty;
                Phone = string.Empty;

                _dialogService.ShowInfo("Контакт успешно добавлен!", "Успех");
            }
            catch (ArgumentException ex)
            {
                _dialogService.ShowError(ex.Message, "Ошибка ввода");
            }
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name) && IsPhoneValid(Phone);
        }
        private void DeleteContact(object? parameter)
        {
            Contact? contact = parameter as Contact;
            if (!_dialogService.ShowConfirmation($"Вы уверены, что хотите удалить контакт \"{contact?.Name}\"?", "Подтверждение"))
            {
                return;
            }

            if (contact != null && Contacts.Contains(contact))
            {
                Contacts.Remove(contact);
                _dialogService.ShowInfo("Контакт успешно удалён!", "Успех");
            }
        }
        private bool CanDeleteContact(object? parameter)
        {
            Contact? contact = parameter as Contact;
            return contact != null && Contacts.Contains(contact);
        }

        private bool IsPhoneValid(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;
            string phonePattern = @"^(\+7\d{10}|\d{10})$";
            return Regex.IsMatch(phone, phonePattern);
        }
    }
}
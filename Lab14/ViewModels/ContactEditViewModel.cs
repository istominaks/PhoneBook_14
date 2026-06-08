using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Commands;
using PhoneBook.Models;
using PhoneBook.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PhoneBook.ViewModels
{
    public class ContactEditViewModel : INavigationAware, INotifyPropertyChanged
    {
        private readonly INavigationService _nav;
        private readonly IDbContextFactory<PhoneBookDbContext> _contextFactory;

        private int _contactId;
        private string _editName;
        private string _editPhone;
        private bool _isNewContact;

        public event PropertyChangedEventHandler PropertyChanged;

        public string EditName
        {
            get => _editName;
            set
            {
                _editName = value;
                OnPropertyChanged();
            }
        }

        public string EditPhone
        {
            get => _editPhone;
            set
            {
                _editPhone = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ContactEditViewModel(INavigationService nav, IDbContextFactory<PhoneBookDbContext> contextFactory)
        {
            _nav = nav;
            _contextFactory = contextFactory;
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);
        }

        public void OnNavigatedTo(object parameter)
        {
            if (parameter is Contacts c)
            {
                _contactId = c.Id;
                _isNewContact = (c.Id == 0);

                EditName = c.Name;
                EditPhone = c.Phone;
            }
        }

        private void Save()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    if (_isNewContact)
                    {
                        var newContact = new Contacts
                        {
                            Name = EditName?.Trim() ?? "",
                            Phone = EditPhone?.Trim() ?? ""
                        };
                        context.Contacts.Add(newContact);
                    }
                    else
                    {
                        var contactToUpdate = context.Contacts.Find(_contactId);

                        if (contactToUpdate != null)
                        {
                            contactToUpdate.Name = EditName?.Trim() ?? "";
                            contactToUpdate.Phone = EditPhone?.Trim() ?? "";
                        }
                    }

                    context.SaveChanges();
                }

                if (_nav.CurrentViewModel is ContactsListViewModel listVm)
                {
                    listVm.RefreshContacts();
                }
                _nav.NavigateTo<ContactsListViewModel>();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel()
        {
            _nav.NavigateTo<ContactsListViewModel>();
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
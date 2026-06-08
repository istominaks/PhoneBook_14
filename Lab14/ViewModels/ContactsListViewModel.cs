using System;
using System.Collections.ObjectModel;
using System.Linq;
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
    public class ContactsListViewModel : INotifyPropertyChanged
    {
        private readonly INavigationService _nav;
        private readonly IDbContextFactory<PhoneBookDbContext> _contextFactory;
        private Contacts _selectedContact;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<Contacts> Contacts { get; set; }

        public Contacts SelectedContact
        {
            get => _selectedContact;
            set
            {
                _selectedContact = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public ContactsListViewModel(INavigationService nav, IDbContextFactory<PhoneBookDbContext> contextFactory)
        {
            _nav = nav;
            _contextFactory = contextFactory;

            LoadContacts();

            AddCommand = new RelayCommand(Add);
            EditCommand = new RelayCommand(Edit, () => SelectedContact != null);
            DeleteCommand = new RelayCommand(Delete, () => SelectedContact != null);
        }

        private void LoadContacts()
        {
            using (var context = _contextFactory.CreateDbContext())
            {
                Contacts = new ObservableCollection<Contacts>(
                    context.Contacts.ToList()
                );
            }
        }

        private void Add()
        {
            var newContact = new Contacts { Id = 0, Name = "Новый", Phone = "" };
            _nav.NavigateTo<ContactEditViewModel>(newContact);
        }

        private void Edit()
        {
            if (SelectedContact != null)
            {
                _nav.NavigateTo<ContactEditViewModel>(SelectedContact);
            }
        }

        private void Delete()
        {
            if (SelectedContact != null)
            {
                try
                {
                    using (var context = _contextFactory.CreateDbContext())
                    {
                        var contactToDelete = context.Contacts.Find(SelectedContact.Id);
                        if (contactToDelete != null)
                        {
                            context.Contacts.Remove(contactToDelete);
                            context.SaveChanges();
                        }
                    }

                    LoadContacts();
                    SelectedContact = null;
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public void RefreshContacts()
        {
            LoadContacts();
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
using System;
using System.Windows.Input;
using PhoneBook.Commands;
using PhoneBook.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PhoneBook.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged, IDisposable
    {
        private readonly INavigationService _nav;
        private object _currentVm;
        private bool _disposed = false;

        public event PropertyChangedEventHandler PropertyChanged;

        public MainWindowViewModel(INavigationService nav)
        {
            _nav = nav;
            _nav.PropertyChanged += OnNavPropertyChanged;
            
            ShowContacts = new RelayCommand(() => _nav.NavigateTo<ContactsListViewModel>());
            ShowAbout = new RelayCommand(() => _nav.NavigateTo<AboutViewModel>());
            
            _nav.NavigateTo<ContactsListViewModel>();
        }

        private void OnNavPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "CurrentViewModel")
            {
                _currentVm = _nav.CurrentViewModel;
                OnPropertyChanged("CurrentViewModel");
            }
        }

        public object CurrentViewModel => _currentVm;

        public ICommand ShowContacts { get; }
        public ICommand ShowAbout { get; }

        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // Отписка от событий для предотвращения утечек памяти
        public void Dispose()
        {
            if (!_disposed)
            {
                _nav.PropertyChanged -= OnNavPropertyChanged;
                _disposed = true;
            }
        }
    }
}
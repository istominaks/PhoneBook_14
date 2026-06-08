using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PhoneBook.Services
{
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _sp;
        private object _currentViewModel;

        public NavigationService(IServiceProvider sp) => _sp = sp;

        public object CurrentViewModel
        {
            get => _currentViewModel;
            private set { _currentViewModel = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void NavigateTo<TViewModel>(object parameter = null) where TViewModel : class
        {
            var vm = _sp.GetService(typeof(TViewModel));
            if (vm is INavigationAware aware) aware.OnNavigatedTo(parameter);
            CurrentViewModel = vm;
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
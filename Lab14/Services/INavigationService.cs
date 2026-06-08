using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace PhoneBook.Services
{
    public interface INavigationService : INotifyPropertyChanged
    {
        object CurrentViewModel { get; }
        void NavigateTo<TViewModel>(object parameter = null) where TViewModel : class;
    }
}

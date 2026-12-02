using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace webapi.ViewModels
{
    internal class MainViewModel :ViewModelBase
    {
        ICommand _loadApi;
        public MainViewModel() 
        {
            _loadApi = new Commands.RelayCommand((object obj) => { LoadJSON(); }); 
        }

        public ICommand LoadApi 
        {
            get => _loadApi;
            set => _loadApi = value;
        }

        private void LoadJSON()
        {

        }
    }
}

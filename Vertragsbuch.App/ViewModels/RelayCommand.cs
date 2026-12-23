using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Vertragsbuch.App.ViewModels
{
    public class RelayCommand : ICommand
    {
        private readonly Action _aktion;

        public RelayCommand (Action aktion)
        {
            _aktion = aktion;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            _aktion();
        }

        
    }
}

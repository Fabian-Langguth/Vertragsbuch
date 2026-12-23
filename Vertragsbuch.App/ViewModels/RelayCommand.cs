using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Vertragsbuch.App.ViewModels
{
    public class RelayCommand : ICommand
    {
        private readonly Action _aktion;
        private readonly Func<bool> _istErlaubt; // merkt sich die Methode die sagt darf man klicken

        public RelayCommand (Action aktion, Func<bool> istErlaubt)
        {
            _aktion = aktion;
            _istErlaubt = istErlaubt;
        }

        public event EventHandler? CanExecuteChanged // WPF meldet nach klicks und tasten  Buttons bitte neu fragen
        {
            add {CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value;}
        }

        public bool CanExecute(object? parameter)
        {
            return _istErlaubt();
        }

        public void Execute(object? parameter)
        {
            _aktion();
        }

        
    }
}

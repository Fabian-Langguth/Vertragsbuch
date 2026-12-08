using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using Vertragsbuch.App.Models;

namespace Vertragsbuch.App.ViewModels
{
    public class MainViewModel //(ViewModel) fürs Hauptfenster: verwaltet später die Verträge und rechnet – ohne Steuerelemente
    {
        // meldet Hinzufügen/Entfernen von selbst automatisch an die Anzeige
        public ObservableCollection<Vertrag> Vertraege { get; set; } = new ObservableCollection<Vertrag>(); // kurz schreibweise rechts new(); weil links bekannt
    }
}

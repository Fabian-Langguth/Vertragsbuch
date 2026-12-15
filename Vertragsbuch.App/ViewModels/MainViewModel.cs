using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Vertragsbuch.App.Models;
using System.ComponentModel;


namespace Vertragsbuch.App.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged //(ViewModel) fürs Hauptfenster: verwaltet später die Verträge und rechnet – ohne Steuerelemente
    {
        // meldet Hinzufügen/Entfernen von selbst automatisch an die Anzeige
        public ObservableCollection<Vertrag> Vertraege { get; set; } = new ObservableCollection<Vertrag>(); // kurz schreibweise rechts new(); weil links bekannt
        public event PropertyChangedEventHandler? PropertyChanged;
        private Vertrag? _ausgewaehlterVertrag; // speichert den angeklickten Vertrag (null keiner ausgewählt)
        public Vertrag? AusgewaehlterVertrag // ausgewählter Vertrag Listbox schreibt per SelectedItem Binding hinein
        {
            get
            {
                return _ausgewaehlterVertrag;
            }
            set
            {
                _ausgewaehlterVertrag = value;
                OnPropertyChanged(nameof(AusgewaehlterVertrag)); // meldet den neuen Vertrag damit die Seitenleiste neu liest
                
            }
        }




        public string GesamtkostenText // Text für die Anzeige oben Summe aller Monatskosten
        {
            get
            {
                decimal gesamtkosten = Vertraege // alle Einträge in ViewModel
                .Sum(vertrag => vertrag.MonatlicheKosten); // Monatskosten addieren
                string kostenText = gesamtkosten.ToString("C", CultureInfo.GetCultureInfo("de-DE")); // Währungsfromat Deutsch

                return $"{kostenText} pro Monat";
            }


        }

        public string AnzahlText // Text für die Anzeige oben 1 Vertrag oder Verträge
        {
            get
            {
                int anzahlVertraege = Vertraege.Count; // Anzahl der Verträge in der Sammlung
                if (anzahlVertraege == 1)
                {
                    return $"{anzahlVertraege} Vertrag";
                }
                else
                {
                    return $"{anzahlVertraege} Verträge";
                }

            }

        }
        private void OnPropertyChanged(string eigenschaftsName) // meldet der Anzeige diese Eigenschaft hat einen neuen Wert
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(eigenschaftsName));
        }

        public void UebersichtAktualisieren() // Gesamtkosten und Anzahl neu Anzeigen lassen 
        {
            OnPropertyChanged(nameof(GesamtkostenText));
            OnPropertyChanged(nameof(AnzahlText));
        }
    }
}




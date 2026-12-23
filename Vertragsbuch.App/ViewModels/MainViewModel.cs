using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Windows;
using Vertragsbuch.App.Models;
using System.IO;
using System.Windows.Input;



namespace Vertragsbuch.App.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged //(ViewModel) fürs Hauptfenster: verwaltet später die Verträge und rechnet – ohne Steuerelemente
    {
        private const string Dateiname = "vertraege.json"; // Name der Speicherdatei, genutzt von VertraegeSpeichern und VertraegeLaden
        public ICommand NotizSpeichernCommand { get; } // hier findet der Button den Command
        public MainViewModel() 
        {
            NotizSpeichernCommand = new RelayCommand(VertraegeSpeichern, IstVertragAusgewaehlt); // Methode übergeben an den anderen Konstruktor der Klasse RelayCommand
        }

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

        public void VertraegeSpeichern() // Speichert alle Verträge aus dem  ViewModel als Json
        {
            try
            {
                List<Vertrag> vertraege = Vertraege// alle Einträge in ViewModel
                    .ToList(); // alles in eine Liste packen 

                var optionen = new JsonSerializerOptions { WriteIndented = true }; // Zeilenumbrüche in Json
                string json = JsonSerializer.Serialize(vertraege, optionen); // Liste in Json Text umwandeln 
                File.WriteAllText(Dateiname, json);  // Text in die Datei schreiben 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Die Verträge konnten nicht gespeichert werden: {ex.Message}", // Fehlertext von Windows
                "Fehler beim Speichern",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void VertraegeLaden() // Liest die gespeicherten Verträge beim start aus der Datei
        {
            try
            {

                if (File.Exists(Dateiname)) // true, wenn die Datei schon existiert
                {
                    string json = File.ReadAllText(Dateiname); // ganzer Dateiinhalt als Text
                    List<Vertrag> geladeneVertraege = JsonSerializer.Deserialize<List<Vertrag>>(json) ?? new List<Vertrag>(); // Text zu Liste von Verträgen, bei null leere Liste

                    foreach (Vertrag vertrag in geladeneVertraege)
                    {
                        Vertraege.Add(vertrag);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Verträge konnten nicht geladen werden: {ex.Message}",
                "Fehler beim Laden",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private bool IstVertragAusgewaehlt()
        {
            if(AusgewaehlterVertrag == null) { return false; }
            else { return true; }
          
        }
    }
}




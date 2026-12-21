using System.ComponentModel;
using System.Globalization;
using System.Windows;
using Vertragsbuch.App.Models;
using Vertragsbuch.App.ViewModels;
using System.Text.Json;
using System.IO;
using System.Linq.Expressions;
using System.Windows.Controls;
using System.Collections.ObjectModel;


namespace Vertragsbuch.App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string Dateiname = "vertraege.json";
        private readonly MainViewModel _viewModel = new(); // ViewModel des Fensters dasselbe Objekt wie im DataContext

        public MainWindow()
        {
            InitializeComponent();
            DataContext = _viewModel;
            KategorienFuellen();
            VertraegeLaden();
            _viewModel.UebersichtAktualisieren();
        }

        private void HinzufuegenButton_Click(object sender, RoutedEventArgs e)
        {
            Vertrag? vertrag = VertragAusEingabenErstellen(); // ruft aufstellen Methode auf
            if (vertrag == null)
            {
                return;
            }
            if (IstVertragVorhanden(vertrag.Name)) // Prüft ob es den Vertrag schon gibt
            {
                MessageBox.Show("Der Vertrag ist schon vorhanden.");
            }
            else // Fügt neuen Vertrag hinzu
            {
                _viewModel.Vertraege.Add(vertrag);
                FelderLeeren();
                _viewModel.UebersichtAktualisieren();
                VertraegeSpeichern();
                VertragsNameTextBox.Focus();
            }
        }

        private bool IstVertragVorhanden(string vertragsName)
        {
            foreach (Vertrag eintrag in _viewModel.Vertraege) // Alle Verträge im Viewmodel durchgehen , gleichen Namen Suchen
            {
                if (string.Equals(eintrag.Name, vertragsName, StringComparison.OrdinalIgnoreCase)) // ignoriert groß und kleinschreibung
                {
                    return true;
                }
            }
            return false;
        }

        private void EntfernenButton_Click(object sender, RoutedEventArgs e)
        {
            Vertrag? ausgewaehlterVertrag = VertragsListBox.SelectedItem as Vertrag; // Gibt den ausgewählten Vertrag zurück oder null
            if (ausgewaehlterVertrag != null)
            {
                MessageBoxResult antwort =
                MessageBox.Show($"Möchten Sie {ausgewaehlterVertrag.Name} wirklich löschen?",
                    "Vertrag Entfernen?",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (antwort == MessageBoxResult.Yes)
                {
                    _viewModel.Vertraege.Remove(ausgewaehlterVertrag);// Vertrag aus der Sammlung im ViewModel entfernen
                    _viewModel.UebersichtAktualisieren();
                    VertraegeSpeichern();
                }
            }
            else
            {
                MessageBox.Show("Bitte wählen Sie zuerst einen Vertrag aus.");
            }
        }

        private void VertraegeSpeichern() // Speichert alle Verträge aus dem  ViewModel als Json
        {
            try
            {
                List<Vertrag> vertraege = _viewModel.Vertraege// alle Einträge in ViewModel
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
        private void VertraegeLaden() // Liest die gespeicherten Verträge beim start aus der Datei
        {
            try
            {

                if (File.Exists(Dateiname)) // true, wenn die Datei schon existiert
                {
                    string json = File.ReadAllText(Dateiname); // ganzer Dateiinhalt als Text
                    List<Vertrag> geladeneVertraege = JsonSerializer.Deserialize<List<Vertrag>>(json) ?? new List<Vertrag>(); // Text zu Liste von Verträgen, bei null leere Liste

                    foreach (Vertrag vertrag in geladeneVertraege)
                    {
                        _viewModel.Vertraege.Add(vertrag);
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
        private void KategorienFuellen() // Schreibt alle Kategorien in die Auswahlliste und wählt sonstiges vor
        {
            foreach (Kategorie kategorie in Enum.GetValues<Kategorie>()) // alle Werte aus Kategorie.cs der Reihe nach
            {
                KategorieComboBox.Items.Add(kategorie);
            }

            KategorieComboBox.SelectedItem = Kategorie.Sonstiges;
        }
        private void FelderLeeren()
        {
            VertragsNameTextBox.Clear();
            AnbieterTextBox.Clear();
            KostenTextBox.Clear();
            VertragsbeginnDatePicker.SelectedDate = null;
            MindestlaufzeitTextBox.Clear();
            KuendigungsfristTextBox.Clear();
            KategorieComboBox.SelectedItem = Kategorie.Sonstiges;

        }
        private void BearbeitungsmodusSetzen(bool istAktiv)
        {
            VertragsListBox.IsEnabled = !istAktiv;
            HinzufuegenButton.IsEnabled = !istAktiv;
            EntfernenButton.IsEnabled = !istAktiv;
            BearbeitenButton.IsEnabled = !istAktiv;
            AenderungenSpeichernButton.IsEnabled = istAktiv;
            AbbrechenButton.IsEnabled = istAktiv;

        }
        private Vertrag? VertragAusEingabenErstellen()
        {
            var vertragsName = VertragsNameTextBox.Text.Trim(); // Entfernt Leerzeichen
            var istZahl = decimal.TryParse(KostenTextBox.Text, CultureInfo.GetCultureInfo("de-DE"), out decimal vertragsKosten);
            var istMindestlaufzeitZahl = int.TryParse(MindestlaufzeitTextBox.Text, out int mindestlaufzeitMonate);
            var istKuendigungsfristZahl = int.TryParse(KuendigungsfristTextBox.Text, out int kuendigungsfristMonate); // GEÄNDERT: Name mit "s"
            DateTime? vertragsbeginn = VertragsbeginnDatePicker.SelectedDate;

            if (string.IsNullOrWhiteSpace(vertragsName)) // Prüft ob Eingabe leer ist
            {
                MessageBox.Show("Bitte einen Namen eingeben.");
            }
            else if (!istZahl) // Prüft ob Kosten eine Zahl sind
            {
                MessageBox.Show("Bitte bei Kosten pro Monat eine Zahl eingeben.");
            }
            else if (KostenTextBox.Text.Contains('.'))
            {
                MessageBox.Show("Bitte bei Kosten pro Monat ein Komma statt eines Punktes verwenden.");
            }
            else if (vertragsKosten < 0) // Prüft ob Kosten negativ sind
            {
                MessageBox.Show("Die Kosten pro Monat dürfen nicht negativ sein.");
            }
            else if (vertragsbeginn == null)
            {
                MessageBox.Show("Bitte einen Vertragsbeginn auswählen.");
            }
            else if (!istMindestlaufzeitZahl)
            {
                MessageBox.Show("Bitte bei der Mindestlaufzeit eine ganze Zahl eingeben.");
            }
            else if (mindestlaufzeitMonate < 0)
            {
                MessageBox.Show("Die Mindestlaufzeit darf nicht negativ sein.");
            }
            else if (!istKuendigungsfristZahl) // GEÄNDERT: prüft jetzt die Kündigungsfrist
            {
                MessageBox.Show("Bitte bei der Kündigungsfrist eine ganze Zahl eingeben.");
            }
            else if (kuendigungsfristMonate < 0)
            {
                MessageBox.Show("Die Kündigungsfrist darf nicht negativ sein.");
            }
            else // alles gültig Vertrag bauen und zurückgeben
            {
                var vertrag = new Vertrag()
                {
                    Name = vertragsName,
                    Anbieter = AnbieterTextBox.Text.Trim(),
                    MonatlicheKosten = vertragsKosten,
                    Vertragsbeginn = vertragsbeginn.Value,
                    MindestlaufzeitMonate = mindestlaufzeitMonate,
                    KuendigungsfristMonate = kuendigungsfristMonate,
                    Kategorie = (Kategorie)KategorieComboBox.SelectedItem
                };

                return vertrag;
            }

            return null;
        }

        private void NotizSpeichernButton_Click(object sender, RoutedEventArgs e) // speichert die Notiz des ausgewählten Vertrags
        {
            if (_viewModel.AusgewaehlterVertrag == null) // kein Vertrag ausgewählt 
            {
                MessageBox.Show("Bitte wählen Sie zuerst einen Vertrag aus.");
            }
            else
            {
                VertraegeSpeichern(); // Notiz steht durch das Binding schon im Vertrag
            }

        }

        private void BearbeitenButton_Click(object sender, RoutedEventArgs e) // füllt die Eigenschaftsfelder mit den Angaben des ausgewählten Vertrages
        {
            if (_viewModel.AusgewaehlterVertrag == null) // wenn kein Vertrag ausgewählt
            {
                MessageBox.Show("Bitte wählen Sie zuerst einen Vertrag aus.");
            }
            else
            {
                VertragsNameTextBox.Text = _viewModel.AusgewaehlterVertrag.Name;
                KostenTextBox.Text = _viewModel.AusgewaehlterVertrag.MonatlicheKosten.ToString(CultureInfo.GetCultureInfo("de-DE")); // Zahl Text mit Komma
                MindestlaufzeitTextBox.Text = _viewModel.AusgewaehlterVertrag.MindestlaufzeitMonate.ToString(); // int zu string
                KuendigungsfristTextBox.Text = _viewModel.AusgewaehlterVertrag.KuendigungsfristMonate.ToString();
                AnbieterTextBox.Text = _viewModel.AusgewaehlterVertrag.Anbieter;
                VertragsbeginnDatePicker.SelectedDate = _viewModel.AusgewaehlterVertrag.Vertragsbeginn; // DateTime direkt ins Datumsfeld
                KategorieComboBox.SelectedItem = _viewModel.AusgewaehlterVertrag.Kategorie; // Enum Wert in der Auswahlliste makieren 
                BearbeitungsmodusSetzen(true);
            }
        }

        private void AbbrechenButton_Click(object sender, RoutedEventArgs e)
        {
            FelderLeeren();
            BearbeitungsmodusSetzen(false);
        }

        private void AenderungenSpeichernButton_Click(object sender, RoutedEventArgs e) // prüft die EIngaben und fragt ob der Vertrag geändert werden soll
        {
            Vertrag? neuerVertrag = VertragAusEingabenErstellen(); // liest prüft die Felder null bei Fehler

            if (neuerVertrag == null) { return; }

            Vertrag? alterVertrag = _viewModel.AusgewaehlterVertrag; // Der Vertrag der gerade bearbeitet wird

            if (alterVertrag == null) { return; }

            if (!string.Equals(neuerVertrag.Name, alterVertrag.Name, StringComparison.OrdinalIgnoreCase) && IstVertragVorhanden(neuerVertrag.Name))
            {
                MessageBox.Show("Der Vertrag ist schon vorhanden.");
                return;

            }
            MessageBoxResult antwort =
            MessageBox.Show($"Möchten Sie {neuerVertrag.Name} wirklich ändern?",
                "Vertrag ändern?",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (antwort == MessageBoxResult.Yes)
            {
                neuerVertrag.Notiz = alterVertrag.Notiz;
                int index = _viewModel.Vertraege.IndexOf(alterVertrag);
                _viewModel.Vertraege[index] = neuerVertrag;
                _viewModel.AusgewaehlterVertrag = neuerVertrag;
                _viewModel.UebersichtAktualisieren();
                VertraegeSpeichern();
                FelderLeeren();
                BearbeitungsmodusSetzen(false);

            }
        }

    }
}






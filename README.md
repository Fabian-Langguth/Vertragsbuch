# Vertragsbuch

Die App soll zukünftig eine Übersicht über laufende Verträge, monatliche Kosten und Kündigungsfristen bieten.

## Status

Projekt in Entwicklung. Dieses Projekt ist ein Lernprojekt zur Festigung und Vertiefung meiner Fähigkeiten in C# und WPF.

## Aktuelle Funktionen

- Verträge mit Name, Anbieter, Kategorie (Auswahlliste, z. B. Mobilfunk, Streaming, Strom), monatlichen Kosten, Vertragsbeginn (Auswahl per Kalender), Mindestlaufzeit und Kündigungsfrist zu einer Liste hinzufügen
- Verträge aus der Liste entfernen (mit Sicherheitsabfrage)
- Verträge bearbeiten: Angaben werden in die Eingabefelder geladen, Änderungen speichern mit Sicherheitsabfrage oder abbrechen (Liste und andere Aktionen sind währenddessen gesperrt, die Notiz bleibt erhalten)
- Liste zeigt alle Angaben, Kosten als Euro-Betrag (z. B. 29,99 €) und das berechnete Datum „Kündigen bis“
- Anzeige der Anzahl der Verträge (mit Einzahl und Mehrzahl) und der Gesamtkosten pro Monat
- Prüfung auf doppelte Einträge (unabhängig von Groß- und Kleinschreibung)
- Seitenleiste mit mehrzeiliger Notiz zum ausgewählten Vertrag (eigener Speichern-Button, nur aktiv, wenn ein Vertrag ausgewählt ist)
- Hinweise bei falscher Eingabe mit Angabe des betroffenen Feldes: leerer Name, keine Zahl, negative Werte, Punkt statt Komma, fehlendes Datum
- Automatisches Speichern als JSON-Datei beim Hinzufügen, Bearbeiten und Entfernen von Verträgen
- Verständliche Fehlermeldung, falls das Speichern fehlschlägt
- Automatisches Laden der gespeicherten Verträge beim Programmstart
- Verständliche Fehlermeldung, falls die gespeicherte Datei beschädigt ist (App startet trotzdem)

## Technologien

- C#
- WPF (XAML)
- .NET 10
- Visual Studio 2026
- Git/GitHub

## Roadmap

- [x] Verträge hinzufügen und entfernen
- [x] Doppelte Verträge verhindern
- [x] Anzahl der Verträge anzeigen
- [x] Eigene Klasse `Vertrag` mit Name, Anbieter und monatlichen Kosten
- [x] Liste zeigt Name, Anbieter und Kosten (Euro-Format)
- [x] Einfache Eingabeprüfung im Formular
- [x] Vertragsbeginn erfassen
- [x] Mindestlaufzeit und Kündigungsfrist erfassen
- [x] Kündigungsfrist anzeigen („kündigen bis“)
- [x] Gesamtkosten pro Monat anzeigen (LINQ)
- [x] Verträge als JSON-Datei speichern (mit Fehlerbehandlung)
- [x] Verträge beim Start laden (mit Fehlerbehandlung)
- [x] Kategorie pro Vertrag (feste Auswahl als enum, in JSON als Wort gespeichert)
- [ ] Umbau auf MVVM-Architektur
- [x] ViewModel mit Vertragsliste (ObservableCollection), Anzeige per Binding
- [x] Gesamtkosten und Anzahl werden im ViewModel berechnet und per Binding angezeigt (INotifyPropertyChanged)
- [x] Ausgewählter Vertrag im ViewModel (SelectedItem-Binding), Anzeige in einer Seitenleiste
- [x] Notiz pro Vertrag in der Seitenleiste
- [x] Verträge bearbeiten (mit Sicherheitsabfrage)
- [x] Speichern und Laden im ViewModel, erster Command für „Notiz speichern“ (ICommand, RelayCommand)
- [ ] Eingabevalidierung direkt am Eingabefeld
- [ ] Unit-Tests mit xUnit
- [ ] Einheitliches Design und Screenshots
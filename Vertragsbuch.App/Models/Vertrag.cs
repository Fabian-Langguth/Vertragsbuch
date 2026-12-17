using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Vertragsbuch.App.Models
{
    public class Vertrag
    {
        public string Name { get; set; } = string.Empty;
        public string Anbieter { get; set; } = string.Empty;
        public string Notiz {  get; set; } = string.Empty; // freier Text zum Vertrag, Startwert leer, damit alte Verträge ohne Notiz nicht null haben
        public decimal MonatlicheKosten { get; set; }
        public DateTime Vertragsbeginn { get; set; }
        public int MindestlaufzeitMonate { get; set; }
        public int KuendigungsfristMonate { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))] // speichert die Kategorie als Wort statt als Zahl
        public Kategorie Kategorie { get; set; } // Typ Enum Kategorie ohne Zuweisung automatisch Position 0

        [JsonIgnore]
        public DateTime Vertragsende
        {
            get
            {
                return Vertragsbeginn.AddMonths(MindestlaufzeitMonate);
            }
        }

        [JsonIgnore]
        public DateTime KuendigenBis
        {
            get
            {
                return Vertragsende.AddMonths(-KuendigungsfristMonate);
            }
        }
    }
}

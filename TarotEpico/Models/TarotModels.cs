namespace TarotEpico.Models
{
    public class TarotCard
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Numeral { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty; // Emoji o ícono arcano
        public string Element { get; set; } = string.Empty;
        public string UprightMeaning { get; set; } = string.Empty;
        public string ReversedMeaning { get; set; } = string.Empty;
        public string AuraColor { get; set; } = "#d4af37"; // Color épico del resplandor
    }

    public class DrawnCardResult
    {
        public TarotCard Card { get; set; } = new();
        public bool IsReversed { get; set; }
        public string Position { get; set; } = string.Empty; // Ej: "Pasado", "Presente", "Futuro"
    }
}
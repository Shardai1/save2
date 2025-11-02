namespace WaterTrackerBlazor.Models
{
    public class WaterIntake
    {
        public int Id { get; set; }
        public int Amount { get; set; }
        public DateTime DateTime { get; set; } = DateTime.Now;
        public DrinkType Type { get; set; }
        public string? Note { get; set; }
    }

    public enum DrinkType
    {
        Water,      // Чистая вода
        Tea,        // Чай
        Coffee,     // Кофе
        Juice,      // Сок
        Other       // Другое
    }
}
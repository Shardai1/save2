namespace WaterTrackerBlazor.Models
{
    public class UserSettings
    {
        public string Gender { get; set; } = "male";
        public int Weight { get; set; } = 70;
        public string BodyType { get; set; } = "normal";
        public int DailyGoal { get; set; } = 2000;
        public int GlassSize { get; set; } = 250;
        public string CurrentTheme { get; set; } = "default";
        public bool AutoTheme { get; set; } = true;
    }
}
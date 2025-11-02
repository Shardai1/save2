namespace WaterTrackerBlazor.Models
{
    public class UserProfile
    {
        public string Name { get; set; } = "Пользователь";
        public int DailyGoal { get; set; } = 2000;
        public int Weight { get; set; } = 70;
        public TimeSpan WakeUpTime { get; set; } = new TimeSpan(8, 0, 0);
        public TimeSpan BedTime { get; set; } = new TimeSpan(23, 0, 0);
    }
}
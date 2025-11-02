using WaterTrackerBlazor.Models;

namespace WaterTrackerBlazor.Services
{
    public class WaterTrackerService
    {
        private List<WaterIntake> _intakes = new();
        private UserProfile _userProfile = new();

        public event Action? OnDataChanged;
        public int DailyGoal => _userProfile.DailyGoal;

        public void AddIntake(int amount, DrinkType type = DrinkType.Water, string? note = null)
        {
            _intakes.Add(new WaterIntake
            {
                Id = _intakes.Count + 1,
                Amount = amount,
                Type = type,
                Note = note,
                DateTime = DateTime.Now
            });
            OnDataChanged?.Invoke();
        }

        public int GetTodayTotal() => GetIntakesForDate(DateTime.Today).Sum(i => i.Amount);

        public List<WaterIntake> GetTodayIntakes() => GetIntakesForDate(DateTime.Today);

        private List<WaterIntake> GetIntakesForDate(DateTime date) =>
            _intakes.Where(i => i.DateTime.Date == date.Date).ToList();

        public Dictionary<DateTime, int> GetMonthlyHistory()
        {
            var firstDayOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

            var history = new Dictionary<DateTime, int>();

            for (var date = firstDayOfMonth; date <= lastDayOfMonth; date = date.AddDays(1))
            {
                var dailyTotal = GetIntakesForDate(date).Sum(i => i.Amount);
                history[date] = dailyTotal;
            }

            return history;
        }

        public int GetCurrentStreak()
        {
            var streak = 0;
            var date = DateTime.Today;

            while (date >= DateTime.MinValue)
            {
                var dailyTotal = GetIntakesForDate(date).Sum(i => i.Amount);
                if (dailyTotal >= _userProfile.DailyGoal)
                {
                    streak++;
                    date = date.AddDays(-1);
                }
                else
                {
                    break;
                }
            }

            return streak;
        }

        public int GetBestStreak() => GetCurrentStreak();

        public int GetSuccessfulDaysThisMonth()
        {
            var monthlyHistory = GetMonthlyHistory();
            return monthlyHistory.Count(kv => kv.Value >= _userProfile.DailyGoal && kv.Key <= DateTime.Today);
        }

        public int GetRecommendedIntake() => (int)(_userProfile.Weight * 35);

        public string GetMotivationalMessage()
        {
            var progress = (double)GetTodayTotal() / _userProfile.DailyGoal;
            return progress switch
            {
                < 0.25 => "Начни свой день с стакана воды! 💪",
                < 0.5 => "Продолжай в том же духе! 🚀",
                < 0.75 => "Ты на полпути к цели! 🌟",
                < 1 => "Почти у цели! Осталось совсем немного! 🎯",
                _ => "Отлично! Ты достиг цели! 🎉"
            };
        }

        public UserProfile GetUserProfile() => _userProfile;

        public void UpdateUserProfile(UserProfile profile)
        {
            _userProfile = profile;
            OnDataChanged?.Invoke();
        }

        public void ClearTodayData()
        {
            var today = DateTime.Today;
            _intakes.RemoveAll(i => i.DateTime.Date == today);
            OnDataChanged?.Invoke();
        }
    }
}
using System;

namespace OOP_Module3
{
    public static class ScheduleAnalyzer
    {
        public static string RecommendAction((string day, string weather) info)
        {
            return info switch
            {
                ("Воскресенье", "солнечно") => "Идти гулять",
                ("Воскресенье", _) => "Провести уборку",
                (_, "дождь") => "Пойти готовить",
                (_, "снег") => "Посмотреть фильм",
                _ => "Заняться делами по работе"
            };
        }
    }
}
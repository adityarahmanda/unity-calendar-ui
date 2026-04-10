using System;

namespace CalendarUI
{
    [Serializable]
    public sealed class HolidayData
    {
        public string summary;
        public int day;
        public int month;
        public int year;
    }
}
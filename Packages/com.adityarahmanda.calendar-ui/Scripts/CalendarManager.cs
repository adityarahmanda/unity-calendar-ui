using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CalendarUI
{
    public class CalendarManager : MonoBehaviour
    {
        [SerializeField] private DayOfWeek firstDayOfWeek = DayOfWeek.Monday;
        [SerializeField] private List<DayOfWeek> weeklyDaysOff = new List<DayOfWeek>() { DayOfWeek.Saturday, DayOfWeek.Sunday};
        [SerializeField] private HolidayDatabase holidayDatabase;

        [Header("UI References")]
        [SerializeField] private BaseDayOfWeekUI[] dayOfWeekUis;
        [SerializeField] private BaseDateUI[] dateUis;
        [SerializeField] private HolidayUI holidayUi;
        [SerializeField] private Button prevMonthButton;
        [SerializeField] private Button nextMonthButton;

        private int _shownYear;
        public int ShownYear => _shownYear;
        
        private int _shownMonth;
        public int ShownMonth => _shownMonth;

        private DateTime _selectedDate;
        public DateTime SelectedDate => _selectedDate;
        
        private List<HolidayData> _shownHolidays = new List<HolidayData>();
        public IReadOnlyList<HolidayData> ShownHolidays => _shownHolidays;
        
        public UnityEvent onCalendarUpdated = new UnityEvent();
        public UnityEvent<DateTime> onDateSelected = new UnityEvent<DateTime>();
        
        private void OnEnable()
        {
            if (prevMonthButton != null)
                prevMonthButton.onClick.AddListener(PreviousMonth);
            
            if (nextMonthButton != null)
                nextMonthButton.onClick.AddListener(NextMonth);

            foreach (var dateUi in dateUis)
                dateUi.Button.onClick.AddListener(() => OnDateSelected(dateUi.Date));
        }

        private void OnDisable()
        {
            if (prevMonthButton != null)
                prevMonthButton.onClick.RemoveListener(PreviousMonth);
            
            if (nextMonthButton != null)
                nextMonthButton.onClick.RemoveListener(NextMonth);
            
            foreach (var dateUi in dateUis)
                dateUi.Button.onClick.RemoveAllListeners();
        }

        private void OnDateSelected(DateTime date)
        {
            _selectedDate = date;
            onDateSelected.Invoke(_selectedDate);
        }

        private void Start()
        {
            SetCalendar(DateTime.Now.Year, DateTime.Now.Month);
        }

        public void RefreshUI()
        {
            SetCalendar(_shownYear, _shownMonth);
        }

        public void SetCalendar(int year, int month)
        {
            _shownYear = year;
            _shownMonth = month;

            var temp = new DateTime(year, month, 1);
            var startDay = GetWeekIndex(temp.DayOfWeek);
            var endDay = DateTime.DaysInMonth(temp.Year, temp.Month);
            var today = DateTime.Today;
            _shownHolidays = new List<HolidayData>();

            for (int i = 0; i < 7; i++) // 7 columns (days)
            {
                if (i < 0 || i >= dayOfWeekUis.Length)
                {
                    Debug.Log($"Day Of Week Index {i} is out of range. Make sure the dayOfWeekUis array has enough elements to cover all days of the week.");
                    continue;
                }
                
                var currentDayOfWeek = (DayOfWeek)(((int)firstDayOfWeek + i) % 7);
                var isDayOff = weeklyDaysOff.Contains(currentDayOfWeek);
                dayOfWeekUis[i].Setup(currentDayOfWeek, isDayOff);
            }

            for (int w = 0; w < 6; w++) // 6 rows (weeks)
            {
                for (int i = 0; i < 7; i++) // 7 columns (days)
                {
                    var currentField = (w * 7) + i;
                    if (currentField < 0 || currentField >= dateUis.Length)
                    {
                        Debug.Log(
                            $"Current Field {currentField} is out of range. Make sure the dateUis array has enough elements to cover all calendar fields.");
                        continue;
                    }

                    var date = new DateTime(year, month, 1).AddDays(currentField - startDay);
                    var dayMode = (currentField < startDay || currentField - startDay >= endDay)
                        ? CalendarDayMode.Disabled
                        : CalendarDayMode.Normal;
                    if (date.Day == today.Day && date.Month == today.Month && date.Year == today.Year)
                        dayMode = CalendarDayMode.Current;
                    var isDayOff = weeklyDaysOff.Contains(date.DayOfWeek);

                    if (holidayDatabase != null)
                    {
                        var holidayData = holidayDatabase.GetHolidayData(date);
                        if (holidayData != null)
                        {
                            if (date.Month == _shownMonth)
                                _shownHolidays.Add(holidayData);
                            isDayOff = true;
                        }
                    }

                    dateUis[currentField].Setup(date, dayMode, isDayOff);
                }
            }
            
            if (holidayUi != null)
                holidayUi.Setup(_shownHolidays);
            
            onCalendarUpdated?.Invoke();
        }
        
        private int GetWeekIndex(DayOfWeek day)
        {
            return ((int)day - (int)firstDayOfWeek + 7) % 7;
        }

        public void PreviousMonth()
        {
            if (_shownMonth != 1)
                SetCalendar(_shownYear, _shownMonth - 1);
            else
                SetCalendar(_shownYear - 1, 12);
        }

        public void NextMonth()
        {
            if (_shownMonth != 12)
                SetCalendar(_shownYear, _shownMonth + 1);
            else
                SetCalendar(_shownYear + 1, 1);
        }

        public void UpdateHolidayDatabase(bool refreshCalendar = true)
        {
            if (holidayDatabase == null) return;
            holidayDatabase.FetchHolidayDataFromGoogleCalendar();
            if (refreshCalendar)
                RefreshUI();
        }
    }
    
    public enum CalendarDayMode
    {
        Disabled = 0,
        Current,
        Normal
    }
}

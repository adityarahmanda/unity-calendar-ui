using System;
using System.Collections.Generic;
using UnityEngine;

namespace CalendarUI
{
    [CreateAssetMenu(fileName = "HolidayDatabase", menuName = "LZY/Calendar/Holiday Database", order = 1)]
    public class HolidayDatabase : ScriptableObject
    {
        [SerializeField] private string googleClientId;
        [SerializeField] private string googleClientSecret;
        [SerializeField] private int selectedHolidayCalendarId;
        [SerializeField] private string holidayCalendarId = "en.usa.official#holiday@group.v.calendar.google.com";
        [SerializeField] private List<HolidayData> holidayDataList = new List<HolidayData>();
        
        public void FetchHolidayDataFromGoogleCalendar()
        {
            var resultList = GoogleCalendarHolidayFetcher.Fetch(googleClientId, googleClientSecret, holidayCalendarId);
            if (resultList.Count == 0) return;
            
            holidayDataList = new List<HolidayData>();
            foreach (var data in resultList)
            {
                if (!DateTime.TryParse(data.StartDate, out var date)) continue;
                
                holidayDataList.Add(new HolidayData()
                {
                    summary = data.Summary,
                    day = date.Day,
                    month = date.Month,
                    year = date.Year
                });
            }
        }
        
        public HolidayData GetHolidayData(DateTime date)
        {
            foreach (var holidayData in holidayDataList)
            {
                if (date.Day == holidayData.day && date.Month == holidayData.month && date.Year == holidayData.year)
                    return holidayData;
            }
            return null;
        }
        
        public string GetHolidaySummary(DateTime date)
        {
            return GetHolidayData(date)?.summary;
        }
        
        public bool IsHoliday(DateTime date)
        {
            return GetHolidayData(date) != null;
        }
    }
}
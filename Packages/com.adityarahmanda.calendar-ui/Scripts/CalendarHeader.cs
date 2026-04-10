using System;
using TMPro;
using UnityEngine;

namespace CalendarUI
{
    public class CalendarHeader : MonoBehaviour
    {
        [SerializeField] private CalendarManager calendarManager;
        [SerializeField] private TextMeshProUGUI monthAndYearText;
        
        private void Awake()
        {
            calendarManager.onCalendarUpdated.AddListener(OnCalendarUpdated);
        }

        private void OnCalendarUpdated()
        {
            var temp = new DateTime(calendarManager.ShownYear, calendarManager.ShownMonth, 1);
            monthAndYearText.text = temp.ToString("MMMM") + " " + temp.ToString("yyyy");
        }
    }
}
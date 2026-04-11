using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CalendarUI
{
    public class DateUI : BaseDateUI
    {
        [SerializeField] private GameObject currentDateIndicator;
        [SerializeField] private Color dateDefaultColor = Color.black;
        [SerializeField] private Color dateDayOffColor = Color.red;
        [SerializeField] private Button button;
        public override Button Button => button;
        
        [Header("Date Information UI Elements")]
        [SerializeField] private TextMeshProUGUI dateText;
        
        private CalendarDayMode _calendarDayMode; 
        private DateTime _date;
        public override DateTime Date => _date;

        public override void Setup(DateTime date, CalendarDayMode calendarDayMode, bool isDayOff)
        {
            _date = date;
            _calendarDayMode = calendarDayMode;
            dateText.text = date.Day.ToString();
            ColorUtility.TryParseHtmlString("#dfdfdf", out var disabledDateColor);

            if (_calendarDayMode == CalendarDayMode.Disabled)
            {
                dateText.color = disabledDateColor;
                button.interactable = false;
                currentDateIndicator.SetActive(false);
            }
            else
            {
                dateText.color = isDayOff ? dateDayOffColor : dateDefaultColor;
                button.interactable = true;
                currentDateIndicator.SetActive(_calendarDayMode == CalendarDayMode.Current);
            }
        }
    }
}
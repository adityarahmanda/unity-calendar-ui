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
        [SerializeField] private Image backgroundImage;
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
            
            if (_calendarDayMode == CalendarDayMode.Disabled)
            {
                backgroundImage.color = Color.gray;
                button.interactable = false;
                currentDateIndicator.SetActive(false);
            }
            else if (_calendarDayMode == CalendarDayMode.Current)
            {
                backgroundImage.color = Color.white;
                button.interactable = true;
                currentDateIndicator.SetActive(true);
            }
            else
            {
                gameObject.GetComponent<Image>().color = Color.white;
                gameObject.GetComponent<Button>().interactable = true;
                currentDateIndicator.SetActive(false);
            }
            
            dateText.color = isDayOff ? dateDayOffColor : dateDefaultColor;
        }
    }
}
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CalendarUI
{
    public class DayOfWeekUI : BaseDayOfWeekUI
    {
        [SerializeField] private TextMeshProUGUI dayOfWeekText;
        [SerializeField] private Color dayDefaultColor = Color.black;
        [SerializeField] private Color dayOffColor = Color.red;
        
        public override void Setup(DayOfWeek dayOfWeek, bool isDayOff)
        {
            dayOfWeekText.text = dayOfWeek.ToString().Substring(0, 3);
            dayOfWeekText.color = isDayOff ? dayOffColor : dayDefaultColor;
        }
    }
}
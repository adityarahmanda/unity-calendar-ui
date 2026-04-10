using System;
using UnityEngine;
using UnityEngine.UI;

namespace CalendarUI
{
    public abstract class BaseDateUI : MonoBehaviour
    {
        public abstract void Setup(DateTime date, CalendarDayMode calendarDayMode, bool isDayOff);
        public abstract DateTime Date { get; }
        public abstract Button Button { get; }
    }
}
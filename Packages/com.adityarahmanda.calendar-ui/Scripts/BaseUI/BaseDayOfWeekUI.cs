using System;
using UnityEngine;

namespace CalendarUI
{
    public abstract class BaseDayOfWeekUI : MonoBehaviour
    {
        public abstract void Setup(DayOfWeek dayOfWeek, bool isDayOff);
    }
}
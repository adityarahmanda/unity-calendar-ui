using System.Collections.Generic;
using UnityEngine;

namespace CalendarUI
{
    public abstract class BaseHolidayUI : MonoBehaviour
    {
        public abstract void Setup(List<HolidayData> holidays);
    }
}
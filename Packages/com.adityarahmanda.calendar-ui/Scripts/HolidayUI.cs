using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace CalendarUI
{
    public class HolidayUI : BaseHolidayUI
    {
        [SerializeField] private RectTransform holidayTextContainer;
        [SerializeField] private TextMeshProUGUI holidayTextPrefab;
        
        private List<TextMeshProUGUI> _holidayTexts = new List<TextMeshProUGUI>();
        
        public override void Setup(List<HolidayData> holidays)
        {
            ClearHolidayTexts();
            foreach (var holiday in holidays)
            {
                var holidayText = Instantiate(holidayTextPrefab, holidayTextContainer);
                holidayText.text = $"{holiday.day} - {holiday.summary}";
                _holidayTexts.Add(holidayText);
            }
        }

        private void ClearHolidayTexts()
        {
            foreach (var holidayText in _holidayTexts)
                Destroy(holidayText.gameObject);
            _holidayTexts.Clear();
        }
    }
}
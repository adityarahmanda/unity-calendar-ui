using System.Linq;
using UnityEditor;
using UnityEngine;

namespace CalendarUI.Editor
{
    [CustomEditor(typeof(HolidayDatabase))]
    public class HolidayDatabaseEditor : UnityEditor.Editor
    {
        private SerializedProperty googleClientIdProp;
        private SerializedProperty googleClientSecretProp;
        private SerializedProperty selectedHolidayCalendarIdProp;
        private SerializedProperty holidayCalendarIdProp;
        private SerializedProperty holidayDataListProp;

        private void OnEnable()
        {
            googleClientIdProp = serializedObject.FindProperty("googleClientId");
            googleClientSecretProp = serializedObject.FindProperty("googleClientSecret");
            selectedHolidayCalendarIdProp = serializedObject.FindProperty("selectedHolidayCalendarId");
            holidayCalendarIdProp = serializedObject.FindProperty("holidayCalendarId");
            holidayDataListProp = serializedObject.FindProperty("holidayDataList");
        }

        public override void OnInspectorGUI()
        {
            HolidayDatabase db = (HolidayDatabase)target;
            serializedObject.Update();
            
            DrawTutorialSection();
            EditorGUILayout.Space(10);
            DrawHolidayDataAndFetcher(db);

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawTutorialSection()
        {
            GUIStyle richTextStyle = new GUIStyle(EditorStyles.label)
            {
                richText = true,
                wordWrap = true
            };
            
            EditorGUILayout.LabelField("<b>Google Calendar Integration</b>", richTextStyle);
            EditorGUILayout.LabelField("Follow these steps once to connect Unity with Google Calendar:", richTextStyle);
            EditorGUILayout.LabelField("<b>1. Create Google Cloud Project</b>", richTextStyle);
            EditorGUILayout.LabelField("• Open Google Cloud Console", richTextStyle);
            if (GUILayout.Button("Open Google Cloud Console"))
                Application.OpenURL("https://console.cloud.google.com/");
            EditorGUILayout.LabelField("• Create a new project", richTextStyle);
            EditorGUILayout.LabelField("<b>2. Enable Calendar API</b>", richTextStyle);
            EditorGUILayout.LabelField("• APIs & Services → Library → Enable Google Calendar API", richTextStyle);
            EditorGUILayout.LabelField("<b>3. Create OAuth Client ID</b>", richTextStyle);
            EditorGUILayout.LabelField("• APIs & Services → Credentials → Create Credentials → OAuth Client ID", richTextStyle);
            EditorGUILayout.LabelField("• Choose <b>Desktop App</b> and download the JSON.", richTextStyle);
            EditorGUILayout.LabelField("<b>4. Copy credentials below</b>", richTextStyle);
            EditorGUILayout.PropertyField(googleClientIdProp);
            EditorGUILayout.PropertyField(googleClientSecretProp);
        }

        private void DrawHolidayDataAndFetcher(HolidayDatabase db)
        {
            EditorGUILayout.LabelField("Holiday Data", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            
            selectedHolidayCalendarIdProp.intValue = EditorGUILayout.Popup("Holiday Calendar Id Selector", selectedHolidayCalendarIdProp.intValue, GoogleHolidayCalendarId.CalendarList.Select(c => c.Name).ToArray());
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(db, "Select Holiday Calendar Id");
                string id = GoogleHolidayCalendarId.CalendarList[selectedHolidayCalendarIdProp.intValue].Id;
                holidayCalendarIdProp.stringValue = id;
                EditorUtility.SetDirty(db);
            }
            
            EditorGUILayout.PropertyField(holidayCalendarIdProp);
            EditorGUILayout.PropertyField(holidayDataListProp, true);
            
            bool hasCredentials = !string.IsNullOrEmpty(googleClientIdProp.stringValue) && !string.IsNullOrEmpty(googleClientSecretProp.stringValue);
            string infoMessage = "By default, Holiday data included in this asset ends in 2026. Click the button below to fetch the latest holiday data from Google Calendar.";
            string warningMessage = "By default, Holiday data included in this asset ends in 2026. To fetch the latest holiday data from Google Calendar, please provide your Google Client ID and Secret in the fields above.";
            EditorGUILayout.HelpBox(hasCredentials ? infoMessage : warningMessage, hasCredentials ? MessageType.Info : MessageType.Warning);
            
            EditorGUI.BeginDisabledGroup(!hasCredentials);
            if (GUILayout.Button("Fetch Latest Holiday Data From Google Calendar"))
            {
                db.FetchHolidayDataFromGoogleCalendar();
                EditorUtility.SetDirty(db);
            }
            EditorGUI.EndDisabledGroup();
        }
    }
}
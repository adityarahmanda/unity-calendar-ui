using System.Collections.Generic;
using System.IO;
using System.Threading;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Http;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using UnityEngine;

namespace CalendarUI
{
    public static class GoogleCalendarHolidayFetcher
    {
        public static List<FetchedHolidayData> Fetch(string googleClientId, string googleClientSecret, string holidayCalendarId)
        {
            CalendarService calendarService = new CalendarService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = (IConfigurableHttpClientInitializer)AuthenticateGoogleUser(googleClientId, googleClientSecret),
                ApplicationName = "Calendar UI - Holiday Data Fetcher"
            });

            EventsResource.ListRequest request = calendarService.Events.List(holidayCalendarId);
            Events events = request.Execute();
            
            List<FetchedHolidayData> holidayDataList = new List<FetchedHolidayData>();
            if (events.Items != null)
            {
                foreach (var ev in events.Items)
                {
                    holidayDataList.Add(new FetchedHolidayData()
                    {
                        Summary = ev.Summary,
                        StartDate = ev.Start.Date,
                        EndDate = ev.End.Date
                    });
                }
            }

            return holidayDataList;
        }
        
        private static UserCredential AuthenticateGoogleUser(string googleClientId, string googleClientSecret)
        {
            UserCredential result = GoogleWebAuthorizationBroker.AuthorizeAsync(new ClientSecrets()
                {
                    ClientId = googleClientId,
                    ClientSecret = googleClientSecret
                }, (IEnumerable<string>)new string[1]
                {
                    CalendarService.Scope.CalendarEvents
                }, "user", CancellationToken.None, (IDataStore)new FileDataStore(GetCredentialSaveDirectory(), true))
                .Result;
            Debug.Log((object)("Credential file saved to: " + GetCredentialSaveDirectory()));
            return result;
        }

        private static string GetCredentialSaveDirectory()
        {
            string path = Path.Combine(Application.dataPath, "GoogleCalendarCredentials");
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            return path;
        }
    }
    
    public struct FetchedHolidayData
    {
        public string Summary;
        public string StartDate;
        public string EndDate;
    }
}

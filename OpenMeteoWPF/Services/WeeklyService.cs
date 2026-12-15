using OpenMeteoWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace OpenMeteoWPF.Services
{
    public static class WeeklyService
    {
        public static HttpClient client = new HttpClient();
        public static async Task<WeeklyForecast> GetWeekly(String url)
        {
            try
            {
                WeeklyForecast data = await client.GetFromJsonAsync<WeeklyForecast>(url);
                return data;
            }
            catch (OperationCanceledException ex)
            {
                return null;
            }
        }
    }
}

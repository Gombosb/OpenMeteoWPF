using OpenMeteoWPF.Models;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace OpenMeteoWPF.Services
{
    public static class NapszakService
    {
        public static HttpClient client = new HttpClient();

        public static async Task<NapszakAdat?> GetNapszak(string url)
        {
            try
            {
                NapszakAdat? data = await client.GetFromJsonAsync<NapszakAdat>(url);
                return data;
            }
            catch (OperationCanceledException ex)
            {
                Console.WriteLine("Operation canceled: " + ex.Message);
                return null;
            }
        }
    }
}
using OpenMeteoWPF.Models;
using OpenMeteoWPF.Services;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OpenMeteoWPF
{
    public partial class MainWindow : Window
    {
        Hetnapos? hetnapos = null;
        NapszakAdat? napszakAdat = null;
        HttpClient client = new HttpClient();
        String url = "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&hourly=temperature_2m,precipitation&daily=sunrise,sunset&timezone=auto";

        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
        }

        private async void LoadOpenMeteo()
        {
            hetnapos = await HetnaposService.GetWeekly(url);
            napszakAdat = await NapszakService.GetNapszak(url);

            if (hetnapos?.hourly != null)
            {
                List<string> napok = new List<string>();
                ora.Items.Clear();
                foreach (var d in hetnapos.hourly.time)
                {
                    napok.Add(d.Split("T")[0]);
                    if (!ora.Items.Contains(d.Split("T")[1]))
                    {
                        ora.Items.Add(d.Split("T")[1]);
                    }
                }
                nap.ItemsSource = napok.Distinct().ToList();
                nap.SelectedIndex = 0;
                ora.SelectedIndex = 0;
                GetHo();
            }
        }

        private void GetHo()
        {
            if (hetnapos?.hourly != null && nap.SelectedIndex >= 0 && ora.SelectedIndex >= 0)
            {
                try
                {
                    int index = nap.SelectedIndex * 24 + ora.SelectedIndex;
                    fok.Content = hetnapos.hourly.temperature_2m[index] + "°C";
                    csapadek.Content = hetnapos.hourly.precipitation[index] + "mm";
                    ChangeNapszak(index, napszakAdat);
                }
                catch (IndexOutOfRangeException)
                {
                }
            }
        }

        private void napChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }

        private void oraChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }

        private void ChangeNapszak(int hourlyIndex, NapszakAdat? napszakAdat)
        {
            if (napszakAdat?.daily == null || hetnapos?.hourly == null || nap.SelectedIndex < 0)
                return;

            int napIndex = nap.SelectedIndex;
            string napkelteStr = napszakAdat.daily.sunrise[napIndex];
            string napnyugtaStr = napszakAdat.daily.sunset[napIndex];

            napkelLabel.Content = "Napkelte: " + napkelteStr.Split("T")[1];
            napnyugLabel.Content = "Napnyugta: " + napnyugtaStr.Split("T")[1];

            DateTime aktualisIdo = DateTime.Parse(hetnapos.hourly.time[hourlyIndex]);
            DateTime napkelte = DateTime.Parse(napkelteStr);
            DateTime napnyugta = DateTime.Parse(napnyugtaStr);

            if (aktualisIdo >= napkelte && aktualisIdo <= napnyugta)
            {
                napszak.Fill = Brushes.Yellow;
            }
            else
            {
                napszak.Fill = Brushes.Black;
            }
        }
    }
}
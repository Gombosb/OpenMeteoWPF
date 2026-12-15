using OpenMeteoWPF.Models;
using OpenMeteoWPF.Services;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Services = OpenMeteoWPF.Services;

namespace OpenMeteoWPF
{
    public partial class MainWindow : Window
    {
        Hetnapos hetnapos = null;
        HttpClient client = new HttpClient();
        String url = "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&hourly=temperature_2m,precipitation";
        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
        }

        private async void LoadOpenMeteo()
        {
             hetnapos = await HetnaposService.GetWeekly(url);
            if (hetnapos != null)
            {
                List<string> napok = new List<string>();
                foreach (var d in hetnapos.hourly.time)
                {
                    napok.Add(d.Split("T")[0]);
                    ora.Items.Add(d.Split("T")[1]);
                }
                nap.ItemsSource = napok.Distinct().ToList();
                nap.SelectedIndex = 0;
                ora.SelectedIndex = 0;
                GetHo();

            }
            //MessageBox.Show("Hajnali hő:" + data.hourly.temperature_2m[0]);
        }

        private void GetHo()
        {
            if(hetnapos != null && nap.SelectedIndex >= 0 && ora.SelectedIndex >=0)
            {
                try
                {
                    int index = nap.SelectedIndex * 24 + ora.SelectedIndex;
                    fok.Content = hetnapos.hourly.temperature_2m[index] + "°C";
                    csapadek.Content = hetnapos.hourly.temperature_2m[index] + "mm";
                }
                catch (IndexOutOfRangeException ex)
                {
                    
                }
            }
        }

        private void napChanged (object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }

        private void oraChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }
    }
}
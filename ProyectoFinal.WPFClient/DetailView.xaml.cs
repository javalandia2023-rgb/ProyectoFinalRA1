using Newtonsoft.Json;
using ProyectoFinal.Domain.Entities;
using ProyectoFinal.WPFClient.ViewModels;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ProyectoFinal.WPFClient
{
    public partial class DetailView : UserControl
    {
        public DetailView(int id = 0)
        {
            InitializeComponent();

            // Obtenemos el ViewModel
            var vm = DataContext as DetailViewModel;

            if (vm != null)
            {
                // Nos suscribimos al evento GuardadoExitoso
                vm.GuardadoExitoso += () =>
                {
                    // Al guardar, volvemos a la Vista Master
                    var mainWindow = Window.GetWindow(this) as MainWindow;
                    mainWindow?.ShowView(new MasterView());
                };

                if (id > 0)
                {
                    // Si hay ID, es edición: le pasamos el ID al ViewModel y cargamos los datos
                    vm.VehiculoId = id;
                    _ = CargarVehiculoAsync(id, vm);
                }
            }
        }

        private async Task CargarVehiculoAsync(int id, DetailViewModel vm)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Session.Token);

            var response = await client.GetAsync($"http://localhost:5168/api/Vehiculo/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var settings = new JsonSerializerSettings();
                settings.Converters.Add(new VehiculoConverter());
                var vehiculo = JsonConvert.DeserializeObject<Vehiculo>(json, settings);

                if (vehiculo != null)
                {
                    // Llenamos el ViewModel (los TextBox se actualizan solos por el Binding)
                    vm.Marca = vehiculo.Marca;
                    vm.Modelo = vehiculo.Modelo;
                    vm.Precio = vehiculo.Precio.ToString();
                    vm.TipoCombustible = vehiculo.TipoCombustible;
                }
            }
        }
    }
}
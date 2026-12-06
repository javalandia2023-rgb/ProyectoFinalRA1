using System;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using ProyectoFinal.Domain.Entities;
using ProyectoFinal.WPFClient.Commands;

namespace ProyectoFinal.WPFClient.ViewModels
{
    public class DetailViewModel : INotifyPropertyChanged
    {
        // Propiedad para saber si estamos editando (ID > 0) o creando (ID = 0)
        public int VehiculoId { get; set; } = 0;

        // Evento para avisar a la Vista de que se ha guardado con éxito
        public event Action? GuardadoExitoso;

        private string _marca = string.Empty;
        public string Marca
        {
            get => _marca;
            set { _marca = value; OnPropertyChanged(nameof(Marca)); }
        }

        private string _modelo = string.Empty;
        public string Modelo
        {
            get => _modelo;
            set { _modelo = value; OnPropertyChanged(nameof(Modelo)); }
        }

        private string _precio = "0";
        public string Precio
        {
            get => _precio;
            set { _precio = value; OnPropertyChanged(nameof(Precio)); }
        }

        private string _tipoCombustible = string.Empty;
        public string TipoCombustible
        {
            get => _tipoCombustible;
            set { _tipoCombustible = value; OnPropertyChanged(nameof(TipoCombustible)); }
        }

        public RelayCommand GuardarCommand { get; }

        public DetailViewModel()
        {
            GuardarCommand = new RelayCommand(async () => await GuardarVehiculoAsync());
        }

        private async Task GuardarVehiculoAsync()
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Session.Token);

            var vehiculo = new Coche
            {
                Id = this.VehiculoId,
                Marca = this.Marca,
                Modelo = this.Modelo,
                Precio = decimal.TryParse(this.Precio, out var p) ? p : 0,
                TipoCombustible = this.TipoCombustible
            };

            try
            {
                HttpResponseMessage response;

                if (VehiculoId > 0)
                {
                    // Si hay ID, es una EDICIÓN (PUT)
                    response = await client.PutAsJsonAsync($"http://localhost:5168/api/Vehiculo/{VehiculoId}", vehiculo);
                }
                else
                {
                    // Si no hay ID, es una CREACIÓN (POST)
                    response = await client.PostAsJsonAsync("http://localhost:5168/api/Vehiculo", vehiculo);
                }

                if (response.IsSuccessStatusCode)
                {
                    if (VehiculoId > 0)
                        MessageBox.Show("Registro modificado correctamente.");
                    else
                        MessageBox.Show("Vehículo creado correctamente.");

                    // Disparar el evento para que la vista vuelva a la Master
                    GuardadoExitoso?.Invoke();
                }
                else
                {
                    MessageBox.Show("Error al guardar el vehículo.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
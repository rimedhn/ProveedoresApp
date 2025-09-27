using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProveedoresApp.Models;
using ProveedoresApp.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace ProveedoresApp.ViewModels
{
    public partial class ProveedoresViewModel : ObservableObject
    {
        private readonly ProveedorService _service;

        [ObservableProperty]
        ObservableCollection<Proveedor> proveedores = new();

        [ObservableProperty]
        Proveedor proveedorSeleccionado;

        [ObservableProperty]
        string nombre, razonSocial, telefono, email, direccion;

        public ProveedoresViewModel()
        {
            _service = new ProveedorService();
            Task.Run(() => CargarProveedores());
        }

        [RelayCommand]
        async Task CargarProveedores()
        {
            var lista = await _service.GetProveedoresAsync();
            Proveedores.Clear();
            foreach (var p in lista)
                Proveedores.Add(p);
        }

        private bool EsEmailValido(string email)
        {
            return Regex.IsMatch(email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private bool EsTelefonoValido(string telefono)
        {
            return Regex.IsMatch(telefono ?? "", @"^\d{7,15}$");
        }

        [RelayCommand]
        async Task AgregarProveedor()
        {
            if (string.IsNullOrWhiteSpace(Nombre?.Trim()) ||
                string.IsNullOrWhiteSpace(RazonSocial?.Trim()) ||
                string.IsNullOrWhiteSpace(Email?.Trim()) ||
                string.IsNullOrWhiteSpace(Telefono?.Trim()))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Todos los campos obligatorios deben estar completos.", "OK");
                return;
            }

            if (!EsEmailValido(Email?.Trim()))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Ingrese un correo electrónico válido.", "OK");
                return;
            }

            if (!EsTelefonoValido(Telefono?.Trim()))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Ingrese un número de teléfono válido (solo dígitos, mínimo 7 y máximo 15).", "OK");
                return;
            }

            var proveedor = new Proveedor
            {
                Nombre = Nombre?.Trim(),
                RazonSocial = RazonSocial?.Trim(),
                Telefono = Telefono?.Trim(),
                Email = Email?.Trim(),
                Direccion = Direccion?.Trim()
            };
            await _service.AddProveedorAsync(proveedor);
            await CargarProveedores();
            LimpiarCampos();
        }

        [RelayCommand]
        async Task EditarProveedor()
        {
            if (ProveedorSeleccionado == null)
                return;

            if (string.IsNullOrWhiteSpace(Nombre?.Trim()) ||
                string.IsNullOrWhiteSpace(RazonSocial?.Trim()) ||
                string.IsNullOrWhiteSpace(Email?.Trim()) ||
                string.IsNullOrWhiteSpace(Telefono?.Trim()))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Todos los campos obligatorios deben estar completos.", "OK");
                return;
            }

            if (!EsEmailValido(Email?.Trim()))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Ingrese un correo electrónico válido.", "OK");
                return;
            }

            if (!EsTelefonoValido(Telefono?.Trim()))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Ingrese un número de teléfono válido (solo dígitos, mínimo 7 y máximo 15).", "OK");
                return;
            }

            ProveedorSeleccionado.Nombre = Nombre?.Trim();
            ProveedorSeleccionado.RazonSocial = RazonSocial?.Trim();
            ProveedorSeleccionado.Telefono = Telefono?.Trim();
            ProveedorSeleccionado.Email = Email?.Trim();
            ProveedorSeleccionado.Direccion = Direccion?.Trim();
            await _service.UpdateProveedorAsync(ProveedorSeleccionado);
            await CargarProveedores();
            LimpiarCampos();
        }

        [RelayCommand]
        async Task EliminarProveedor()
        {
            if (ProveedorSeleccionado == null)
                return;
            await _service.DeleteProveedorAsync(ProveedorSeleccionado);
            await CargarProveedores();
            LimpiarCampos();
        }

        partial void OnProveedorSeleccionadoChanged(Proveedor value)
        {
            if (value != null)
            {
                Nombre = value.Nombre ?? string.Empty;
                RazonSocial = value.RazonSocial ?? string.Empty;
                Telefono = value.Telefono ?? string.Empty;
                Email = value.Email ?? string.Empty;
                Direccion = value.Direccion ?? string.Empty;
            }
        }

        void LimpiarCampos()
        {
            Nombre = RazonSocial = Telefono = Email = Direccion = string.Empty;
            ProveedorSeleccionado = null;
        }
    }
}

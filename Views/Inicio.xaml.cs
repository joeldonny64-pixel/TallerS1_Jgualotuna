using System.Linq;
using TallerS1_Jgualotuna.Models;
using TallerS1_Jgualotuna.Services;

namespace TallerS1_Jgualotuna.Views
{
    public partial class Inicio : ContentPage
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            var usuario = new Usuario
            {
                Identificacion = txtIdentificacion.Text?.Trim(),
                Nombres = txtNombres.Text?.Trim(),
                Apellidos = txtApellidos.Text?.Trim(),
                Correo = txtCorreo.Text?.Trim(),
                ConfirmarCorreo = txtConfirmarCorreo.Text?.Trim()
            };

            if (string.IsNullOrEmpty(usuario.Identificacion) ||
                string.IsNullOrEmpty(usuario.Nombres) ||
                string.IsNullOrEmpty(usuario.Apellidos) ||
                string.IsNullOrEmpty(usuario.Correo) ||
                string.IsNullOrEmpty(usuario.ConfirmarCorreo))
            {
                await DisplayAlert("Error", "Todos los campos son obligatorios.", "OK");
                return;
            }

            if (!usuario.Identificacion.All(char.IsDigit))
            {
                await DisplayAlert("Error", "La identificación debe tener solo números.", "OK");
                return;
            }

            if (usuario.Correo != usuario.ConfirmarCorreo)
            {
                await DisplayAlert("Error", "Los correos no coinciden.", "OK");
                return;
            }

            string datos = $"Identificación: {usuario.Identificacion}\n" +
                           $"Nombre: {usuario.Nombres} {usuario.Apellidos}\n" +
                           $"Correo: {usuario.Correo}\n";

            await ArchivoService.GuardarAsync(datos);
            await DisplayAlert("Éxito", "Datos guardados correctamente.", "OK");

            txtIdentificacion.Text = "";
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtCorreo.Text = "";
            txtConfirmarCorreo.Text = "";
        }
    }
}

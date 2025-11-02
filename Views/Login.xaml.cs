namespace TallerS1_Jgualotuna.Views
{
    public partial class Login : ContentPage
    {
        public Login()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text?.Trim();
            string contrasena = txtContrasena.Text?.Trim();

            // ✅ Credenciales válidas (puedes cambiarlas)
            string usuarioValido = "uisrael";
            string contrasenaValida = "12345";

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
            {
                lblMensaje.Text = "Ingrese usuario y contraseña.";
                lblMensaje.IsVisible = true;
                return;
            }

            if (usuario.Equals(usuarioValido, StringComparison.OrdinalIgnoreCase) &&
                contrasena == contrasenaValida)
            {
                // Limpia mensaje y navega al formulario principal
                lblMensaje.IsVisible = false;
                await Navigation.PushAsync(new Inicio());
            }
            else
            {
                lblMensaje.Text = "Credenciales incorrectas.";
                lblMensaje.IsVisible = true;
            }
        }
    }
}

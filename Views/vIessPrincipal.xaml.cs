using Microsoft.Maui.Controls;

namespace lgavidiaS2.Views
{
    public partial class vIessPrincipal : ContentPage
    {
        public string UsuarioConectado { get; set; } = "";
        bool _welcomeShown;

        public vIessPrincipal()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (!_welcomeShown && !string.IsNullOrWhiteSpace(UsuarioConectado))
            {
                _welcomeShown = true;
                lblBienvenida.Text = $"Bienvenido, {UsuarioConectado}";
                MainThread.BeginInvokeOnMainThread(async () =>
                    await DisplayAlert("Bienvenido", $"Hola, {UsuarioConectado}!", "OK"));
            }
        }
    }
}

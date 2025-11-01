using System;
using System.Linq;
using Microsoft.Maui.Controls;

namespace lgavidiaS2.Views   // 👈 Debe coincidir con el x:Class del XAML
{
    public partial class LoginPage : ContentPage
    {
        private readonly string[] users = { "Carlos", "Ana", "Jose" };
        private readonly string[] pass = { "carlos123", "ana123", "jose123" };

        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnIngresar(object sender, EventArgs e)
        {
            var u = (UserEntry.Text ?? "").Trim();
            var p = PassEntry.Text ?? "";

            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
            {
                await DisplayAlert("Login", "Ingresa usuario y contraseña.", "OK");
                return;
            }

            var idx = Array.FindIndex(users, x => string.Equals(x, u, StringComparison.OrdinalIgnoreCase));
            if (idx >= 0 && pass[idx] == p)
            {
                var principal = new vIessPrincipal { UsuarioConectado = users[idx] };

                // Reemplaza la raíz del Window (evita MainPage.set obsoleto)
                var window = Application.Current?.Windows.FirstOrDefault();
                if (window is not null)
                    window.Page = new NavigationPage(principal);
                else
                    Application.Current!.OpenWindow(new Window(new NavigationPage(principal)));
            }
            else
            {
                await DisplayAlert("Login", "Usuario o contraseña incorrectos.", "OK");
            }
        }
    }
}


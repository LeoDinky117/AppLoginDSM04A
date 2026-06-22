using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AppLoginDSM04A;

public partial class MainPage : ContentPage
{
	

	public MainPage()
	{
		InitializeComponent();
	}

    private async void BtnLogin_Clicked(object sender, EventArgs e)
        {
            string email = emailEntry.Text;
            string password = passEntry.Text;
            if(string.IsNullOrEmpty(email))
            {
                await DisplayAlert("AVISO", "Debe escribir el correo electronico", "ok");
                return;
            }
            if(string.IsNullOrEmpty(password))
            {
                await DisplayAlert("AVISO", "Debe escribir lacontraseña", "ok");
                return;
            }
            if(password.Length < 6)
            {
                await DisplayAlert("Aviso", "La contraseña debe contener al menos 6 caracteres", "ok");
                return;
            }
            var authService = new FirebaseAuthService();
            var user = await authService.SingInWithEmailAndPasswordAsync(email, password);
            if(user != null)
            {
                await DisplayAlert("Exito", $"Bienvenido, { user.Email}", "ok");
            }
            else
            {
                await DisplayAlert("Error", "Credenciales incorrectas", "ok");
            }
        }
        private async void BtnRegister_Clicked(object sender, EventArgs e)
        {
            string email = emailEntry.Text;
            string password = passEntry.Text;

            if (string.IsNullOrEmpty(email))
            {
                await DisplayAlert("AVISO", "Debe escribir el correo electronico", "ok");
                return;
            }
            if(string.IsNullOrEmpty(password))
            {
                await DisplayAlert("AVISO", "Debe escribir lacontraseña", "ok");
                return;
            }
            if (password.Length < 6)
            {
                await DisplayAlert("Aviso", "La contraseña debe contener al menos 6 caracteres", "ok");
                return;
            }
            var authService = new FirebaseAuthService();
            var user = await authService.RegisterWithEmailAndPasswordAsync(email, password);

            if (user != null)
            {
                await DisplayAlert("Registro exitoso", $"Cuenta creada para:{user.Email}", "ok");
            }
            else
            {
                await DisplayAlert("Error", "No se pudo registrar el usuario.Verificar los datos", "OK");
            }
        }
        private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
        // Esto resolverá el error XC0002 de inmediato
        await DisplayAlert("Registro", "Redirigiendo al formulario de registro...", "OK");
    }
}
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace AppLoginDSM04A
{
    public class FirebaseAuthService
    {
        private readonly String ApiKey = "AIzaSyA1bQwUGUB8jESTEQTW77eDby3XShPlGj4";

        public async Task <FirebaseAuthResponse> SingInWithEmailAndPasswordAsync(string email, string password)
        {
            var httpClient = new HttpClient ();
            
            var requestBody = new
            {
                email,
                password,
                returnSecureToken = true
             };
             string json = JsonSerializer.Serialize(requestBody);
             var content = new StringContent(json, Encoding.UTF8, "application/json");

             string url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={ApiKey}";
             var response = await httpClient.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                string result = await response.Content.ReadAsStringAsync();
                var authData = JsonSerializer.Deserialize<FirebaseAuthResponse>(result);
                return authData;
            }
            else
            {
                string errorResult = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error: {errorResult}");
                return null;
            }
   
        }
    public async Task<FirebaseAuthResponse> RegisterWithEmailAndPasswordAsync(string email, string password)
        {
            var httpClient = new HttpClient ();
            
            var requestBody = new
            {
                email,
                password,
                returnSecureToken = true
             };
             string json = JsonSerializer.Serialize(requestBody);
             var content = new StringContent(json, Encoding.UTF8, "application/json");

             string url = $"https://identitytoolkit.googleapis.com/v1/accounts:signUp?key={ApiKey}";

             var response = await httpClient.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                string result = await response.Content.ReadAsStringAsync();
                var authData = JsonSerializer.Deserialize<FirebaseAuthResponse>(result);
                return authData;
            }
            else
            {
                string errorResult = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error al registrar: {errorResult}");
                return null;
            }


        }
    }
}
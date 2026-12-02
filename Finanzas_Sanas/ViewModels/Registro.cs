using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Finanzas_Sanas.Data;
using Finanzas_Sanas.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Finanzas_Sanas.ViewModels
{
    public partial class Registro : ObservableObject
    {
        [ObservableProperty]
        private string nombre = string.Empty;

        [ObservableProperty]
        private string correo = string.Empty;

        [ObservableProperty]
        private string contrasena = string.Empty;

        [ObservableProperty]
        private bool cargando;

        [ObservableProperty]
        private string mensajeError = string.Empty;

        [RelayCommand]
        private async Task RegistrarUsuarioAsync()
        {
            MensajeError = string.Empty;

            if (string.IsNullOrWhiteSpace(Nombre))
            {
                MensajeError = "Por favor ingresa tu nombre completo.";
                return;
            }

            var nuevoUsuario = new Usuario
            {
                Nombre = Nombre,
                Correo = Correo,
                Contrasena = Contrasena
            };

            if (!nuevoUsuario.Validar())
            {
                MensajeError = nuevoUsuario.Error();
                return;
            }

            try
            {
                cargando = true;

                using var db = new FinanzasDbContext();
                await db.Database.EnsureCreatedAsync();

                bool correoExiste = await db.Usuarios.AnyAsync(u => u.Correo == nuevoUsuario.Correo);
                if (correoExiste)
                {
                    MensajeError = "Ese correo ya está registrado.";
                    return;
                }

                db.Usuarios.Add(nuevoUsuario);
                await db.SaveChangesAsync();

                await Shell.Current.DisplayAlert("Cuenta creada", "Usuario registrado correctamente", "OK");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                MensajeError = $"Error al registrar: {ex.Message}";
            }
            finally
            {
                cargando = false;
            }
        }

        [RelayCommand]
        private async Task VolverAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}

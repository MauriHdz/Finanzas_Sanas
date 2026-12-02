using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Finanzas_Sanas.Data;
using Finanzas_Sanas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finanzas_Sanas.ViewModels
{
    public partial class Login : ObservableObject
    {
        [ObservableProperty]
        private string correo = string.Empty;

        [ObservableProperty]
        private string contrasena = string.Empty;

        [ObservableProperty]
        private bool cargando;

        [ObservableProperty]
        private string mensajeError = string.Empty;

        [RelayCommand]
        private async Task IniciarSesion()
        {
            MensajeError = string.Empty;

            var usuarioTemp = new Usuario
            {
                Correo = Correo,
                Contrasena = Contrasena
            };

            if (!usuarioTemp.Validar())
            {
                MensajeError = usuarioTemp.Error();
                return;
            }

            try
            {
                cargando = true;

                using var db = new FinanzasDbContext();
                await db.Database.EnsureCreatedAsync();

                var usuarioEncontrado = await db.Usuarios
                    .FirstOrDefaultAsync(u => u.Correo == usuarioTemp.Correo && u.Contrasena == usuarioTemp.Contrasena);

                if (usuarioEncontrado != null)
                {
                    var parametros = new Dictionary<string, object>
    {
        { "UsuarioId", usuarioEncontrado.Id },
        { "NombreUsuario", usuarioEncontrado.Nombre }
    };

                    await Shell.Current.GoToAsync(nameof(Views.VDashboard), parametros);
                }
                else
                {
                    MensajeError = "Credenciales incorrectas";
                }
            }
            catch (Exception ex)
            {
                MensajeError = $"Error de conexión con SQL Server: {ex.Message}";
            }
            finally
            {
                cargando = false;
            }
        }

        [RelayCommand]
        private async Task IrARegistroAsync()
        {
            await Shell.Current.GoToAsync(nameof(Views.VRegistro));
        }
    }
}

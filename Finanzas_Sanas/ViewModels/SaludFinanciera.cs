using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Finanzas_Sanas.Data;
using Finanzas_Sanas.Models;
using Finanzas_Sanas.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Finanzas_Sanas.ViewModels
{
    [QueryProperty(nameof(UsuarioId), "UsuarioId")]
    [QueryProperty(nameof(TotalIngresos), "TotalIngresos")]
    [QueryProperty(nameof(TotalGastos), "TotalGastos")]


    public partial class SaludFinanciera : ObservableObject
    {
        private readonly Repositorio<Deuda> _deudas = new();
        private readonly Simulador _simulador = new();
        private CancellationTokenSource? _token;

        [ObservableProperty]
        private int usuarioId;

        partial void OnUsuarioIdChanged(int value)
        {
            if (value > 0)
            {
                _ = CargarYSimular();
            }
        }

        [ObservableProperty]
        private decimal totalIngresos;

        [ObservableProperty]
        private decimal totalGastos;

        [ObservableProperty]
        private string acreedor = string.Empty;

        [ObservableProperty]
        private string saldoPendiente = string.Empty;

        [ObservableProperty]
        private string tasaInteres = string.Empty;

        [ObservableProperty]
        private string pagoMinimo= string.Empty;

        [ObservableProperty]
        private string diagnostico = string.Empty;

        [ObservableProperty]
        private string estrategiaRecomendada = string.Empty;

        [ObservableProperty]
        private string detalleAvalancha = string.Empty;

        [ObservableProperty]
        private string detalleBolaNieve = string.Empty;

        [ObservableProperty]
        private double progresoSimulacion;

        [ObservableProperty]
        private bool simulando;

        [ObservableProperty]
        private string mensajeError = string.Empty;

        public decimal DeudaTotal => Deudas.Sum(d => d.SaldoPendiente);
        public decimal SaldoDiponible => Math.Max(0, TotalIngresos - TotalGastos);

        public ObservableCollection<Deuda> Deudas { get; } = new();

        [RelayCommand]
        public async Task CargarYSimular()
        {
            if (UsuarioId <= 0) return;

            try
            {
                using var db = new FinanzasDbContext();
                var lista = await db.Deudas
                    .Include(d => d.Usuario)
                    .Where(d => d.UsuarioId == UsuarioId)
                    .ToListAsync();

                Deudas.Clear();
                foreach (var deuda in lista)
                    Deudas.Add(deuda);

                OnPropertyChanged(nameof(DeudaTotal));
                OnPropertyChanged(nameof(SaldoDiponible));

                await EjecutarSimulacion();
            }
            catch (Exception ex)
            {
                MensajeError = $"Error al cargar deudas: {ex.Message}";
            }
        }

        [RelayCommand]
        public async Task EjecutarSimulacion()
        {
            _token?.Cancel();
            _token = new CancellationTokenSource();
            var token = _token.Token;

            var progress = new Progress<int>(porcentaje =>
            {
                ProgresoSimulacion = porcentaje / 100.0;
            });

            try
            {
                Simulando = true;
                ProgresoSimulacion = 0;

                var resultado = await _simulador.Estrategia(
                    Deudas.ToList(),
                    TotalIngresos,
                    TotalGastos,
                    progress,
                    token);

                Diagnostico = resultado.DiagnosticoSalud;
                EstrategiaRecomendada = resultado.EstrategiaRecomendada;

                if (Deudas.Count > 0)
                {
                    DetalleAvalancha = $"{resultado.MesesAvalancha} meses | Intereses: {resultado.InteresesAvalancha:C}";
                    DetalleBolaNieve = $"{resultado.MesesBolaNieve} meses | Intereses: {resultado.InteresesBolaNieve:C}";
                }
                else
                {
                    DetalleAvalancha = "Sin deudas activas";
                    DetalleBolaNieve = "Sin deudas activas";
                }
            }
            catch (OperationCanceledException)
            {
                Diagnostico = "Simulación cancelada por el usuario.";
            }
            catch (Exception ex)
            {
                MensajeError = $"Error en simulación: {ex.Message}";
            }
            finally
            {
                simulando = false;
            }
        }

        [RelayCommand]
        private void CancelarSimulacion()
        {
            _token?.Cancel();
        }

        [RelayCommand]
        private async Task AgregarDeuda()
        {
            MensajeError = string.Empty;

            if (!decimal.TryParse(SaldoPendiente, out decimal saldo) ||
                !decimal.TryParse(PagoMinimo, out decimal minimo))
            {
                MensajeError = "Ingresa montos numéricos válidos en el saldo y pago mínimo.";
                return;
            }

            decimal.TryParse(TasaInteres, out decimal tasa);

            var nuevaDeuda = new Deuda
            {
                Acreedor = Acreedor,
                SaldoPendiente = saldo,
                TasaAnual = tasa,
                PagoMensual = minimo,
                UsuarioId = UsuarioId
            };

            if (!nuevaDeuda.Validar())
            {
                MensajeError = nuevaDeuda.Error();
                return;
            }

            try
            {
                await _deudas.Agregar(nuevaDeuda);

                Acreedor = string.Empty;
                SaldoPendiente = string.Empty;
                TasaInteres = string.Empty;
                PagoMinimo = string.Empty;

                await CargarYSimular();
            }
            catch (Exception ex)
            {
                MensajeError = $"Error al guardar deuda: {ex.Message}";
            }
        }

        [RelayCommand]
        private async Task EliminarDeudaAsync(Deuda deuda)
        {
            if (deuda == null) return;

            bool confirmar = await Shell.Current.DisplayAlertAsync(
                "Liquidar / Eliminar",
                $"¿Marcar '{deuda.Acreedor}' como liquidada y eliminarla?",
                "Sí", "No");

            if (!confirmar) return;

            await _deudas.Eliminar(deuda.Id);
            await CargarYSimular();
        }

        [RelayCommand]
        private async Task VolverAsync()
        {
            _token?.Cancel();
            await Shell.Current.GoToAsync("..");
        }
    }
}

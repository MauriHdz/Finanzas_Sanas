using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Finanzas_Sanas.Data;
using Finanzas_Sanas.Interfaces;
using Finanzas_Sanas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Finanzas_Sanas.ViewModels
{
    [QueryProperty(nameof(UsuarioId), "UsuarioId")]
    [QueryProperty(nameof(NombreUsuario), "NombreUsuario")]
    public partial class Dashboard : ObservableObject

    {

        private readonly Repositorio<Transaccion> _movimientos = new();
        public ObservableCollection<Transaccion> MovimientosC { get; } = new();
        private readonly Repositorio<Transaccion> _repoTransacciones = new();

        private static IEnumerable<string> GenerarLineasReporte<T>(IEnumerable<T> items)
    where T : IResumen
    => items.Select(i => i.Reporte());

        private readonly List<Transaccion> _tMovimientos = new();

        [ObservableProperty]
        private int usuarioId;

        [ObservableProperty]
        private string nombreUsuario = "Usuario";

        [ObservableProperty]
        private decimal saldoTotal;

        [ObservableProperty]
        private decimal totalIngresos;

        [ObservableProperty]
        private decimal totalGastos;

        [ObservableProperty]
        private bool cargando;

        [ObservableProperty]
        private string textoBusqueda = string.Empty;

        partial void OnTextoBusquedaChanged(string value)
        {
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            MovimientosC.Clear();

            var filtrados = string.IsNullOrWhiteSpace(TextoBusqueda) ? _tMovimientos : _tMovimientos.Where(m => m.Descripcion.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase) || m.TipoMovimiento.Contains(textoBusqueda, StringComparison.OrdinalIgnoreCase));
            foreach (var item in filtrados)
                MovimientosC.Add(item);
        }


        [RelayCommand]
        public async Task CargarDatos()
        {
            if (UsuarioId <= 0) return;

            try
            {
                cargando = true;

                using var db = new FinanzasDbContext();
                var lista = await db.Transacciones
                    .Include(t => t.Categoria)
                    .Where(t => t.UsuarioId == UsuarioId)
                    .OrderByDescending(t => t.FechaMovimiento)
                    .ToListAsync();

                _tMovimientos.Clear();
                _tMovimientos.AddRange(lista);

                decimal ingresos = 0;
                decimal gastos = 0;
                decimal balance = 0;

                foreach (var mov in lista)
                {
                    decimal impacto = mov.CalcularSaldo();
                    balance += impacto;

                    if (mov is Ingreso)
                        ingresos += mov.Monto;
                    else
                        gastos += mov.Monto;
                }

                TotalIngresos = ingresos;
                TotalGastos = gastos;
                SaldoTotal = balance;

                AplicarFiltro();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"No se pudieron cargar los movimientos: {ex.Message}", "OK");
            }
            finally
            {
                cargando = false;
            }
        }

        [RelayCommand]
        private async Task NuevoMovimiento(string tipo)
        {
            var parametros = new Dictionary<string, object>
            {
                { "UsuarioId", UsuarioId },
                { "TipoSeleccionado", tipo }
            };
            await Shell.Current.GoToAsync(nameof(Views.VMovimiento), parametros);
        }

        [RelayCommand]
        private async Task Salud()
        {
            var parametros = new Dictionary<string, object>
    {
        { "UsuarioId", UsuarioId },
        { "TotalIngresos", TotalIngresos },
        { "TotalGastos", TotalGastos }
    };

            await Shell.Current.GoToAsync(nameof(Views.VSaludFinanciera), parametros);
        }

        [RelayCommand]
        private async Task Opciones(Transaccion movimiento)
        {
            if (movimiento == null) return;

            string accion = await Shell.Current.DisplayActionSheetAsync(
                movimiento.Descripcion,
                "Cancelar",
                "Eliminar",
                "Editar monto y concepto");

            if (accion == "Eliminar")
            {
                bool confirmar = await Shell.Current.DisplayAlertAsync(
                    "Eliminar movimiento",
                    $"¿Seguro que deseas eliminar '{movimiento.Descripcion}' por {movimiento.Monto:C}?",
                    "Sí, eliminar", "Cancelar");

                if (!confirmar) return;

                try
                {
                    await _movimientos.Eliminar(movimiento.Id);
                    await CargarDatos();
                }
                catch (Exception ex)
                {
                    await Shell.Current.DisplayAlertAsync("Error", $"No se pudo eliminar: {ex.Message}", "OK");
                }
            }
            else if (accion == "Editar monto y concepto")
            {
                string nuevaDesc = await Shell.Current.DisplayPromptAsync(
                    "Editar concepto",
                    "Nueva descripción:",
                    initialValue: movimiento.Descripcion);

                if (string.IsNullOrWhiteSpace(nuevaDesc)) return;

                string nuevoMontoStr = await Shell.Current.DisplayPromptAsync(
                    "Editar monto",
                    "Nuevo monto ($):",
                    initialValue: movimiento.Monto.ToString("0.##"),
                    keyboard: Keyboard.Numeric);

                if (!decimal.TryParse(nuevoMontoStr, out decimal nuevoMonto) || nuevoMonto <= 0)
                {
                    await Shell.Current.DisplayAlertAsync("Dato inválido", "El monto debe ser mayor a 0", "OK");
                    return;
                }

                movimiento.Descripcion = nuevaDesc;
                movimiento.Monto = nuevoMonto;

                if (!movimiento.Validar())
                {
                    await Shell.Current.DisplayAlertAsync("Validación", movimiento.Error(), "OK");
                    return;
                }

                try
                {
                    await _movimientos.Actualizar(movimiento);
                    await CargarDatos();
                }
                catch (Exception ex)
                {
                    await Shell.Current.DisplayAlertAsync("Error", $"No se pudo actualizar: {ex.Message}", "OK");
                }
            }
        }


        [RelayCommand]
        private async Task ExportarReporte()
        {
            try
            {
                cargando = true;

                var (rutaArchivo, contenidoVistaPrevia) = await Task.Run(async () =>
                {
                    using var db = new FinanzasDbContext();
                    var deudas = await db.Deudas.Where(d => d.UsuarioId == UsuarioId).ToListAsync();

                    var lineas = new List<string>
                    {
                        $"ESTADO DE CUENTA FINANCIERO - {NombreUsuario.ToUpper()}",
                        $"Fecha de emisión: {DateTime.Now:dd/MM/yyyy HH:mm}",
                        "==========================================",
                        $"Saldo Disponible: {SaldoTotal:C}",
                        $"Total Ingresos:   +{TotalIngresos:C}",
                        $"Total Gastos:     -{TotalGastos:C}",
                        $"Deuda Total:      {deudas.Sum(d => d.SaldoPendiente):C}",
                        "",
                        "--- DETALLE DE MOVIMIENTOS ---"
                    };

                    lineas.AddRange(GenerarLineasReporte(_tMovimientos));

                    if (deudas.Count > 0)
                    {
                        lineas.Add("");
                        lineas.Add("--- DEUDAS ACTIVAS ---");
                        lineas.AddRange(GenerarLineasReporte(deudas));
                    }


                    string carpetaDocumentos = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    string nombreArchivo = $"Reporte_Financiero_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                    string ruta = Path.Combine(carpetaDocumentos, nombreArchivo);

                    await File.WriteAllLinesAsync(ruta, lineas);
                    return (ruta, string.Join(Environment.NewLine, lineas));
                });

                bool abrirArchivo = await Shell.Current.DisplayAlertAsync(
                    "Reporte Generado",
                    $"Guardado en Documentos:\n{Path.GetFileName(rutaArchivo)}\n\n{contenidoVistaPrevia}",
                    "Abrir archivo",
                    "Cerrar");

                if (abrirArchivo)
                {
                    await Launcher.Default.OpenAsync(new OpenFileRequest
                    {
                        File = new ReadOnlyFile(rutaArchivo)
                    });
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error al exportar", ex.Message, "OK");
            }
            finally
            {
                cargando = false;
            }
        }


        [RelayCommand]
        private async Task ImportarXmlAsync()
        {
            try
            {
                Stream? xmlStream = null;

#if WINDOWS
                string? rutaSeleccionada = Services.Dialog.SeleccionarArchivoXml();
                if (string.IsNullOrWhiteSpace(rutaSeleccionada)) return;

                xmlStream = File.OpenRead(rutaSeleccionada);
#else
                var archivo = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Selecciona tu archivo XML (CFDI)",
                });
                if (archivo == null) return;

                xmlStream = await archivo.OpenReadAsync();
#endif

                cargando = true;

                using (xmlStream)
                {
                    using var db = new FinanzasDbContext();
                    var catIngreso = await db.Categorias.FirstOrDefaultAsync(c => c.Tipo == "Ingreso");
                    var catGasto = await db.Categorias.FirstOrDefaultAsync(c => c.Tipo == "Gasto");

                    if (catIngreso == null || catGasto == null)
                    {
                        await Shell.Current.DisplayAlertAsync("Error", "No se encontraron categorías base en SQL Server.", "OK");
                        return;
                    }

                    var parser = new Services.CargarCfdi();
                    Transaccion movimientoDetectado = await Task.Run(() =>
                        parser.ParsearCfdi(xmlStream, UsuarioId, catIngreso.Id, catGasto.Id));

                    if (!movimientoDetectado.Validar())
                    {
                        await Shell.Current.DisplayAlertAsync("XML inválido", movimientoDetectado.Error(), "OK");
                        return;
                    }

                    await _movimientos.Agregar(movimientoDetectado);
                    await CargarDatos();

                    await Shell.Current.DisplayAlertAsync(
                        "CFDI Importado",
                        $"Se registró automáticamente:\n• Tipo: {movimientoDetectado.TipoMovimiento}\n• Concepto: {movimientoDetectado.Descripcion}\n• Monto: {movimientoDetectado.Monto:C}",
                        "Excelente");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error al leer XML", ex.Message, "OK");
            }
            finally
            {
                 cargando= false;
            }
        }

        [RelayCommand]
        private async Task CerrarSesionAsync()
        {
            await Shell.Current.GoToAsync("..");
        }


    }
}

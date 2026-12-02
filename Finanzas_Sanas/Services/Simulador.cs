using Finanzas_Sanas.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finanzas_Sanas.Services
{
    public class Resultado
    {
        public int MesesAvalancha { get; set; }
        public decimal InteresesAvalancha { get; set; }
        public int MesesBolaNieve { get; set; }
        public decimal InteresesBolaNieve { get; set; }
        public string EstrategiaRecomendada { get; set; } = string.Empty;
        public string DiagnosticoSalud { get; set; } = string.Empty;
        public decimal AhorroEnIntereses => Math.Max(0, InteresesBolaNieve - InteresesAvalancha);
    }

    public class Simulador
    {
        private readonly object _lockAuditoria = new();
        private int _progresoCompartido;

        public async Task<Resultado> Estrategia(
            List<Deuda> deudasOriginales,
            decimal ingresosMensuales,
            decimal gastosMensuales,
           IProgress<int>? onProgresoActualizado = null,
            CancellationToken cancellationToken = default)
        {
            Interlocked.Exchange(ref _progresoCompartido, 0);
            Progreso(10, onProgresoActualizado);

            decimal saldoDisponible = Math.Max(0, ingresosMensuales - gastosMensuales);

            if (deudasOriginales == null || deudasOriginales.Count == 0)
            {
                Progreso(90, onProgresoActualizado);
                return new Resultado
                {
                    EstrategiaRecomendada = "Sin deudas activas",
                    DiagnosticoSalud = "¡Excelente! No tienes deudas registradas."
                };
            }

            var Avalancha = Task.Run(async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Delay(300, cancellationToken);
                var res = Proyeccion(
                    deudasOriginales.OrderByDescending(d => d.TasaAnual).ToList(),
                    saldoDisponible,
                    cancellationToken);

                Progreso(40, onProgresoActualizado);
                return res;
            }, cancellationToken);

            var BolaNieve = Task.Run(async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Delay(300, cancellationToken);
                var res = Proyeccion(
                    deudasOriginales.OrderBy(d => d.SaldoPendiente).ToList(),
                    saldoDisponible,
                    cancellationToken);

                Progreso(40, onProgresoActualizado);
                return res;
            }, cancellationToken);

            var resultados = await Task.WhenAll(Avalancha, BolaNieve);
            var (mesesAvalancha, intAvalancha) = resultados[0];
            var (mesesBola, intBola) = resultados[1];

            string diagnostico;
            string recomendacion;
            lock (_lockAuditoria)
            {
                decimal pagosMinimos = deudasOriginales.Sum(d => d.PagoMensual);
                decimal ratioDeuda = ingresosMensuales > 0 ? (pagosMinimos / ingresosMensuales) * 100m : 100m;

                diagnostico = ratioDeuda switch
                {
                    <= 20m => $"Salud Óptima {ratioDeuda:F1}% de tus ingresos comprometidos",
                    <= 35m => $"Salud Estable {ratioDeuda:F1}% de tus ingresos en deudas",
                    _ => $"Alerta Financiera {ratioDeuda:F1}% de tus ingresos comprometidos"
                };

                recomendacion = intAvalancha < intBola
                    ? $"Método Avalancha: Terminas en {mesesAvalancha} meses y te ahorras {intBola - intAvalancha:C} en intereses."
                    : $"Método Bola de Nieve: Liquidas tu primera deuda rápido y terminas todo en {mesesBola} meses.";
            }

            Progreso(10, onProgresoActualizado);

            return new Resultado
            {
                MesesAvalancha = mesesAvalancha,
                InteresesAvalancha = Math.Round(intAvalancha, 2),
                MesesBolaNieve = mesesBola,
                InteresesBolaNieve = Math.Round(intBola, 2),
                EstrategiaRecomendada = recomendacion,
                DiagnosticoSalud = diagnostico
            };
        }

        private void Progreso(int incremento, IProgress<int>? progreso)
        {
            int total = Interlocked.Add(ref _progresoCompartido, incremento);
            progreso?.Report(Math.Min(100, total));
        }

        private (int meses, decimal interesesTotales) Proyeccion(
            List<Deuda> ordenDeudas,
            decimal abonoExtraMensual,
            CancellationToken token)
        {
            var saldos = ordenDeudas.Select(d => new
            {
                Saldo = d.SaldoPendiente,
                TasaMensual = (d.TasaAnual / 100m) / 12m,
                Minimo = d.PagoMensual
            }).ToList();

            var saldosActuales = saldos.Select(s => s.Saldo).ToList();
            int meses = 0;
            decimal interesesAcumulados = 0m;
            int mesesSeguridad = 360;

            while (saldosActuales.Any(s => s > 0.01m) && meses < mesesSeguridad)
            {
                token.ThrowIfCancellationRequested();
                meses++;
                decimal bolaExtra = abonoExtraMensual;

                for (int i = 0; i < saldosActuales.Count; i++)
                {
                    if (saldosActuales[i] <= 0)
                    {
                        bolaExtra += saldos[i].Minimo;
                        continue;
                    }

                    decimal interesMes = saldosActuales[i] * saldos[i].TasaMensual;
                    interesesAcumulados += interesMes;
                    saldosActuales[i] += interesMes;

                    decimal pago = Math.Min(saldosActuales[i], saldos[i].Minimo);
                    saldosActuales[i] -= pago;
                }

                for (int i = 0; i < saldosActuales.Count && bolaExtra > 0; i++)
                {
                    if (saldosActuales[i] > 0)
                    {
                        decimal abono = Math.Min(saldosActuales[i], bolaExtra);
                        saldosActuales[i] -= abono;
                        bolaExtra -= abono;
                    }
                }
            }

            return (meses, interesesAcumulados);
        }
    }
}

using Finanzas_Sanas.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace Finanzas_Sanas.Services
{
    public class CargarCfdi
    {
        public Transaccion ParsearCfdi(Stream xmlStream, int usuarioId, int categoriaIngresoId, int categoriaGastoId)
        {
            XDocument doc = XDocument.Load(xmlStream);

            XElement? comprobante = doc.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "Comprobante");

            if (comprobante == null)
                throw new InvalidOperationException("El archivo seleccionado no es un CFDI válido");

            string tipoComprobante = comprobante.Attribute("TipoDeComprobante")?.Value ?? "I";
            string totalStr = comprobante.Attribute("Total")?.Value ?? "0";
            string fechaStr = comprobante.Attribute("Fecha")?.Value ?? DateTime.Now.ToString("s");

            decimal.TryParse(totalStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal total);
            DateTime.TryParse(fechaStr, out DateTime fecha);

            XElement? emisor = doc.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "Emisor");
            string nombreEmisor = emisor?.Attribute("Nombre")?.Value ?? "Comprobante CFDI";

            if (tipoComprobante == "N")
            {
                return new Ingreso
                {
                    Descripcion = $"Nómina - {nombreEmisor}",
                    Monto = total,
                    FechaMovimiento = fecha == default ? DateTime.Now : fecha,
                    FuenteIngreso = nombreEmisor,
                    UsuarioId = usuarioId,
                    CategoriaId = categoriaIngresoId
                };
            }

            XElement? primerConcepto = doc.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "Concepto");
            string conceptoDesc = primerConcepto?.Attribute("Descripcion")?.Value ?? nombreEmisor;

            string descripcionFinal = $"{nombreEmisor}: {conceptoDesc}";
            if (descripcionFinal.Length > 145)
                descripcionFinal = descripcionFinal[..145];

            return new Gasto
            {
                Descripcion = descripcionFinal,
                Monto = total,
                FechaMovimiento = fecha == default ? DateTime.Now : fecha,
                GastoFijo = false,
                UsuarioId = usuarioId,
                CategoriaId = categoriaGastoId
            };
        }
    }
}

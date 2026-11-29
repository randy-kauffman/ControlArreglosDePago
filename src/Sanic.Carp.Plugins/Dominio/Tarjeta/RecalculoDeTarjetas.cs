using System;
using System.Collections.Generic;
using System.Linq;
using Sanic.Carp.Plugins.Dominio.Calendario;
using Sanic.Carp.Plugins.Dominio.Errores;
using Sanic.Carp.Plugins.Dominio.Montos;

namespace Sanic.Carp.Plugins.Dominio.Tarjeta
{
    /// <summary>El arreglo TC tal como lo necesita el recálculo: sus datos y los valores actuales de las columnas que el recálculo escribe.</summary>
    public sealed class DatosDelArregloTc
    {
        public string Nombre { get; }
        public decimal? TipoCambio { get; }
        public decimal? CuotaMensual { get; }
        public DateTime? FechaInicio { get; }
        public int? DiaPago { get; }
        /// <summary>La capacidad de su versión de plantilla; <c>null</c> ⇒ solo rige el tope de 60.</summary>
        public int? Capacidad { get; }
        /// <summary>Los valores guardados, para escribir solo lo que cambia.</summary>
        public IReadOnlyDictionary<string, object> Actuales { get; }

        public DatosDelArregloTc(string nombre, decimal? tipoCambio, decimal? cuotaMensual, DateTime? fechaInicio, int? diaPago, int? capacidad, IReadOnlyDictionary<string, object> actuales)
        {
            Nombre = nombre;
            TipoCambio = tipoCambio;
            CuotaMensual = cuotaMensual;
            FechaInicio = fechaInicio;
            DiaPago = diaPago;
            Capacidad = capacidad;
            Actuales = actuales ?? new Dictionary<string, object>();
        }
    }

    /// <summary>Una tarjeta guardada, con lo que el recálculo lee de ella.</summary>
    public sealed class TarjetaParaRecalcular
    {
        public Guid Id { get; }
        public int? Orden { get; }
        public decimal Cordobas { get; }
        public decimal Dolares { get; }
        public decimal? Dolarizado { get; }
        public string Nombre { get; }

        public TarjetaParaRecalcular(Guid id, int? orden, decimal cordobas, decimal dolares, decimal? dolarizado, string nombre)
        {
            Id = id;
            Orden = orden;
            Cordobas = cordobas;
            Dolares = dolares;
            Dolarizado = dolarizado;
            Nombre = nombre;
        }
    }

    public sealed class ResultadoDelRecalculo
    {
        public bool Ok { get { return Error == null; } }
        public ErrorDeNegocio Error { get; }
        public IReadOnlyList<KeyValuePair<Guid, IReadOnlyDictionary<string, object>>> CambiosDeTarjetas { get; }
        public IReadOnlyDictionary<string, object> CambiosDelArreglo { get; }

        internal ResultadoDelRecalculo(ErrorDeNegocio error, IReadOnlyList<KeyValuePair<Guid, IReadOnlyDictionary<string, object>>> tarjetas, IReadOnlyDictionary<string, object> arreglo)
        {
            Error = error;
            CambiosDeTarjetas = tarjetas ?? new KeyValuePair<Guid, IReadOnlyDictionary<string, object>>[0];
            CambiosDelArreglo = arreglo ?? new Dictionary<string, object>();
        }
    }

    /// <summary>
    /// El arreglo TC desde sus tarjetas (diseno/09 5.2 puntos 4 y 5): renumera el orden 1..n (por el orden actual) con su código, recalcula el dolarizado de cada tarjeta (D-56), los totales,
    /// <c>sanic_saldoinicial</c> = suma de los dolarizados (D-49), el plazo = techo del saldo entre la cuota (D-47; sin tarjetas, vacío), el remanente y el total a pagar (el saldo), el abono 0 y la fecha
    /// del último pago. Errores: con tarjetas y sin tipo de cambio o cuota ⇒ <c>CARP-ARR-006</c>; saldo mayor que 999999999.99 ⇒ <c>CARP-TAR-008</c>; plazo mayor que 60 o que la capacidad ⇒ <c>CARP-ARR-003</c>.
    /// Devuelve solo lo que difiere de lo guardado. Puro: lo aplica <c>TarjetaRecalculoStep</c> como SYSTEM.
    /// </summary>
    public static class RecalculoDeTarjetas
    {
        public const decimal MontoMaximo = 999999999.99m;

        public static ResultadoDelRecalculo Calcular(DatosDelArregloTc arreglo, IReadOnlyList<TarjetaParaRecalcular> tarjetas)
        {
            if (arreglo == null) throw new ArgumentNullException(nameof(arreglo));
            if (tarjetas == null) throw new ArgumentNullException(nameof(tarjetas));

            var ordenadas = tarjetas.OrderBy(t => t.Orden ?? int.MaxValue).ThenBy(t => t.Id).ToList();
            if (ordenadas.Count > 0)
            {
                var faltan = new List<string>();
                if (!arreglo.TipoCambio.HasValue || arreglo.TipoCambio.Value <= 0m) faltan.Add("sanic_tipocambio");
                if (!arreglo.CuotaMensual.HasValue || arreglo.CuotaMensual.Value <= 0m) faltan.Add("sanic_cuotamensual");
                if (faltan.Count > 0) return new ResultadoDelRecalculo(CodigosDeError.ARR_006.Crear(string.Join(", ", faltan)), null, null);
            }

            var cambiosDeTarjetas = new List<KeyValuePair<Guid, IReadOnlyDictionary<string, object>>>();
            decimal cordobas = 0m, dolares = 0m, dolarizado = 0m;
            for (int i = 0; i < ordenadas.Count; i++)
            {
                var t = ordenadas[i];
                var orden = i + 1;
                var nombre = ReglasDeTarjeta.NombreDeTarjeta(arreglo.Nombre, orden);
                var suyo = CalculosDeTarjeta.SaldoDolarizado(t.Cordobas, t.Dolares, arreglo.TipoCambio.Value);
                var cambios = new Dictionary<string, object>(StringComparer.Ordinal);
                if (t.Orden != orden) cambios["sanic_orden"] = orden;
                if (!string.Equals(t.Nombre, nombre, StringComparison.Ordinal)) cambios["sanic_nombre"] = nombre;
                if (t.Dolarizado != suyo) cambios["sanic_saldodolarizado"] = suyo;
                if (cambios.Count > 0) cambiosDeTarjetas.Add(new KeyValuePair<Guid, IReadOnlyDictionary<string, object>>(t.Id, cambios));
                cordobas += t.Cordobas;
                dolares += t.Dolares;
                dolarizado += suyo;
            }
            if (dolarizado > MontoMaximo || cordobas > MontoMaximo || dolares > MontoMaximo)
                return new ResultadoDelRecalculo(CodigosDeError.TAR_008.Crear(), null, null);

            int? plazo = null;
            decimal remanente = 0m, totalPagar = 0m;
            DateTime? fechaFin = null;
            if (dolarizado > 0m)
            {
                var calculado = CalculosDeTarjeta.Plazo(dolarizado, arreglo.CuotaMensual.Value);
                var tope = arreglo.Capacidad.HasValue && arreglo.Capacidad.Value >= 1 ? arreglo.Capacidad.Value : GeneradorDeCalendario.PlazoMaximo;
                if (calculado > GeneradorDeCalendario.PlazoMaximo || calculado > tope)
                    return new ResultadoDelRecalculo(CodigosDeError.ARR_003.Crear(Math.Min(GeneradorDeCalendario.PlazoMaximo, tope), tope), null, null);
                plazo = (int)calculado;
                var montos = ReglasDeMontos.Calcular(dolarizado, 0m, arreglo.CuotaMensual.Value, plazo.Value);
                if (!montos.Ok) return new ResultadoDelRecalculo(montos.Error, null, null);
                remanente = montos.SaldoRemanente;
                totalPagar = montos.TotalPagar;
                if (arreglo.FechaInicio.HasValue && arreglo.DiaPago.HasValue)
                    fechaFin = GeneradorDeCalendario.FechaFinDeTarjeta(arreglo.FechaInicio.Value, arreglo.DiaPago.Value, plazo.Value);
            }

            var deseados = new Dictionary<string, object>(StringComparer.Ordinal)
            {
                { "sanic_totalcordobas", cordobas },
                { "sanic_totaldolares", dolares },
                { "sanic_saldoinicial", dolarizado },
                { "sanic_montoabonado", 0m },
                { "sanic_plazo", plazo },
                { "sanic_saldoremanente", remanente },
                { "sanic_totalpagar", totalPagar },
                { "sanic_fechafin", fechaFin }
            };
            var cambiosDelArreglo = new Dictionary<string, object>(StringComparer.Ordinal);
            foreach (var par in deseados)
            {
                object actual;
                arreglo.Actuales.TryGetValue(par.Key, out actual);
                if (!arreglo.Actuales.ContainsKey(par.Key) || Cambios.ValoresDistintos(par.Value, actual)) cambiosDelArreglo[par.Key] = par.Value;
            }
            return new ResultadoDelRecalculo(null, cambiosDeTarjetas, cambiosDelArreglo);
        }
    }
}

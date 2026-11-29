using System;
using System.Collections.Generic;
using System.Globalization;

namespace Sanic.Carp.Plugins.Dominio.Calendario
{
    /// <summary>Una cuota del calendario: número (1..plazo), vencimiento (solo fecha) y monto.</summary>
    public sealed class CuotaDeCalendario
    {
        public int Numero { get; }
        public DateTime FechaVencimiento { get; }
        public decimal Monto { get; }

        public CuotaDeCalendario(int numero, DateTime fechaVencimiento, decimal monto)
        {
            Numero = numero;
            FechaVencimiento = fechaVencimiento;
            Monto = monto;
        }
    }

    /// <summary>
    /// Calendario de cuotas (diseno/03 2.0.4, OA-5 opción A). Toda la regla de fechas vive en este único lugar (def. ítem 8):
    /// la cuota <c>n</c> vence en <c>fechaInicio.Date.AddMonths(n − 1)</c>, siempre contado desde la fecha de inicio y nunca encadenando
    /// mes a mes; si el mes no tiene ese día, el último del mes.
    /// </summary>
    public static class GeneradorDeCalendario
    {
        /// <summary>Plazo máximo de cualquier versión de plantilla (RF-06, D-16).</summary>
        public const int PlazoMaximo = 60;

        /// <summary>
        /// <paramref name="plazo"/> cuotas: las primeras <c>plazo − 1</c> de <paramref name="cuotaMensual"/> y la última de
        /// <paramref name="montoUltimaCuota"/>. Solo se usa la fecha de <paramref name="fechaInicio"/> (se descarta la hora).
        /// Un plazo fuera de 1..<see cref="PlazoMaximo"/> lanza <see cref="ArgumentOutOfRangeException"/> (el plugin ya rechazó antes
        /// con <c>CARP-ARR-003</c>).
        /// </summary>
        public static IReadOnlyList<CuotaDeCalendario> Generar(DateTime fechaInicio, int plazo, decimal cuotaMensual, decimal montoUltimaCuota)
        {
            ValidarPlazo(plazo);

            var cuotas = new CuotaDeCalendario[plazo];
            for (int n = 1; n <= plazo; n++)
            {
                cuotas[n - 1] = new CuotaDeCalendario(n, Vencimiento(fechaInicio, n), n == plazo ? montoUltimaCuota : cuotaMensual);
            }
            return cuotas;
        }

        /// <summary>
        /// Vencimiento de la última cuota (OA-5 opción i: el plugin calcula <c>sanic_fechafin</c> y sobrescribe lo que venga). Completa el
        /// <c>FechaFin(...)</c> que 4.4 deja con puntos suspensivos: misma regla de fechas y mismo rango de plazo que
        /// <see cref="Generar"/>, solo fecha.
        /// </summary>
        public static DateTime FechaFin(DateTime fechaInicio, int plazo)
        {
            ValidarPlazo(plazo);
            return Vencimiento(fechaInicio, plazo);
        }

        // OA-5 opción A: siempre se cuenta desde la fecha de inicio. Encadenar mes a mes arrastraría el tope de un mes corto
        // (31 de enero, 28 de febrero, 28 de marzo...) y es justo lo que la decisión descarta. AddMonths ya topa en el último día del mes.
        private static DateTime Vencimiento(DateTime fechaInicio, int numero)
        {
            return fechaInicio.Date.AddMonths(numero - 1);
        }

        /// <summary>
        /// El calendario de un arreglo de tarjeta (diseno/09 D-46): la cuota 1 vence en <paramref name="fechaInicio"/>; desde la 2, el <paramref name="diaPago"/> de cada mes siguiente
        /// (topado en el último día del mes). La cuota 2 cae SIEMPRE en el mes siguiente al del primer pago, aunque el día de pago sea anterior al de la fecha de inicio.
        /// </summary>
        public static IReadOnlyList<CuotaDeCalendario> GenerarDeTarjeta(DateTime fechaInicio, int diaPago, int plazo, decimal cuotaMensual, decimal montoUltimaCuota)
        {
            ValidarPlazo(plazo);
            ValidarDia(diaPago);
            var cuotas = new CuotaDeCalendario[plazo];
            for (int n = 1; n <= plazo; n++)
                cuotas[n - 1] = new CuotaDeCalendario(n, VencimientoDeTarjeta(fechaInicio, diaPago, n), n == plazo ? montoUltimaCuota : cuotaMensual);
            return cuotas;
        }

        /// <summary>El vencimiento de la última cuota de un arreglo de tarjeta (<see cref="GenerarDeTarjeta"/>).</summary>
        public static DateTime FechaFinDeTarjeta(DateTime fechaInicio, int diaPago, int plazo)
        {
            ValidarPlazo(plazo);
            ValidarDia(diaPago);
            return VencimientoDeTarjeta(fechaInicio, diaPago, plazo);
        }

        private static DateTime VencimientoDeTarjeta(DateTime fechaInicio, int diaPago, int numero)
        {
            if (numero == 1) return fechaInicio.Date;
            var mes = new DateTime(fechaInicio.Year, fechaInicio.Month, 1).AddMonths(numero - 1);
            return new DateTime(mes.Year, mes.Month, Math.Min(diaPago, DateTime.DaysInMonth(mes.Year, mes.Month)));
        }

        private static void ValidarDia(int diaPago)
        {
            if (diaPago < 1 || diaPago > 31) throw new ArgumentOutOfRangeException(nameof(diaPago), diaPago, "El día de pago debe estar entre 1 y 31.");
        }

        private static void ValidarPlazo(int plazo)
        {
            if (plazo < 1 || plazo > PlazoMaximo)
            {
                throw new ArgumentOutOfRangeException(nameof(plazo), plazo, "El plazo debe estar entre 1 y " + PlazoMaximo.ToString(CultureInfo.InvariantCulture) + "; CARP-ARR-003 lo valida antes.");
            }
        }
    }
}

using System;

namespace Sanic.Carp.Plugins.Dominio.Tarjeta
{
    /// <summary>
    /// Cálculos del arreglo de tarjetas (diseno/09-arreglo-tarjetas.md). Puros: sin Dataverse, sin reloj y siempre en <c>decimal</c>.
    /// </summary>
    public static class CalculosDeTarjeta
    {
        /// <summary>
        /// Saldo dolarizado de una tarjeta: <c>round(C$ ÷ tipo de cambio + US$, 2)</c> (D-56). El medio punto se aleja del cero, igual
        /// que <c>ROUND</c> de Excel. Un tipo de cambio que no es positivo o un saldo negativo lanzan <see cref="ArgumentOutOfRangeException"/>:
        /// los rangos de las columnas ya los impiden.
        /// </summary>
        public static decimal SaldoDolarizado(decimal saldoCordobas, decimal saldoDolares, decimal tipoCambio)
        {
            if (tipoCambio <= 0m) throw new ArgumentOutOfRangeException(nameof(tipoCambio), tipoCambio, "El tipo de cambio debe ser mayor que cero.");
            if (saldoCordobas < 0m) throw new ArgumentOutOfRangeException(nameof(saldoCordobas), saldoCordobas, "El saldo en córdobas no puede ser negativo.");
            if (saldoDolares < 0m) throw new ArgumentOutOfRangeException(nameof(saldoDolares), saldoDolares, "El saldo en dólares no puede ser negativo.");

            return Math.Round(saldoCordobas / tipoCambio + saldoDolares, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Plazo del arreglo TC: <c>ceil(total dolarizado ÷ cuota)</c>, sin decimales (D-47). Se arma con el resto y no con el cociente,
        /// como <c>ReglasDeMontos</c>: un cociente decimal se redondea a 28 cifras y podría caer justo en un entero. Devuelve <c>long</c>
        /// porque con los rangos de las columnas el plazo puede superar a un <c>int</c>; el tope de la capacidad lo aplica quien llama
        /// (<c>CARP-ARR-003</c>). Un total o una cuota que no son positivos lanzan <see cref="ArgumentOutOfRangeException"/>.
        /// </summary>
        public static long Plazo(decimal totalDolarizado, decimal cuotaMensual)
        {
            if (totalDolarizado <= 0m) throw new ArgumentOutOfRangeException(nameof(totalDolarizado), totalDolarizado, "El total dolarizado debe ser mayor que cero.");
            if (cuotaMensual <= 0m) throw new ArgumentOutOfRangeException(nameof(cuotaMensual), cuotaMensual, "La cuota mensual debe ser mayor que cero.");

            decimal resto = totalDolarizado % cuotaMensual;
            decimal n = (totalDolarizado - resto) / cuotaMensual;
            if (resto != 0m) n += 1m;
            return (long)n;
        }
    }
}

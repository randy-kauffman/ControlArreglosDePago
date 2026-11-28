using System;
using System.Collections.Generic;

namespace Sanic.Carp.Plugins.Formato
{
    /// <summary>
    /// Claves de las columnas del bloque y de los totales que el generador entiende (diseno/03 4.3; portado de <c>Campos</c> del spike 1).
    /// Las claves de los valores simples son libres: el generador no mantiene una lista (la lista "opción ⇒ clave" vive en
    /// <see cref="ClavesDelGenerador"/>), así que la clave <c>moneda</c> (4.3 punto 1) no se agrega aquí.
    /// </summary>
    internal static class Campos
    {
        public const string CuotaNumero = "cuota.numero";
        public const string CuotaFecha = "cuota.fecha";
        public const string CuotaMonto = "cuota.monto";
        public const string CuotaFechaPago = "cuota.fechaPago";
        public const string CuotaMontoPagado = "cuota.montoPagado";
        public const string TotalMontoCuotas = "total.montoCuotas";
        public const string TotalMontoPagado = "total.montoPagado";

        // Bloque de tarjetas del formato TC (diseno/09-arreglo-tarjetas.md 4.4).
        public const string TarjetaOrden = "tarjeta.orden";
        public const string TarjetaNumero = "tarjeta.numero";
        public const string TarjetaSaldoCordobas = "tarjeta.saldoCordobas";
        public const string TarjetaSaldoDolares = "tarjeta.saldoDolares";
        public const string TarjetaSaldoDolarizado = "tarjeta.saldoDolarizado";
        public const string TotalSaldoCordobas = "total.saldoCordobas";
        public const string TotalSaldoDolares = "total.saldoDolares";
        public const string TotalSaldoDolarizado = "total.saldoDolarizado";

        /// <summary>Un bloque está completo solo si trae las cinco columnas del calendario.</summary>
        // Array.AsReadOnly: un arreglo expuesto como IReadOnlyList se puede mutar con un cast (guardia PA5E_GRD_01, cierre del 5e).
        public static readonly IReadOnlyList<string> BloqueCompleto = Array.AsReadOnly(new[]
        {
            CuotaNumero, CuotaFecha, CuotaMonto, CuotaFechaPago, CuotaMontoPagado
        });

        /// <summary>El bloque de tarjetas, si se mapea, trae sus cinco columnas (diseno/09 5.4).</summary>
        public static readonly IReadOnlyList<string> BloqueDeTarjetasCompleto = Array.AsReadOnly(new[]
        {
            TarjetaOrden, TarjetaNumero, TarjetaSaldoCordobas, TarjetaSaldoDolares, TarjetaSaldoDolarizado
        });

        public static readonly IReadOnlyList<string> Totales = Array.AsReadOnly(new[]
        {
            TotalMontoCuotas, TotalMontoPagado, TotalSaldoCordobas, TotalSaldoDolares, TotalSaldoDolarizado
        });

        /// <summary>Tarjetas por arreglo TC (diseno/09 5.2): también las filas del bloque de tarjetas de una plantilla publicada.</summary>
        public const int MaximoDeTarjetas = 10;

        /// <summary>
        /// Capacidad máxima de cualquier versión de plantilla (RF-06, D-16). Mismo valor que <c>GeneradorDeCalendario.PlazoMaximo</c> del
        /// dominio: una prueba de paridad lo compara.
        /// </summary>
        public const int CapacidadMaxima = 60;
    }
}

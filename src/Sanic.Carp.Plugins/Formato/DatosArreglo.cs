using System;
using System.Collections.Generic;

namespace Sanic.Carp.Plugins.Formato
{
    /// <summary>Una cuota tal como la imprime el bloque del formato (diseno/03 1.1, "Cuota: …").</summary>
    internal sealed class CuotaDato
    {
        public int Numero { get; }
        public DateTime Fecha { get; }
        public decimal Monto { get; }
        public DateTime? FechaPago { get; }
        public decimal? MontoPagado { get; }

        public CuotaDato(int numero, DateTime fecha, decimal monto, DateTime? fechaPago = null, decimal? montoPagado = null)
        {
            Numero = numero;
            Fecha = fecha;
            Monto = monto;
            FechaPago = fechaPago;
            MontoPagado = montoPagado;
        }
    }

    /// <summary>Una tarjeta tal como la imprime el bloque de tarjetas del formato TC (diseno/09 4.1). El dolarizado ya viene redondeado (D-56).</summary>
    internal sealed class TarjetaDato
    {
        public int Orden { get; }
        public string Numero { get; }
        public decimal SaldoCordobas { get; }
        public decimal SaldoDolares { get; }
        public decimal SaldoDolarizado { get; }

        public TarjetaDato(int orden, string numero, decimal saldoCordobas, decimal saldoDolares, decimal saldoDolarizado)
        {
            Orden = orden;
            Numero = numero;
            SaldoCordobas = saldoCordobas;
            SaldoDolares = saldoDolares;
            SaldoDolarizado = saldoDolarizado;
        }
    }

    /// <summary>
    /// Datos ya resueltos por la Custom API (instantánea del cliente si el arreglo está congelado, etc.; diseno/03 1.1).
    /// Valores admitidos: string, int, long, decimal, DateTime o null (limpia la celda). double/float se rechazan a propósito.
    /// El generador exige una clave por cada campo simple mapeado, aunque el valor sea <c>null</c> (spike 1, hallazgo 3).
    /// </summary>
    internal sealed class DatosArreglo
    {
        public IReadOnlyDictionary<string, object> Valores { get; }
        public int Plazo { get; }
        public IReadOnlyList<CuotaDato> Cuotas { get; }

        /// <summary>Tarjetas del arreglo TC, en orden; vacía en un préstamo (y el generador las ignora si el mapeo no tiene bloque de tarjetas).</summary>
        public IReadOnlyList<TarjetaDato> Tarjetas { get; }

        public DatosArreglo(IReadOnlyDictionary<string, object> valores, int plazo, IReadOnlyList<CuotaDato> cuotas)
            : this(valores, plazo, cuotas, new TarjetaDato[0])
        {
        }

        public DatosArreglo(IReadOnlyDictionary<string, object> valores, int plazo, IReadOnlyList<CuotaDato> cuotas, IReadOnlyList<TarjetaDato> tarjetas)
        {
            Valores = valores;
            Plazo = plazo;
            Cuotas = cuotas;
            Tarjetas = tarjetas;
        }
    }
}

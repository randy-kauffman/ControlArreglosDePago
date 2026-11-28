using System;
using System.Globalization;
using Sanic.Carp.Plugins.Dominio.Tarjeta;
using Xunit;

namespace Sanic.Carp.Plugins.Tests.Aceptacion.Tarjeta
{
    /// <summary>
    /// Cálculos del arreglo de tarjetas (diseno/09-arreglo-tarjetas.md): saldo dolarizado por tarjeta redondeado a 2 decimales (D-56)
    /// y plazo = techo del total dolarizado entre la cuota, sin decimales (D-47).
    /// </summary>
    public class CalculosDeTarjetaAceptacion
    {
        private static decimal D(string s)
        {
            return decimal.Parse(s, CultureInfo.InvariantCulture);
        }

        // ---- Saldo dolarizado (D-56) ----

        [Theory]
        [InlineData("1000", "100.5", "36.6243", "127.80")]    // 27.3042...+100.5
        [InlineData("0", "250", "36.6243", "250")]            // solo dólares
        [InlineData("36.6243", "0", "36.6243", "1")]          // exacto
        [InlineData("1", "0", "36.6243", "0.03")]             // 0.0273... ⇒ 0.03
        [InlineData("0.18", "0", "36", "0.01")]               // 0.005 ⇒ 0.01: el medio punto se aleja del cero, como ROUND de Excel (el bancario daría 0)
        [InlineData("0.54", "0", "36", "0.02")]               // 0.015 ⇒ 0.02
        [InlineData("0.9", "0", "36", "0.03")]                // 0.025 ⇒ 0.03 (el bancario daría 0.02)
        [InlineData("999999999.99", "999999999.99", "0.0001", "10000999999899.99")]  // extremos de las columnas: sin desborde
        public void SaldoDolarizado_EsCordobasEntreTipoDeCambioMasDolaresRedondeadoA2(string cordobas, string dolares, string tipoCambio, string esperado)
        {
            Assert.Equal(D(esperado), CalculosDeTarjeta.SaldoDolarizado(D(cordobas), D(dolares), D(tipoCambio)));
        }

        [Fact]
        public void SaldoDolarizado_SiempreTieneComoMucho2Decimales()
        {
            var r = CalculosDeTarjeta.SaldoDolarizado(1000m, 0m, 7m);       // 142.857142...

            Assert.Equal(142.86m, r);
            Assert.Equal("142.86", r.ToString(CultureInfo.InvariantCulture));
        }

        [Theory]
        [InlineData("0")]
        [InlineData("-1")]
        public void SaldoDolarizado_ConTipoDeCambioCeroONegativo_LanzaArgumentOutOfRange(string tipoCambio)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculosDeTarjeta.SaldoDolarizado(1m, 1m, D(tipoCambio)));
        }

        [Theory]
        [InlineData("-0.01", "0")]
        [InlineData("0", "-0.01")]
        public void SaldoDolarizado_ConUnSaldoNegativo_LanzaArgumentOutOfRange(string cordobas, string dolares)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculosDeTarjeta.SaldoDolarizado(D(cordobas), D(dolares), 36m));
        }

        // ---- Plazo (D-47) ----

        [Theory]
        [InlineData("768.36", "64.03", 12)]      // exacto
        [InlineData("768.37", "64.03", 13)]      // un centavo de más ⇒ una cuota más
        [InlineData("100", "1000", 1)]           // la cuota cubre todo
        [InlineData("0.01", "0.01", 1)]
        [InlineData("10", "3", 4)]               // 3.333… ⇒ 4
        [InlineData("20", "3", 7)]               // 6.666… ⇒ 7
        [InlineData("2", "3", 1)]                // 0.666… ⇒ 1, sin que el cociente redondeado caiga en un entero
        public void Plazo_EsElTechoDelTotalEntreLaCuota(string total, string cuota, long esperado)
        {
            Assert.Equal(esperado, CalculosDeTarjeta.Plazo(D(total), D(cuota)));
        }

        [Fact]
        public void Plazo_ConUnTotalEnormeYCuotaMinima_NoDesborda()
        {
            Assert.Equal(1000000000000000000L, CalculosDeTarjeta.Plazo(10000000000000000m, 0.01m));
        }

        [Theory]
        [InlineData("0", "10")]
        [InlineData("-1", "10")]
        [InlineData("10", "0")]
        [InlineData("10", "-1")]
        public void Plazo_ConTotalOCuotaNoPositivos_LanzaArgumentOutOfRange(string total, string cuota)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculosDeTarjeta.Plazo(D(total), D(cuota)));
        }
    }
}

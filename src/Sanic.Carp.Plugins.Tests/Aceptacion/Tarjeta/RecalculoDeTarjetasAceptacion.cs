using System;
using System.Collections.Generic;
using System.Linq;
using Sanic.Carp.Plugins.Dominio;
using Sanic.Carp.Plugins.Dominio.Errores;
using Sanic.Carp.Plugins.Dominio.Tarjeta;
using Xunit;

namespace Sanic.Carp.Plugins.Tests.Aceptacion.Tarjeta
{
    /// <summary>Recálculo del arreglo TC desde sus tarjetas (diseno/09 5.2 puntos 4 y 5; D-47, D-49, D-56). IDs: <c>PA12_REC_*</c>.</summary>
    public class RecalculoDeTarjetasAceptacion
    {
        private static DateTime F(int a, int m, int d) { return new DateTime(a, m, d, 0, 0, 0, DateTimeKind.Unspecified); }

        private static DatosDelArregloTc Arreglo(decimal? tipoCambio = 36.6243m, decimal? cuota = 64.03m, int? capacidad = 48, params object[] actuales)
        {
            var valores = new Dictionary<string, object>(StringComparer.Ordinal);
            for (int i = 0; i < actuales.Length; i += 2) valores[(string)actuales[i]] = actuales[i + 1];
            return new DatosDelArregloTc("ARR-000200", tipoCambio, cuota, F(2026, 12, 10), 5, capacidad, valores);
        }

        private static TarjetaParaRecalcular T(int? orden, decimal cordobas, decimal dolares, decimal? dolarizado = null, string nombre = null)
        {
            return new TarjetaParaRecalcular(Guid.NewGuid(), orden, cordobas, dolares, dolarizado, nombre);
        }

        [Fact]
        public void PA12_REC_01_TresTarjetas_TotalesSaldoInicialPlazoYFechaFin()
        {
            var tarjetas = new[] { T(1, 1000m, 100.5m), T(2, 2000m, 201m), T(3, 3000m, 301.5m) };

            var r = RecalculoDeTarjetas.Calcular(Arreglo(), tarjetas);

            Assert.True(r.Ok);
            var a = r.CambiosDelArreglo;
            Assert.Equal(6000m, a["sanic_totalcordobas"]);
            Assert.Equal(603m, a["sanic_totaldolares"]);
            Assert.Equal(766.82m, a["sanic_saldoinicial"]);           // 127.80 + 255.61 + 383.41 (D-56: suma de los redondeados)
            Assert.Equal(12, a["sanic_plazo"]);                        // ceil(766.82 / 64.03) = 12 (D-47)
            Assert.Equal(766.82m, a["sanic_saldoremanente"]);
            Assert.Equal(766.82m, a["sanic_totalpagar"]);
            Assert.Equal(0m, a["sanic_montoabonado"]);
            Assert.Equal(F(2027, 11, 5), a["sanic_fechafin"]);
        }

        [Fact]
        public void PA12_REC_02_CadaTarjetaGuardaSuDolarizadoYSuCodigo()
        {
            var t = T(1, 1000m, 100.5m);

            var r = RecalculoDeTarjetas.Calcular(Arreglo(), new[] { t });

            var cambios = Assert.Single(r.CambiosDeTarjetas);
            Assert.Equal(t.Id, cambios.Key);
            Assert.Equal(127.80m, cambios.Value["sanic_saldodolarizado"]);
            Assert.Equal("ARR-000200-T01", cambios.Value["sanic_nombre"]);
            Assert.False(cambios.Value.ContainsKey("sanic_orden"));      // ya era 1
        }

        [Fact]
        public void PA12_REC_03_AlBorrarUna_LasDeOrdenMayorBajanUnLugar()
        {
            var t1 = T(1, 1m, 1m, 1.03m, "ARR-000200-T01");
            var t3 = T(3, 1m, 1m, 1.03m, "ARR-000200-T03");

            var r = RecalculoDeTarjetas.Calcular(Arreglo(), new[] { t3, t1 });

            var cambio = Assert.Single(r.CambiosDeTarjetas);
            Assert.Equal(t3.Id, cambio.Key);
            Assert.Equal(2, cambio.Value["sanic_orden"]);
            Assert.Equal("ARR-000200-T02", cambio.Value["sanic_nombre"]);
        }

        [Fact]
        public void PA12_REC_04_SinCambios_NoEscribeNada()
        {
            var t = T(1, 1000m, 100.5m, 127.80m, "ARR-000200-T01");
            var arreglo = Arreglo(36.6243m, 64.03m, 48, "sanic_totalcordobas", 1000m, "sanic_totaldolares", 100.5m, "sanic_saldoinicial", 127.80m, "sanic_plazo", 2,
                "sanic_saldoremanente", 127.80m, "sanic_totalpagar", 127.80m, "sanic_montoabonado", 0m, "sanic_fechafin", F(2027, 1, 5));

            var r = RecalculoDeTarjetas.Calcular(arreglo, new[] { t });

            Assert.True(r.Ok);
            Assert.Empty(r.CambiosDeTarjetas);
            Assert.Empty(r.CambiosDelArreglo);
        }

        [Fact]
        public void PA12_REC_05_SinTarjetas_TodoEnCeroYSinPlazoNiFechaFin()
        {
            var r = RecalculoDeTarjetas.Calcular(Arreglo(36.6243m, 64.03m, 48, "sanic_plazo", 12, "sanic_saldoinicial", 766.80m, "sanic_fechafin", F(2027, 11, 5)), new TarjetaParaRecalcular[0]);

            Assert.True(r.Ok);
            Assert.Null(r.CambiosDelArreglo["sanic_plazo"]);
            Assert.Null(r.CambiosDelArreglo["sanic_fechafin"]);
            Assert.Equal(0m, r.CambiosDelArreglo["sanic_saldoinicial"]);
        }

        [Fact]
        public void PA12_REC_06_UnPlazoQueSuperaLaCapacidad_CARP_ARR_003()
        {
            var r = RecalculoDeTarjetas.Calcular(Arreglo(36.6243m, 10m, 48), new[] { T(1, 0m, 1000m) });   // ceil(1000 / 10) = 100

            Assert.False(r.Ok);
            Assert.Equal(CodigosDeError.ARR_003.Crear(48, 48).ToString(), r.Error.ToString());
        }

        [Fact]
        public void PA12_REC_07_UnTotalQueSuperaElMaximoDeUnMonto_CARP_TAR_008()
        {
            var tarjetas = Enumerable.Range(1, 2).Select(i => T(i, 0m, 999999999.99m)).ToArray();

            var r = RecalculoDeTarjetas.Calcular(Arreglo(36.6243m, 999999999m, 48), tarjetas);

            Assert.False(r.Ok);
            Assert.Equal(CodigosDeError.TAR_008.Crear().ToString(), r.Error.ToString());
        }

        [Fact]
        public void PA12_REC_08_ConTarjetasYSinTipoDeCambio_CARP_ARR_006()
        {
            var r = RecalculoDeTarjetas.Calcular(Arreglo(tipoCambio: null), new[] { T(1, 1m, 1m) });

            Assert.Equal(CodigosDeError.ARR_006.Crear("sanic_tipocambio").ToString(), r.Error.ToString());
        }

        [Fact]
        public void PA12_REC_09_CambiarElTipoDeCambio_RecalculaCadaTarjeta()
        {
            var t = T(1, 1000m, 0m, 27.30m, "ARR-000200-T01");

            var r = RecalculoDeTarjetas.Calcular(Arreglo(tipoCambio: 40m), new[] { t });

            Assert.Equal(25m, Assert.Single(r.CambiosDeTarjetas).Value["sanic_saldodolarizado"]);
            Assert.Equal(25m, r.CambiosDelArreglo["sanic_saldoinicial"]);
        }
    }
}

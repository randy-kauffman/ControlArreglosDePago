using System;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Sanic.Carp.Plugins.Dominio;
using Sanic.Carp.Plugins.Dominio.Errores;
using Sanic.Carp.Plugins.Steps;
using Sanic.Carp.Plugins.Tests.Dobles;
using Xunit;
using static Sanic.Carp.Plugins.Tests.Aceptacion.Steps.ApoyoDeArreglo;
using static Sanic.Carp.Plugins.Tests.Aceptacion.Steps.ApoyoDeSteps;

namespace Sanic.Carp.Plugins.Tests.Aceptacion.Steps
{
    /// <summary>
    /// Las tarjetas del arreglo de punta a punta en el pipeline simulado (diseno/09 5.2): alta TC, tarjetas, recálculo (S-42 a S-45) y calendario (S-22). IDs: <c>PA12_TST_*</c>.
    /// </summary>
    public class TarjetaStepsAceptacion
    {
        private const string Tj = TablasDelArea.TarjetaDelArreglo;

        private static EscenarioDeSteps ConTarjetas()
        {
            var e = Escenario();
            e.Registrar(new TarjetaArregloStep());
            e.Registrar(new TarjetaRecalculoStep());
            UnaVersionVigente(e, 48, ProductoCrediticio.Tarjeta);
            UnaVersionVigente(e, 60, ProductoCrediticio.Prestamo);
            return e;
        }

        private static Guid UnaTarjeta(EscenarioDeSteps e, Guid arreglo, string numero, decimal cordobas, decimal dolares)
        {
            return e.ComoOficial.Create(new Entity(Tj)
            {
                ["sanic_arregloid"] = new EntityReference(Arr, arreglo),
                ["sanic_numerotarjeta"] = numero,
                ["sanic_saldocordobas"] = cordobas,
                ["sanic_saldodolares"] = dolares
            });
        }

        private static Entity Tarjeta(EscenarioDeSteps e, Guid id)
        {
            return e.Fila(Tj, id);
        }

        [Fact]
        public void PA12_TST_01_TresTarjetas_FijanSaldoPlazoYCalendarioDelArreglo()
        {
            var e = ConTarjetas();
            var arreglo = e.ComoOficial.Create(UnAltaTc());

            var t1 = UnaTarjeta(e, arreglo, "HUMO 0001", 1000m, 100.5m);
            UnaTarjeta(e, arreglo, "HUMO 0002", 2000m, 201m);
            var t3 = UnaTarjeta(e, arreglo, "HUMO 0003", 3000m, 301.5m);

            Assert.Equal(766.82m, (decimal)Valor(e, arreglo, "sanic_saldoinicial"));
            Assert.Equal(6000m, (decimal)Valor(e, arreglo, "sanic_totalcordobas"));
            Assert.Equal(12, (int)Valor(e, arreglo, "sanic_plazo"));
            Assert.Equal(12, CuotasDe(e, arreglo).Count);
            Assert.Equal("HUMO0001", Tarjeta(e, t1)["sanic_numerotarjeta"]);
            Assert.Equal(127.80m, (decimal)Tarjeta(e, t1)["sanic_saldodolarizado"]);
            Assert.Equal(3, (int)Tarjeta(e, t3)["sanic_orden"]);
            Assert.EndsWith("-T03", (string)Tarjeta(e, t3)["sanic_nombre"]);
        }

        [Fact]
        public void PA12_TST_02_BorrarUnaTarjeta_RenumeraYRecalcula()
        {
            var e = ConTarjetas();
            var arreglo = e.ComoOficial.Create(UnAltaTc());
            UnaTarjeta(e, arreglo, "HUMO1", 1000m, 100.5m);
            var t2 = UnaTarjeta(e, arreglo, "HUMO2", 2000m, 201m);
            var t3 = UnaTarjeta(e, arreglo, "HUMO3", 3000m, 301.5m);

            e.ComoOficial.Delete(Tj, t2);

            Assert.Equal(2, (int)Tarjeta(e, t3)["sanic_orden"]);
            Assert.EndsWith("-T02", (string)Tarjeta(e, t3)["sanic_nombre"]);
            Assert.Equal(511.21m, (decimal)Valor(e, arreglo, "sanic_saldoinicial"));   // 127.80 + 383.41
            Assert.Equal(8, CuotasDe(e, arreglo).Count);                             // ceil(511.21 / 64.03)
        }

        [Fact]
        public void PA12_TST_03_CambiarElTipoDeCambio_RecalculaLasTarjetasYElPlazo()
        {
            var e = ConTarjetas();
            var arreglo = e.ComoOficial.Create(UnAltaTc());
            var t1 = UnaTarjeta(e, arreglo, "HUMO1", 1000m, 0m);

            e.ComoOficial.Update(new Entity(Arr, arreglo) { ["sanic_tipocambio"] = 40m });

            Assert.Equal(25m, (decimal)Tarjeta(e, t1)["sanic_saldodolarizado"]);
            Assert.Equal(25m, (decimal)Valor(e, arreglo, "sanic_saldoinicial"));
            Assert.Single(CuotasDe(e, arreglo));
        }

        [Fact]
        public void PA12_TST_04_QuitarLaUltimaTarjeta_DejaElArregloSinPlazoNiCuotas()
        {
            var e = ConTarjetas();
            var arreglo = e.ComoOficial.Create(UnAltaTc());
            var t1 = UnaTarjeta(e, arreglo, "HUMO1", 1000m, 100.5m);

            e.ComoOficial.Delete(Tj, t1);

            Assert.Null(Valor(e, arreglo, "sanic_plazo"));
            Assert.Empty(CuotasDe(e, arreglo));
        }

        [Fact]
        public void PA12_TST_05_UnaTarjetaEnUnArregloDePrestamo_CARP_TAR_001_YNoQuedaLaFila()
        {
            var e = ConTarjetas();
            var prestamo = e.ComoOficial.Create(UnAlta());

            Rechaza(() => UnaTarjeta(e, prestamo, "HUMO1", 1m, 1m), CodigosDeError.TAR_001);

            Assert.Empty(e.Almacen.Todas(Tj));
        }

        [Fact]
        public void PA12_TST_06_UnPrestamoConElNumeroDeUnaTarjeta_CARP_ARR_032()
        {
            var e = ConTarjetas();
            var tc = e.ComoOficial.Create(UnAltaTc());
            UnaTarjeta(e, tc, "5412 7500", 1m, 1m);

            Rechaza(() => e.ComoOficial.Create(UnAlta()), CodigosDeError.ARR_032, "54127500", "tarjeta");   // UnAlta usa " 5412 7500 "
        }

        [Fact]
        public void PA12_TST_07_UnPlazoQueSuperaLaCapacidad_CARP_ARR_003_YLaTarjetaNoQueda()
        {
            var e = ConTarjetas();
            var arreglo = e.ComoOficial.Create(UnAltaTc("sanic_cuotamensual", 10m));

            Rechaza(() => UnaTarjeta(e, arreglo, "HUMO1", 0m, 1000m), CodigosDeError.ARR_003, 48, 48);

            Assert.Empty(e.Almacen.Todas(Tj));
        }
    }
}

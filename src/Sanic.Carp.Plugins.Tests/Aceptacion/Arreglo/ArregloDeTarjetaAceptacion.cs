using System;
using System.Collections.Generic;
using System.Linq;
using Sanic.Carp.Plugins.Dominio;
using Sanic.Carp.Plugins.Dominio.Arreglo;
using Sanic.Carp.Plugins.Dominio.Calendario;
using Sanic.Carp.Plugins.Dominio.Errores;
using Sanic.Carp.Plugins.Tests.Aceptacion.DominioConversacion;
using Xunit;

namespace Sanic.Carp.Plugins.Tests.Aceptacion.DominioArreglo
{
    /// <summary>
    /// Alta, edición, formalización y calendario de un arreglo de Tarjeta (diseno/09-arreglo-tarjetas.md 4.3, 5.1, 5.3; D-46, D-47, D-49, D-54). IDs: <c>PA12_TC_*</c>.
    /// </summary>
    public class ArregloDeTarjetaAceptacion
    {
        private static readonly DateTime Ahora = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
        private static readonly Guid Actor = Guid.NewGuid();
        private static readonly Guid IdDelArreglo = Guid.NewGuid();
        private static readonly Guid IdDeLaVersion = Guid.NewGuid();
        private const string TablaVersion = "sanic_carp_tbl_versionplantilla";

        private static DateTime F(int a, int m, int d) { return new DateTime(a, m, d, 0, 0, 0, DateTimeKind.Unspecified); }
        private static ValorDeOpcion Op(int v) { return new ValorDeOpcion(v); }
        private static ValorDeOpcion Tarjeta { get { return Op((int)ProductoCrediticio.Tarjeta); } }
        private static ValorDeOpcion Prestamo { get { return Op((int)ProductoCrediticio.Prestamo); } }

        private static Dictionary<string, object> D(params object[] pares)
        {
            var d = new Dictionary<string, object>(StringComparer.Ordinal);
            for (int i = 0; i < pares.Length; i += 2) d[(string)pares[i]] = pares[i + 1];
            return d;
        }

        /// <summary>Un alta TC completa de una persona: sin número, saldos ni plazo (D-54, D-47).</summary>
        private static Dictionary<string, object> AltaTc(params object[] cambios)
        {
            var d = D("sanic_producto", Tarjeta, "sanic_tipo", Op((int)TipoDeArreglo.Temporal), "sanic_cuotamensual", 64.03m, "sanic_fechainicio", F(2026, 12, 10),
                "sanic_tipocambio", 36.6243m, "sanic_diapago", 5, "sanic_cuentadebitar", "cuenta-1", "sanic_fechaformalizacion", F(2026, 11, 28),
                "sanic_canalorigen", Op((int)CanalDeOrigen.Presencial));
            for (int i = 0; i < cambios.Length; i += 2) d[(string)cambios[i]] = cambios[i + 1];
            return d;
        }

        private static ResultadoDeEvaluacion Alta(Dictionary<string, object> target, ConsecutivosFalsos consecutivos = null, int vigentes = 1)
        {
            var versiones = Enumerable.Range(0, vigentes).Select(i => new VersionVigente(IdDeLaVersion, 48)).ToList();
            return ReglasDeArreglo.EvaluarAlta(new PedidoDeAlta(target, new IdentidadContadora(Actor)), versiones, consecutivos ?? new ConsecutivosFalsos());
        }

        /// <summary>La pre-imagen de un Borrador TC con tres tarjetas: saldo dolarizado 768.36, plazo 12 (D-47).</summary>
        private static Dictionary<string, object> PreviaTc(bool congelado = false, params object[] mas)
        {
            var d = new Dictionary<string, object>(StringComparer.Ordinal);
            foreach (var c in ReglasDeArreglo.ColumnasDeLaPreImagenDeActualizacion) d[c] = null;
            d["statecode"] = Op(Estados.De(EstadoDeArreglo.Borrador).StateCode);
            d["statuscode"] = Op(Estados.De(EstadoDeArreglo.Borrador).StatusCode);
            d["sanic_nombre"] = "ARR-000200";
            d["sanic_producto"] = Tarjeta;
            d["sanic_tipo"] = Op((int)TipoDeArreglo.Temporal);
            d["sanic_moneda"] = Op((int)Moneda.Dolares);
            d["sanic_canalorigen"] = Op((int)CanalDeOrigen.Presencial);
            d["sanic_saldoinicial"] = 768.36m;
            d["sanic_montoabonado"] = 0m;
            d["sanic_saldoremanente"] = 768.36m;
            d["sanic_plazo"] = 12;
            d["sanic_cuotamensual"] = 64.03m;
            d["sanic_totalpagar"] = 768.36m;
            d["sanic_fechainicio"] = F(2026, 12, 10);
            d["sanic_fechafin"] = F(2027, 11, 5);
            d["sanic_cuentadebitar"] = "cuenta-1";
            d["sanic_fechaformalizacion"] = F(2026, 11, 28);
            d["sanic_versionplantillaid"] = new ReferenciaDeEntidad(TablaVersion, IdDeLaVersion);
            d["sanic_cantidadreaperturas"] = 0;
            d["sanic_tipocambio"] = 36.6243m;
            d["sanic_congelacargos"] = true;
            d["sanic_diapago"] = 5;
            d["sanic_totalcordobas"] = 6000m;
            d["sanic_totaldolares"] = 603m;
            if (congelado)
            {
                d["sanic_fechacongelamiento"] = new DateTime(2026, 11, 28, 9, 0, 0, DateTimeKind.Utc);
                d["sanic_instantaneanombre"] = "Cliente HUMO";
            }
            for (int i = 0; i < mas.Length; i += 2) d[(string)mas[i]] = mas[i + 1];
            return d;
        }

        private static ResultadoDeEvaluacion Act(Dictionary<string, object> target, Dictionary<string, object> previa, ConsecutivosFalsos consecutivos = null)
        {
            var pedido = new PedidoDeActualizacion(IdDelArreglo, target, previa, new IdentidadContadora(Actor), Ahora, new LecturasFalsas(48));
            return ReglasDeArreglo.EvaluarActualizacion(pedido, consecutivos ?? new ConsecutivosFalsos(), new JefaturaFalsa(false));
        }

        private static void AssertRechazo(ResultadoDeEvaluacion r, DefinicionDeError esperado, params object[] marcadores)
        {
            Assert.False(r.Permitida);
            Assert.Equal(esperado.Crear(marcadores).ToString(), r.Error.ToString());
        }

        // ---------------------------------------------------------------- alta

        [Fact]
        public void PA12_TC_01_UnAltaTc_NaceSinTarjetas_EnDolares_ConSaldoYTotalesEnCero_YSinPlazoNiCalendario()
        {
            var consecutivos = new ConsecutivosFalsos();

            var r = Alta(AltaTc(), consecutivos);

            Assert.True(r.Permitida, r.Error == null ? "" : r.Error.ToString());
            var e = r.Escribir.ToDictionary(p => p.Key, p => p.Value);
            Assert.Equal((int)Moneda.Dolares, ((ValorDeOpcion)e["sanic_moneda"]).Valor);
            Assert.Equal(0m, e["sanic_montoabonado"]);
            Assert.Equal(0m, e["sanic_saldoinicial"]);
            Assert.Equal(0m, e["sanic_totalcordobas"]);
            Assert.Equal(0m, e["sanic_totaldolares"]);
            Assert.Equal(0, e["sanic_cantidadreaperturas"]);
            Assert.Equal(IdDeLaVersion, ((ReferenciaDeEntidad)e["sanic_versionplantillaid"]).Id);
            Assert.False(e.ContainsKey("sanic_numeroproducto"));
            Assert.False(e.ContainsKey("sanic_plazo"));
            Assert.False(e.ContainsKey("sanic_fechafin"));
            Assert.False(e.ContainsKey("sanic_saldoremanente"));
            Assert.Empty(consecutivos.LlamadasDeProductos);   // sin número no hay CARP-ARR-032
        }

        [Fact]
        public void PA12_TC_02_UnAltaTcSinSusObligatorias_CARP_ARR_006_EnOrden()
        {
            var target = AltaTc();
            foreach (var c in new[] { "sanic_cuotamensual", "sanic_fechainicio", "sanic_tipocambio", "sanic_diapago" }) target.Remove(c);

            AssertRechazo(Alta(target), CodigosDeError.ARR_006, "sanic_cuotamensual, sanic_fechainicio, sanic_tipocambio, sanic_diapago");
        }

        public static TheoryData<string, object> ValoresQueEnTcSonDelSistema()
        {
            return new TheoryData<string, object>
            {
                { "sanic_numeroproducto", "AB12" },
                { "sanic_saldoinicial", 100m },
                { "sanic_montoabonado", 5m },
                { "sanic_plazo", 3 },
                { "sanic_moneda", new ValorDeOpcion((int)Moneda.Cordobas) },
            };
        }

        [Theory]
        [MemberData(nameof(ValoresQueEnTcSonDelSistema))]
        public void PA12_TC_03_UnAltaTcConUnValorQueEnTarjetaEsDelSistema_CARP_ARR_009(string columna, object valor)
        {
            AssertRechazo(Alta(AltaTc(columna, valor)), CodigosDeError.ARR_009, columna);
        }

        [Fact]
        public void PA12_TC_04_UnAltaTcQueMandaDolaresYAbonoCero_Pasa()
        {
            var r = Alta(AltaTc("sanic_moneda", new ValorDeOpcion((int)Moneda.Dolares), "sanic_montoabonado", 0m));

            Assert.True(r.Permitida);
        }

        [Fact]
        public void PA12_TC_05_UnAltaTcConCuotaCero_CARP_ARR_007()
        {
            AssertRechazo(Alta(AltaTc("sanic_cuotamensual", 0m)), CodigosDeError.ARR_007);
        }

        [Fact]
        public void PA12_TC_06_UnAltaTcSinVersionVigente_CARP_ARR_001()
        {
            AssertRechazo(Alta(AltaTc(), vigentes: 0), CodigosDeError.ARR_001);
        }

        [Fact]
        public void PA12_TC_07_UnAltaDePrestamo_SigueIgual_ConNumeroYMontos()
        {
            var r = Alta(D("sanic_producto", Prestamo, "sanic_numeroproducto", " ab12 ", "sanic_saldoinicial", 1000m, "sanic_montoabonado", 0m,
                "sanic_cuotamensual", 300m, "sanic_plazo", 4, "sanic_fechainicio", F(2026, 11, 5)));

            Assert.True(r.Permitida);
            var e = r.Escribir.ToDictionary(p => p.Key, p => p.Value);
            Assert.Equal("AB12", e["sanic_numeroproducto"]);
            Assert.False(e.ContainsKey("sanic_totalcordobas"));
            Assert.False(e.ContainsKey("sanic_moneda"));
        }

        // ---------------------------------------------------------------- edición

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void PA12_TC_10_CambiarElProductoDeUnBorrador_CARP_ARR_033(bool deTarjetaAPrestamo)
        {
            var previa = PreviaTc();
            if (!deTarjetaAPrestamo) previa["sanic_producto"] = Prestamo;

            AssertRechazo(Act(D("sanic_producto", deTarjetaAPrestamo ? Prestamo : Tarjeta), previa), CodigosDeError.ARR_033);
        }

        [Fact]
        public void PA12_TC_11_CambiarLaCuotaDeUnBorradorTc_Pasa_SinCalcularMontosNiPlazo()
        {
            var r = Act(D("sanic_cuotamensual", 100m), PreviaTc());

            Assert.True(r.Permitida, r.Error == null ? "" : r.Error.ToString());
            Assert.DoesNotContain(r.Escribir, p => p.Key == "sanic_saldoremanente" || p.Key == "sanic_plazo");
        }

        [Theory]
        [MemberData(nameof(ValoresQueEnTcSonDelSistema))]
        public void PA12_TC_12_EditarEnUnTcUnValorQueEsDelSistema_CARP_ARR_009(string columna, object valor)
        {
            AssertRechazo(Act(D(columna, valor), PreviaTc()), CodigosDeError.ARR_009, columna);
        }

        [Theory]
        [InlineData("sanic_tipocambio")]
        [InlineData("sanic_diapago")]
        [InlineData("sanic_cuotamensual")]
        [InlineData("sanic_fechainicio")]
        public void PA12_TC_13_VaciarUnaObligatoriaDeUnTc_CARP_ARR_006(string columna)
        {
            AssertRechazo(Act(D(columna, null), PreviaTc()), CodigosDeError.ARR_006, columna);
        }

        [Fact]
        public void PA12_TC_14_CambiarElDiaDePago_RecalculaLaFechaDelUltimoPago()
        {
            var r = Act(D("sanic_diapago", 31), PreviaTc());

            Assert.True(r.Permitida);
            Assert.Equal(F(2027, 11, 30), r.Escribir.Single(p => p.Key == "sanic_fechafin").Value);   // la cuota 12 vence en noviembre: 30
        }

        [Fact]
        public void PA12_TC_15_UnTcCongelado_NoCambiaElTipoDeCambio_CARP_ARR_011()
        {
            AssertRechazo(Act(D("sanic_tipocambio", 36.7m), PreviaTc(congelado: true)), CodigosDeError.ARR_011, "sanic_tipocambio");
        }

        // ---------------------------------------------------------------- formalizar (D-54)

        [Fact]
        public void PA12_TC_20_FormalizarUnTc_NoAsignaNumeroNiPideProvisional()
        {
            var consecutivos = new ConsecutivosFalsos();
            var target = D("statecode", Op(Estados.De(EstadoDeArreglo.Vigente).StateCode), "statuscode", Op(Estados.De(EstadoDeArreglo.Vigente).StatusCode));

            var r = Act(target, PreviaTc(congelado: true), consecutivos);

            Assert.True(r.Permitida, r.Error == null ? "" : r.Error.ToString());
            var e = r.Escribir.ToDictionary(p => p.Key, p => p.Value);
            Assert.False(e.ContainsKey("sanic_numeroarreglo"));
            Assert.Equal(Actor, ((ReferenciaDeEntidad)e["sanic_formalizadoporid"]).Id);
            Assert.Equal(Ahora, e["sanic_fechaformalizado"]);
            Assert.Empty(consecutivos.Llamadas);
        }

        [Fact]
        public void PA12_TC_21_FormalizarUnTcSinCongelar_CARP_ARR_019()
        {
            var target = D("statecode", Op(Estados.De(EstadoDeArreglo.Vigente).StateCode), "statuscode", Op(Estados.De(EstadoDeArreglo.Vigente).StatusCode));

            AssertRechazo(Act(target, PreviaTc()), CodigosDeError.ARR_019);
        }

        [Fact]
        public void PA12_TC_22_FormalizarUnTcConUnaTarjetaEnOtroVigente_CARP_ARR_030()
        {
            var consecutivos = new ConsecutivosFalsos { TarjetasEnVigentes = new[] { "tarjeta HUMO1 en ARR-000201" } };
            var target = D("statecode", Op(Estados.De(EstadoDeArreglo.Vigente).StateCode), "statuscode", Op(Estados.De(EstadoDeArreglo.Vigente).StatusCode));

            AssertRechazo(Act(target, PreviaTc(congelado: true), consecutivos), CodigosDeError.ARR_030, "tarjeta HUMO1 en ARR-000201");
        }

        [Fact]
        public void PA12_TC_23_ReabrirUnTcTerminadoConUnaTarjetaEnOtroVigente_CARP_ARR_031()
        {
            var consecutivos = new ConsecutivosFalsos { TarjetasEnVigentes = new[] { "tarjeta HUMO1 en ARR-000201" } };
            var previa = PreviaTc(congelado: true, "statecode", Op(Estados.De(EstadoDeArreglo.Terminado).StateCode), "statuscode", Op(Estados.De(EstadoDeArreglo.Terminado).StatusCode),
                "sanic_fechatermino", new DateTime(2026, 11, 28, 10, 0, 0, DateTimeKind.Utc));
            var target = D("statecode", Op(Estados.De(EstadoDeArreglo.Vigente).StateCode), "statuscode", Op(Estados.De(EstadoDeArreglo.Vigente).StatusCode),
                "sanic_motivoreapertura", "corregir un pago");
            var pedido = new PedidoDeActualizacion(IdDelArreglo, target, previa, new IdentidadContadora(Actor), Ahora, new LecturasFalsas(48));

            AssertRechazo(ReglasDeArreglo.EvaluarActualizacion(pedido, consecutivos, new JefaturaFalsa(true)), CodigosDeError.ARR_031, "tarjeta HUMO1 en ARR-000201");
            Assert.Empty(consecutivos.LlamadasDeVigentes);   // un TC no tiene número de crédito
        }

        // ---------------------------------------------------------------- calendario (D-46)

        [Fact]
        public void PA12_TC_30_ElCalendarioTc_LaPrimeraEnLaFechaDeInicio_YDesdeLaSegundaElDiaDePagoDelMesSiguiente()
        {
            var plan = ReglasDeArreglo.PlanificarCalendarioDeTarjeta(768.37m, 64.03m, 13, F(2026, 12, 10), 5);

            Assert.True(plan.Ok);
            Assert.Equal(13, plan.Cuotas.Count);
            Assert.Equal(F(2026, 12, 10), plan.Cuotas[0].FechaVencimiento);
            Assert.Equal(F(2027, 1, 5), plan.Cuotas[1].FechaVencimiento);
            Assert.Equal(F(2027, 12, 5), plan.Cuotas[12].FechaVencimiento);
            Assert.All(plan.Cuotas.Take(12), c => Assert.Equal(64.03m, c.Monto));
            Assert.Equal(0.01m, plan.Cuotas[12].Monto);                       // 768.37 − 64.03 × 12
        }

        [Fact]
        public void PA12_TC_31_ElDiaDePago31EnUnMesCorto_VenceElUltimoDiaDelMes()
        {
            var plan = ReglasDeArreglo.PlanificarCalendarioDeTarjeta(300m, 100m, 3, F(2027, 1, 20), 31);

            Assert.Equal(new[] { F(2027, 1, 20), F(2027, 2, 28), F(2027, 3, 31) }, plan.Cuotas.Select(c => c.FechaVencimiento).ToArray());
        }

        [Fact]
        public void PA12_TC_32_ElDiaDePagoAntesQueLaFechaDeInicio_LaSegundaIgualVaAlMesSiguiente()
        {
            // Pago el 25 de enero y día de pago 5: la segunda cuota es el 5 de febrero, no el 5 de enero.
            var plan = ReglasDeArreglo.PlanificarCalendarioDeTarjeta(200m, 100m, 2, F(2027, 1, 25), 5);

            Assert.Equal(F(2027, 2, 5), plan.Cuotas[1].FechaVencimiento);
        }

        [Fact]
        public void PA12_TC_33_SinPlazo_ElTcNoTieneCalendario()
        {
            var plan = ReglasDeArreglo.PlanificarCalendarioDeTarjeta(0m, 64.03m, null, F(2026, 12, 10), 5);

            Assert.True(plan.Ok);
            Assert.Empty(plan.Cuotas);
        }

        [Fact]
        public void PA12_TC_34_ConPlazoYSinDiaDePago_CARP_ARR_006()
        {
            var plan = ReglasDeArreglo.PlanificarCalendarioDeTarjeta(768.36m, 64.03m, 12, F(2026, 12, 10), null);

            Assert.False(plan.Ok);
            Assert.Equal(CodigosDeError.ARR_006.Crear("sanic_diapago").ToString(), plan.Error.ToString());
        }

        [Fact]
        public void PA12_TC_35_LaFechaFinDeUnTc_EsElVencimientoDeLaUltimaCuota()
        {
            Assert.Equal(F(2026, 12, 10), GeneradorDeCalendario.FechaFinDeTarjeta(F(2026, 12, 10), 5, 1));
            Assert.Equal(F(2027, 11, 5), GeneradorDeCalendario.FechaFinDeTarjeta(F(2026, 12, 10), 5, 12));
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Sanic.Carp.Plugins.Dominio;
using Sanic.Carp.Plugins.Dominio.Errores;
using Sanic.Carp.Plugins.Dominio.Plantilla;
using Sanic.Carp.Plugins.Tests.Aceptacion.DominioConversacion;
using Sanic.Carp.Plugins.Tests.Aceptacion.Steps;
using Xunit;

namespace Sanic.Carp.Plugins.Tests.Aceptacion.DominioVersion
{
    /// <summary>
    /// Versión de plantilla por producto (diseno/09-arreglo-tarjetas.md 4.4 y 5.4; D-53, D-55): el producto y el prefijo del archivo son columnas vigiladas, el producto es
    /// obligatorio para crear y publicar, una versión anterior a 1.2.0 (producto vacío) puede completarlos en cualquier estado, y el mapeo se valida según el producto.
    /// IDs: <c>PA12_VPP_*</c>.
    /// </summary>
    public class VersionPorProductoAceptacion
    {
        private static readonly Guid Actor = Guid.NewGuid();
        private static readonly DateTime Ahora = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
        private const string Huella = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08";

        private static Dictionary<string, object> D(params object[] pares)
        {
            var d = new Dictionary<string, object>(StringComparer.Ordinal);
            for (int i = 0; i < pares.Length; i += 2) d[(string)pares[i]] = pares[i + 1];
            return d;
        }

        private static ValorDeOpcion P(ProductoCrediticio p) { return new ValorDeOpcion((int)p); }
        private static ValorDeOpcion E(EstadoDeVersionDePlantilla e) { return new ValorDeOpcion((int)e); }

        private static Dictionary<string, object> Previa(EstadoDeVersionDePlantilla estado, ProductoCrediticio? producto, string prefijo = null)
        {
            var publicada = estado != EstadoDeVersionDePlantilla.Borrador;
            return D("statecode", new ValorDeOpcion(Estados.Activo), "statuscode", new ValorDeOpcion(Estados.StatusPorDefecto(Estados.Activo)),
                "sanic_nombre", "v07", "sanic_estado", E(estado), "sanic_capacidad", 60,
                "sanic_huella", publicada ? Huella : null, "sanic_fechaaprobacion", publicada ? (object)Ahora : null,
                "sanic_aprobadoporid", publicada ? new ReferenciaDeEntidad("systemuser", Guid.NewGuid()) : null,
                "sanic_producto", producto.HasValue ? P(producto.Value) : null, "sanic_prefijoarchivo", prefijo);
        }

        private static DecisionDeVersion Eval(Dictionary<string, object> target, Dictionary<string, object> previa, bool sistema = false)
        {
            return ReglasDeVersion.EvaluarActualizacion(new PedidoDeVersion(target, previa, new IdentidadContadora(Actor, sistema: sistema)));
        }

        private static ResultadoDeEvaluacion Alta(Dictionary<string, object> target, bool sistema = false)
        {
            return ReglasDeVersion.EvaluarAlta(new PedidoDeAltaDeVersion(target, new IdentidadContadora(Actor, sistema: sistema)));
        }

        private static void AssertRechazo(DecisionDeVersion d, DefinicionDeError esperado)
        {
            Assert.False(d.Resultado.Permitida);
            Assert.Equal(esperado.Crear().ToString(), d.Resultado.Error.ToString());
        }

        // ---- Columnas vigiladas ----

        [Fact]
        public void PA12_VPP_01_ElProductoYElPrefijoSonColumnasVigiladas()
        {
            Assert.Contains("sanic_producto", ReglasDeVersion.ColumnasDeLaPreImagen);
            Assert.Contains("sanic_prefijoarchivo", ReglasDeVersion.ColumnasDeLaPreImagen);
            Assert.Equal(10, ReglasDeVersion.ColumnasDeLaPreImagen.Count);
        }

        // ---- Alta ----

        [Fact]
        public void PA12_VPP_02_AltaSinProducto_CARP_VER_015()
        {
            var r = Alta(D("sanic_nombre", "v01"));

            Assert.False(r.Permitida);
            Assert.Equal(CodigosDeError.VER_015.Crear().ToString(), r.Error.ToString());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(159460009)]
        public void PA12_VPP_03_AltaConUnProductoNoDefinido_CARP_VER_015(int valor)
        {
            var r = Alta(D("sanic_nombre", "v01", "sanic_producto", new ValorDeOpcion(valor)));

            Assert.False(r.Permitida);
            Assert.Equal("CARP-VER-015", r.Error.Codigo);
        }

        [Theory]
        [InlineData(ProductoCrediticio.Prestamo)]
        [InlineData(ProductoCrediticio.Tarjeta)]
        public void PA12_VPP_04_AltaConProducto_Permite(ProductoCrediticio producto)
        {
            Assert.True(Alta(D("sanic_nombre", "v01", "sanic_producto", P(producto), "sanic_prefijoarchivo", "F-NIC-0000052")).Permitida);
        }

        [Fact]
        public void PA12_VPP_05_AltaDelSistemaSinProducto_Permite()
        {
            Assert.True(Alta(D("sanic_nombre", "v01"), sistema: true).Permitida);
        }

        // ---- Borrador ----

        [Fact]
        public void PA12_VPP_06_EnBorradorSeCambiaElProductoYElPrefijo()
        {
            var d = Eval(D("sanic_producto", P(ProductoCrediticio.Tarjeta), "sanic_prefijoarchivo", null), Previa(EstadoDeVersionDePlantilla.Borrador, ProductoCrediticio.Prestamo, "F-NIC"));

            Assert.True(d.Resultado.Permitida);
            Assert.False(d.Publica);
        }

        [Fact]
        public void PA12_VPP_07_EnBorradorQuitarElProducto_CARP_VER_015()
        {
            AssertRechazo(Eval(D("sanic_producto", null), Previa(EstadoDeVersionDePlantilla.Borrador, ProductoCrediticio.Prestamo)), CodigosDeError.VER_015);
        }

        [Fact]
        public void PA12_VPP_08_PublicarSinProducto_CARP_VER_015()
        {
            AssertRechazo(Eval(D("sanic_estado", E(EstadoDeVersionDePlantilla.Vigente)), Previa(EstadoDeVersionDePlantilla.Borrador, null)), CodigosDeError.VER_015);
        }

        [Theory]
        [InlineData("sanic_producto")]
        [InlineData("sanic_prefijoarchivo")]
        public void PA12_VPP_09_PublicarCambiandoElProductoOElPrefijo_CARP_VER_013(string columna)
        {
            object valor = columna == "sanic_producto" ? (object)P(ProductoCrediticio.Tarjeta) : "OTRO";
            var target = D("sanic_estado", E(EstadoDeVersionDePlantilla.Vigente), columna, valor);

            AssertRechazo(Eval(target, Previa(EstadoDeVersionDePlantilla.Borrador, ProductoCrediticio.Prestamo)), CodigosDeError.VER_013);
        }

        [Fact]
        public void PA12_VPP_10_PublicarConProducto_EsPublicar()
        {
            var d = Eval(D("sanic_estado", E(EstadoDeVersionDePlantilla.Vigente)), Previa(EstadoDeVersionDePlantilla.Borrador, ProductoCrediticio.Tarjeta));

            Assert.True(d.Resultado.Permitida);
            Assert.True(d.Publica);
        }

        // ---- Fuera de Borrador ----

        [Theory]
        [InlineData(EstadoDeVersionDePlantilla.Vigente, "sanic_producto")]
        [InlineData(EstadoDeVersionDePlantilla.Vigente, "sanic_prefijoarchivo")]
        [InlineData(EstadoDeVersionDePlantilla.Historica, "sanic_producto")]
        public void PA12_VPP_11_ConProductoYaFijado_CambiarloFueraDeBorrador_CARP_VER_003(EstadoDeVersionDePlantilla estado, string columna)
        {
            object valor = columna == "sanic_producto" ? (object)P(ProductoCrediticio.Tarjeta) : "OTRO";

            AssertRechazo(Eval(D(columna, valor), Previa(estado, ProductoCrediticio.Prestamo, "F-NIC-0000052")), CodigosDeError.VER_003);
        }

        // ---- Migración de 1.1.0 (diseno/09 8): la v07 Vigente sin producto ----

        [Theory]
        [InlineData(EstadoDeVersionDePlantilla.Vigente)]
        [InlineData(EstadoDeVersionDePlantilla.Historica)]
        public void PA12_VPP_12_UnaVersionSinProducto_CompletaProductoYPrefijoEnCualquierEstado(EstadoDeVersionDePlantilla estado)
        {
            var d = Eval(D("sanic_producto", P(ProductoCrediticio.Prestamo), "sanic_prefijoarchivo", "F-NIC-0000052"), Previa(estado, null));

            Assert.True(d.Resultado.Permitida);
            Assert.False(d.Publica);
        }

        [Fact]
        public void PA12_VPP_13_LaMigracionNoAdmiteOtrosCambios_CARP_VER_003()
        {
            var target = D("sanic_producto", P(ProductoCrediticio.Prestamo), "sanic_capacidad", 48);

            AssertRechazo(Eval(target, Previa(EstadoDeVersionDePlantilla.Vigente, null)), CodigosDeError.VER_003);
        }

        [Fact]
        public void PA12_VPP_14_LaMigracionSoloElPrefijoSinProducto_CARP_VER_003()
        {
            // Sin producto no hay migración: el prefijo solo no completa nada y la versión sigue Vigente.
            AssertRechazo(Eval(D("sanic_prefijoarchivo", "F-NIC-0000052"), Previa(EstadoDeVersionDePlantilla.Vigente, null)), CodigosDeError.VER_003);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(159460009)]
        public void PA12_VPP_15_LaMigracionConUnProductoNoDefinido_CARP_VER_003(int valor)
        {
            AssertRechazo(Eval(D("sanic_producto", new ValorDeOpcion(valor)), Previa(EstadoDeVersionDePlantilla.Vigente, null)), CodigosDeError.VER_003);
        }

        // ---- Mapeo según el producto (5.4) ----

        private static List<FilaDeMapeo> MapeoTc()
        {
            const string h = "ARP ESPECIAL";
            Func<string, CampoMapeable, FilaDeMapeo> s = (c, campo) => new FilaDeMapeo(h, c, TipoDeMapeo.ValorSimple, campo);
            Func<string, CampoMapeable, FilaDeMapeo> t = (c, campo) => new FilaDeMapeo(h, c, TipoDeMapeo.ColumnaDeBloqueDeTarjetas, campo, 10);
            Func<string, CampoMapeable, FilaDeMapeo> b = (c, campo) => new FilaDeMapeo(h, c, TipoDeMapeo.ColumnaDeBloqueDeCuotas, campo, 48);
            return new List<FilaDeMapeo>
            {
                s("C4", CampoMapeable.FechaDeFormalizacion), s("E4", CampoMapeable.OficialDeArreglo), s("E8", CampoMapeable.CongelaCargosEIntereses),
                s("C9", CampoMapeable.SaldoInicial), s("E9", CampoMapeable.CuotaMensual), s("C10", CampoMapeable.DiaDePago), s("E12", CampoMapeable.TipoDeCambio),
                t("A15", CampoMapeable.TarjetaOrden), t("B15", CampoMapeable.TarjetaNumero), t("C15", CampoMapeable.TarjetaSaldoEnCordobas),
                t("D15", CampoMapeable.TarjetaSaldoEnDolares), t("E15", CampoMapeable.TarjetaSaldoDolarizado),
                new FilaDeMapeo(h, "E25", TipoDeMapeo.TotalCalculado, CampoMapeable.TotalSaldosDolarizados),
                b("A62", CampoMapeable.CuotaNumero), b("B62", CampoMapeable.CuotaFechaDeVencimiento), b("C62", CampoMapeable.CuotaMonto),
                b("D62", CampoMapeable.CuotaFechaDePago), b("E62", CampoMapeable.CuotaMontoPagado),
            };
        }

        private static IReadOnlyList<ErrorDeNegocio> Validar(ProductoCrediticio producto, List<FilaDeMapeo> filas, int capacidad)
        {
            return ValidadorDePublicacion.Validar(capacidad, filas, producto);
        }

        [Fact]
        public void PA12_VPP_16_ElMapeoTcEnUnaVersionDeTarjeta_EsPublicable()
        {
            Assert.Empty(Validar(ProductoCrediticio.Tarjeta, MapeoTc(), 48));
        }

        [Fact]
        public void PA12_VPP_17_ElMapeoV07EnUnaVersionDePrestamo_EsPublicable()
        {
            Assert.Empty(Validar(ProductoCrediticio.Prestamo, ApoyoDeVersion.MapeoV07(), 60));
        }

        [Fact]
        public void PA12_VPP_18_ElBloqueDeTarjetasEnUnaVersionDePrestamo_CARP_VER_007()
        {
            var errores = Validar(ProductoCrediticio.Prestamo, MapeoTc(), 48);

            Assert.Contains(errores, e => e.Codigo == "CARP-VER-007" && e.Mensaje.Contains("una versión de préstamo no lleva el bloque de tarjetas"));
        }

        [Theory]
        [InlineData(CampoMapeable.TipoDeCambio, "Tipo de cambio")]
        [InlineData(CampoMapeable.CongelaCargosEIntereses, "Congela cargos e intereses")]
        [InlineData(CampoMapeable.DiaDePago, "Día de pago")]
        public void PA12_VPP_19_UnCampoDeTarjetaEnUnaVersionDePrestamo_CARP_VER_007(CampoMapeable campo, string etiqueta)
        {
            var filas = ApoyoDeVersion.MapeoV07();
            filas.Add(new FilaDeMapeo(ApoyoDeVersion.HojaFormato, "H40", TipoDeMapeo.ValorSimple, campo));

            var errores = Validar(ProductoCrediticio.Prestamo, filas, 60);

            Assert.Single(errores);
            Assert.Contains("una versión de préstamo no mapea '" + etiqueta + "'", errores[0].Mensaje);
        }

        [Fact]
        public void PA12_VPP_20_UnaVersionDeTarjetaSinBloqueDeTarjetas_CARP_VER_007()
        {
            var filas = MapeoTc().Where(f => f.Tipo != TipoDeMapeo.ColumnaDeBloqueDeTarjetas).ToList();

            var errores = Validar(ProductoCrediticio.Tarjeta, filas, 48);

            Assert.Single(errores);
            Assert.Contains("una versión de tarjeta tiene que mapear el bloque de tarjetas", errores[0].Mensaje);
        }

        [Theory]
        [InlineData(CampoMapeable.NumeroDeArreglo, "Número de arreglo")]
        [InlineData(CampoMapeable.MontoAbonado, "Monto abonado")]
        public void PA12_VPP_21_NumeroDeArregloOMontoAbonadoEnUnaVersionDeTarjeta_CARP_VER_007(CampoMapeable campo, string etiqueta)
        {
            var filas = MapeoTc();
            filas.Add(new FilaDeMapeo("ARP ESPECIAL", "H40", TipoDeMapeo.ValorSimple, campo));

            var errores = Validar(ProductoCrediticio.Tarjeta, filas, 48);

            Assert.Single(errores);
            Assert.Contains("una versión de tarjeta no mapea '" + etiqueta + "'", errores[0].Mensaje);
        }

        [Fact]
        public void PA12_VPP_22_LaGeometriaSeValidaIgualConProducto()
        {
            var filas = MapeoTc().Where(f => f.Campo != CampoMapeable.TarjetaNumero).ToList();

            var errores = Validar(ProductoCrediticio.Tarjeta, filas, 48);

            Assert.Contains(errores, e => e.Mensaje.Contains("el bloque de tarjetas está incompleto"));
        }

        // ---- PublicacionDeVersion pasa el producto al validador ----

        [Fact]
        public void PA12_VPP_23_PublicarUnaVersionDePrestamoConElMapeoTc_SeRechazaAntesDeAbrirElArchivo()
        {
            var lecturas = new LecturasDeVersionContadoras { Archivo = new byte[] { 1 }, Filas = MapeoTc() };
            var prueba = new PruebaDeGeneracionContadora();

            var r = PublicacionDeVersion.Publicar(new PedidoDePublicacion(Guid.NewGuid(), 48, Actor, Ahora, lecturas, prueba, ProductoCrediticio.Prestamo));

            Assert.False(r.Permitida);
            Assert.Equal("CARP-VER-007", r.Error.Codigo);
            Assert.Empty(prueba.Pruebas);
        }

        [Fact]
        public void PA12_VPP_24_PublicarUnaVersionDeTarjetaConElMapeoTc_Permite()
        {
            var lecturas = new LecturasDeVersionContadoras { Archivo = new byte[] { 1 }, Filas = MapeoTc() };

            var r = PublicacionDeVersion.Publicar(new PedidoDePublicacion(Guid.NewGuid(), 48, Actor, Ahora, lecturas, new PruebaDeGeneracionContadora(), ProductoCrediticio.Tarjeta));

            Assert.True(r.Permitida);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Sanic.Carp.Plugins.Dominio;
using Sanic.Carp.Plugins.Dominio.Errores;
using Sanic.Carp.Plugins.Dominio.Tarjeta;
using Sanic.Carp.Plugins.Tests.Aceptacion.DominioConversacion;
using Xunit;

namespace Sanic.Carp.Plugins.Tests.Aceptacion.Tarjeta
{
    internal sealed class LecturasDeTarjetaFalsas : ILecturasDeTarjeta
    {
        public ArregloDeLaTarjeta ElArreglo { get; set; }
        public List<TarjetaExistente> Existentes { get; set; } = new List<TarjetaExistente>();
        public HashSet<string> NumerosDePrestamo { get; set; } = new HashSet<string>(StringComparer.Ordinal);
        public int LecturasDelArreglo { get; private set; }

        public ArregloDeLaTarjeta Arreglo(Guid arregloId) { LecturasDelArreglo++; return ElArreglo; }
        public IReadOnlyList<TarjetaExistente> Tarjetas(Guid arregloId) { return Existentes; }
        public bool NumeroEsDePrestamo(string numero) { return NumerosDePrestamo.Contains(numero); }
    }

    /// <summary>Las tarjetas del arreglo, antes de guardarse (diseno/09 5.2; step pre de <c>sanic_carp_tbl_tarjetaarreglo</c>). IDs: <c>PA12_TAR_*</c>.</summary>
    public class ReglasDeTarjetaAceptacion
    {
        private static readonly Guid Actor = Guid.NewGuid();
        private static readonly Guid IdDelArreglo = Guid.NewGuid();
        private static readonly Guid IdDeLaTarjeta = Guid.NewGuid();
        private static readonly ReferenciaDeEntidad RefArreglo = new ReferenciaDeEntidad("sanic_carp_tbl_arreglo", IdDelArreglo);

        private static Dictionary<string, object> D(params object[] p)
        {
            var d = new Dictionary<string, object>(StringComparer.Ordinal);
            for (int i = 0; i < p.Length; i += 2) d[(string)p[i]] = p[i + 1];
            return d;
        }

        private static ArregloDeLaTarjeta UnTc(bool editable = true, bool esTarjeta = true)
        {
            return new ArregloDeLaTarjeta(IdDelArreglo, "ARR-000200", esTarjeta, editable, 36.6243m);
        }

        private static LecturasDeTarjetaFalsas Lecturas(ArregloDeLaTarjeta arreglo = null, int existentes = 0)
        {
            var l = new LecturasDeTarjetaFalsas { ElArreglo = arreglo ?? UnTc() };
            for (int i = 1; i <= existentes; i++) l.Existentes.Add(new TarjetaExistente(Guid.NewGuid(), i, "HUMO" + i));
            return l;
        }

        private static ResultadoDeEvaluacion Crear(Dictionary<string, object> target, LecturasDeTarjetaFalsas lecturas = null, bool sistema = false)
        {
            return ReglasDeTarjeta.Evaluar(new PedidoDeTarjeta("Create", IdDeLaTarjeta, target, new Dictionary<string, object>(), new IdentidadContadora(Actor, sistema: sistema), lecturas ?? Lecturas()));
        }

        private static Dictionary<string, object> Previa()
        {
            return D("sanic_arregloid", RefArreglo, "sanic_nombre", "ARR-000200-T01", "sanic_orden", 1, "sanic_numerotarjeta", "HUMO1",
                "sanic_saldocordobas", 1000m, "sanic_saldodolares", 100.5m, "sanic_saldodolarizado", 127.80m);
        }

        private static ResultadoDeEvaluacion Cambiar(Dictionary<string, object> target, LecturasDeTarjetaFalsas lecturas = null)
        {
            return ReglasDeTarjeta.Evaluar(new PedidoDeTarjeta("Update", IdDeLaTarjeta, target, Previa(), new IdentidadContadora(Actor), lecturas ?? ConLaPropia()));
        }

        private static LecturasDeTarjetaFalsas ConLaPropia()
        {
            var l = Lecturas();
            l.Existentes.Add(new TarjetaExistente(IdDeLaTarjeta, 1, "HUMO1"));
            return l;
        }

        private static ResultadoDeEvaluacion Borrar(LecturasDeTarjetaFalsas lecturas = null)
        {
            return ReglasDeTarjeta.Evaluar(new PedidoDeTarjeta("Delete", IdDeLaTarjeta, new Dictionary<string, object>(), Previa(), new IdentidadContadora(Actor), lecturas ?? Lecturas(existentes: 1)));
        }

        private static Dictionary<string, object> Nueva(params object[] mas)
        {
            var d = D("sanic_arregloid", RefArreglo, "sanic_numerotarjeta", " 4111 1111 ", "sanic_saldocordobas", 1000m, "sanic_saldodolares", 100.5m);
            for (int i = 0; i < mas.Length; i += 2) d[(string)mas[i]] = mas[i + 1];
            return d;
        }

        private static void AssertRechazo(ResultadoDeEvaluacion r, DefinicionDeError esperado, params object[] marcadores)
        {
            Assert.False(r.Permitida);
            Assert.Equal(esperado.Crear(marcadores).ToString(), r.Error.ToString());
        }

        private static Dictionary<string, object> Escrito(ResultadoDeEvaluacion r)
        {
            Assert.True(r.Permitida, r.Error == null ? "" : r.Error.ToString());
            return r.Escribir.ToDictionary(p => p.Key, p => p.Value);
        }

        // ---- Create

        [Fact]
        public void PA12_TAR_01_UnaTarjetaNueva_TomaElPrimerOrdenLibre_ConCodigoNumeroNormalizadoYDolarizado()
        {
            var lecturas = Lecturas(existentes: 0);
            lecturas.Existentes.Add(new TarjetaExistente(Guid.NewGuid(), 1, "A"));
            lecturas.Existentes.Add(new TarjetaExistente(Guid.NewGuid(), 3, "B"));

            var e = Escrito(Crear(Nueva(), lecturas));

            Assert.Equal(2, e["sanic_orden"]);
            Assert.Equal("ARR-000200-T02", e["sanic_nombre"]);
            Assert.Equal("41111111", e["sanic_numerotarjeta"]);
            Assert.Equal(127.80m, e["sanic_saldodolarizado"]);
        }

        [Fact]
        public void PA12_TAR_02_ElSistema_Pasa_SinLeerNada()
        {
            var lecturas = Lecturas();

            Assert.True(Crear(D("sanic_orden", 7), lecturas, sistema: true).Permitida);
            Assert.Equal(0, lecturas.LecturasDelArreglo);
        }

        [Fact]
        public void PA12_TAR_03_SinArreglo_CARP_TAR_007()
        {
            var target = Nueva();
            target.Remove("sanic_arregloid");

            AssertRechazo(Crear(target), CodigosDeError.TAR_007, "sanic_arregloid");
        }

        [Fact]
        public void PA12_TAR_04_EnUnArregloDePrestamoOQueNoExiste_CARP_TAR_001()
        {
            AssertRechazo(Crear(Nueva(), Lecturas(UnTc(esTarjeta: false))), CodigosDeError.TAR_001);
            var sinArreglo = new LecturasDeTarjetaFalsas { ElArreglo = null };
            AssertRechazo(Crear(Nueva(), sinArreglo), CodigosDeError.TAR_001);
        }

        [Fact]
        public void PA12_TAR_05_EnUnArregloCongeladoOCerrado_CARP_TAR_002()
        {
            AssertRechazo(Crear(Nueva(), Lecturas(UnTc(editable: false))), CodigosDeError.TAR_002);
        }

        [Theory]
        [InlineData("sanic_orden", 1)]
        [InlineData("sanic_saldodolarizado", 5.0)]
        [InlineData("sanic_nombre", "X")]
        public void PA12_TAR_06_ConUnaColumnaDelSistema_CARP_TAR_006(string columna, object valor)
        {
            if (valor is double) valor = Convert.ToDecimal(valor);
            AssertRechazo(Crear(Nueva(columna, valor)), CodigosDeError.TAR_006, columna);
        }

        [Fact]
        public void PA12_TAR_07_SinNumeroNiSaldos_CARP_TAR_007_EnOrden()
        {
            AssertRechazo(Crear(D("sanic_arregloid", RefArreglo, "sanic_numerotarjeta", "   ")), CodigosDeError.TAR_007, "sanic_numerotarjeta, sanic_saldocordobas, sanic_saldodolares");
        }

        [Fact]
        public void PA12_TAR_08_ConLosDosSaldosEnCero_CARP_TAR_005()
        {
            AssertRechazo(Crear(Nueva("sanic_saldocordobas", 0m, "sanic_saldodolares", 0m)), CodigosDeError.TAR_005);
        }

        [Fact]
        public void PA12_TAR_09_LaUndecimaTarjeta_CARP_TAR_003()
        {
            AssertRechazo(Crear(Nueva(), Lecturas(existentes: 10)), CodigosDeError.TAR_003);
        }

        [Fact]
        public void PA12_TAR_10_UnNumeroRepetidoEnElArreglo_CARP_TAR_004()
        {
            var lecturas = Lecturas();
            lecturas.Existentes.Add(new TarjetaExistente(Guid.NewGuid(), 1, "41111111"));

            AssertRechazo(Crear(Nueva(), lecturas), CodigosDeError.TAR_004, "41111111");
        }

        [Fact]
        public void PA12_TAR_11_UnNumeroQueEsDeUnPrestamo_CARP_ARR_032()
        {
            var lecturas = Lecturas();
            lecturas.NumerosDePrestamo.Add("41111111");

            AssertRechazo(Crear(Nueva(), lecturas), CodigosDeError.ARR_032, "41111111", "préstamo");
        }

        // ---- Update

        [Fact]
        public void PA12_TAR_20_CambiarElSaldo_RecalculaElDolarizado()
        {
            var e = Escrito(Cambiar(D("sanic_saldodolares", 0.5m)));

            Assert.Equal(27.80m, e["sanic_saldodolarizado"]);   // 1000 / 36.6243 + 0.5
        }

        [Theory]
        [InlineData("sanic_orden", 2)]
        [InlineData("sanic_nombre", "X")]
        public void PA12_TAR_21_CambiarUnaColumnaDelSistema_CARP_TAR_006(string columna, object valor)
        {
            AssertRechazo(Cambiar(D(columna, valor)), CodigosDeError.TAR_006, columna);
        }

        [Fact]
        public void PA12_TAR_22_MoverLaTarjetaAOtroArreglo_CARP_TAR_006()
        {
            AssertRechazo(Cambiar(D("sanic_arregloid", new ReferenciaDeEntidad("sanic_carp_tbl_arreglo", Guid.NewGuid()))), CodigosDeError.TAR_006, "sanic_arregloid");
        }

        [Fact]
        public void PA12_TAR_23_CambiarElNumeroAUnoQueYaEstaEnElArreglo_CARP_TAR_004_SinContarseASiMisma()
        {
            var lecturas = Lecturas();
            lecturas.Existentes.Add(new TarjetaExistente(IdDeLaTarjeta, 1, "HUMO1"));
            lecturas.Existentes.Add(new TarjetaExistente(Guid.NewGuid(), 2, "HUMO2"));

            Assert.True(Cambiar(D("sanic_numerotarjeta", "humo1"), lecturas).Permitida);
            AssertRechazo(Cambiar(D("sanic_numerotarjeta", "humo2"), lecturas), CodigosDeError.TAR_004, "HUMO2");
        }

        [Fact]
        public void PA12_TAR_24_VaciarUnSaldo_CARP_TAR_007()
        {
            AssertRechazo(Cambiar(D("sanic_saldocordobas", null)), CodigosDeError.TAR_007, "sanic_saldocordobas");
        }

        [Fact]
        public void PA12_TAR_25_EnUnArregloCongelado_CARP_TAR_002()
        {
            AssertRechazo(Cambiar(D("sanic_saldodolares", 1m), Lecturas(UnTc(editable: false))), CodigosDeError.TAR_002);
        }

        [Fact]
        public void PA12_TAR_26_SinCambios_PasaSinLeerElArreglo()
        {
            var lecturas = Lecturas();

            Assert.True(Cambiar(D("sanic_saldodolares", 100.5m), lecturas).Permitida);
            Assert.Equal(0, lecturas.LecturasDelArreglo);
        }

        // ---- Delete

        [Fact]
        public void PA12_TAR_30_BorrarEnUnBorradorTc_Pasa()
        {
            Assert.True(Borrar().Permitida);
        }

        [Fact]
        public void PA12_TAR_31_BorrarEnUnArregloCongelado_CARP_TAR_002()
        {
            AssertRechazo(Borrar(Lecturas(UnTc(editable: false))), CodigosDeError.TAR_002);
        }
    }
}

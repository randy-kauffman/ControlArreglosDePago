using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Sanic.Carp.Plugins.Formato;
using Xunit;

namespace Sanic.Carp.Plugins.Tests.Aceptacion.Formato
{
    /// <summary>
    /// Bloque de tarjetas del formato TC (diseno/09-arreglo-tarjetas.md 4.4 y 6): hasta 10 tarjetas en A15:E24, totales C25:E25 y el
    /// calendario desde la fila 62. La plantilla es la v01 TC del repo (<c>spikes/plantilla/ARP-TC_v01_borrador.xlsx</c>).
    /// </summary>
    public class BloqueTarjetasAceptacion
    {
        private const string T = Plantillas.HojaTc;

        private static Paquete Generar(IReadOnlyList<MapeoCelda> mapa, DatosArreglo datos)
        {
            var plantilla = Plantillas.TcV01;
            return Paquete.Abrir(GeneradorFormato.Generar(plantilla, GeneradorFormato.CalcularHuella(plantilla), mapa, datos));
        }

        private static readonly string[] Columnas = { "A", "B", "C", "D", "E" };

        // ---- Escritura ----

        [Fact]
        public void Generar_TresTarjetas_LlenaLasFilas15a17ConOrdenNumeroYSaldos()
        {
            var salida = Generar(Plantillas.MapaTcV01(), Plantillas.DatosTc(12, 3));

            for (int i = 1; i <= 3; i++)
            {
                int fila = 14 + i;
                Assert.Equal(i.ToString(CultureInfo.InvariantCulture), salida.Valor(T, "A" + fila));
                Assert.Equal("HUMO-TC-000" + i, salida.Valor(T, "B" + fila));
                Assert.Equal("s", salida.Celda(T, "B" + fila).T);                 // el número de tarjeta es texto, no número
                Assert.Equal(1000m * i, decimal.Parse(salida.Valor(T, "C" + fila), CultureInfo.InvariantCulture));
                Assert.Equal(100.5m * i, decimal.Parse(salida.Valor(T, "D" + fila), CultureInfo.InvariantCulture));
                Assert.Null(salida.Celda(T, "E" + fila).F);                       // la fórmula de la plantilla pasa a valor
            }
            Assert.Equal("127.8", salida.Valor(T, "E15"));                      // round(1000 / 36.6243 + 100.5, 2) = 127.80
        }

        [Fact]
        public void Generar_TresTarjetas_LimpiaLasFilasSobrantesYSuFormulaConservandoElEstilo()
        {
            var plantilla = Paquete.Abrir(Plantillas.TcV01);

            var salida = Generar(Plantillas.MapaTcV01(), Plantillas.DatosTc(12, 3));

            for (int fila = 18; fila <= 24; fila++)
            {
                foreach (var col in Columnas)
                {
                    var celda = salida.Celda(T, col + fila);
                    Assert.False(celda != null && celda.TieneContenido, "la celda " + col + fila + " debía quedar vacía");
                    var original = plantilla.Celda(T, col + fila);
                    if (original != null) Assert.Equal(original.S, celda.S);
                }
            }
        }

        [Fact]
        public void Generar_DiezTarjetas_LlenaTodoElBloque()
        {
            var salida = Generar(Plantillas.MapaTcV01(), Plantillas.DatosTc(12, 10));

            Assert.Equal("10", salida.Valor(T, "A24"));
            Assert.Equal("HUMO-TC-00010", salida.Valor(T, "B24"));
        }

        [Fact]
        public void Generar_TotalesDeTarjetas_SonLaSumaExactaEscritaComoValor()
        {
            var salida = Generar(Plantillas.MapaTcV01(), Plantillas.DatosTc(12, 3));

            foreach (var col in new[] { "C", "D", "E" }) Assert.Null(salida.Celda(T, col + "25").F);
            Assert.Equal("6000", salida.Valor(T, "C25"));                        // 1000 + 2000 + 3000
            Assert.Equal("603", salida.Valor(T, "D25"));                         // 100.5 + 201 + 301.5
            Assert.Equal("766.8", salida.Valor(T, "E25"));                       // 127.80 + 255.60 + 383.40
        }

        [Fact]
        public void Generar_TotalDolarizado_SumaLosSaldosDolarizadosYaRedondeados()
        {
            // D-56: cada tarjeta se redondea a 2 decimales y el total suma lo redondeado (lo mismo que sanic_saldoinicial).
            var tarjetas = new List<TarjetaDato>
            {
                new TarjetaDato(1, "HUMO-TC-1", 1m, 0m, 0.03m),
                new TarjetaDato(2, "HUMO-TC-2", 1m, 0m, 0.03m),
            };

            var salida = Generar(Plantillas.MapaTcV01(), Plantillas.DatosTc(12, tarjetas));

            Assert.Equal("0.06", salida.Valor(T, "E25"));
        }

        [Fact]
        public void Generar_ValoresSimplesDeTc_EscribeTipoDeCambioCongelamientoYDiaDePago()
        {
            var salida = Generar(Plantillas.MapaTcV01(), Plantillas.DatosTc(12, 3));

            Assert.Equal("36.6243", salida.Valor(T, "E12"));
            Assert.Equal("SI", salida.Valor(T, "E8"));
            Assert.Equal("5", salida.Valor(T, "C10"));
            Assert.Null(salida.Celda(T, "E10").F);                                // el plazo sale del sistema, no de ROUNDUP
            Assert.Equal("12", salida.Valor(T, "E10"));
        }

        [Fact]
        public void Generar_CalendarioDeTc_LlenaDesdeLaFila62YTotalizaEnLa110()
        {
            var salida = Generar(Plantillas.MapaTcV01(), Plantillas.DatosTc(12, 3));

            Assert.Equal("1", salida.Valor(T, "A62"));
            Assert.Equal("12", salida.Valor(T, "A73"));
            Assert.False(salida.Celda(T, "A74").TieneContenido);
            Assert.Equal("768.36", salida.Valor(T, "C110"));                     // 12 × 64.03
            Assert.Null(salida.Celda(T, "C110").F);
        }

        [Fact]
        public void Generar_DetalleOcultoNoMapeado_ConservaSusFormulas()
        {
            // D-48: el detalle de pagos (filas 30 a 40, ocultas) no se mapea y se recalcula al abrir.
            var salida = Generar(Plantillas.MapaTcV01(), Plantillas.DatosTc(12, 3));

            Assert.Equal("C15/$E$10", salida.Celda(T, "C30").F);
            Assert.Equal("SUM(E30:E39)", salida.Celda(T, "E40").F);
        }

        // ---- Datos inválidos ----

        [Fact]
        public void Generar_OnceTarjetas_LanzaDatosInvalidos()
        {
            var ex = Assert.Throws<DatosInvalidosException>(() => Generar(Plantillas.MapaTcV01(), Plantillas.DatosTc(12, 11)));

            Assert.Contains("11 tarjetas", ex.Message);
        }

        [Fact]
        public void Generar_MasTarjetasQueLasFilasDelBloque_LanzaDatosInvalidos()
        {
            var mapa = Plantillas.MapaTcV01(filasTarjetas: 5);

            var ex = Assert.Throws<DatosInvalidosException>(() => Generar(mapa, Plantillas.DatosTc(12, 6)));

            Assert.Contains("6 tarjetas", ex.Message);
            Assert.Contains("5 filas", ex.Message);
        }

        [Fact]
        public void Generar_ConUnaTarjetaNula_LanzaDatosInvalidos()
        {
            var tarjetas = new List<TarjetaDato> { new TarjetaDato(1, "HUMO-TC-1", 1m, 1m, 1.03m), null };

            Assert.Throws<DatosInvalidosException>(() => Generar(Plantillas.MapaTcV01(), Plantillas.DatosTc(12, tarjetas)));
        }

        [Fact]
        public void Generar_ConLaListaDeTarjetasNula_LanzaDatosInvalidos()
        {
            var datos = Plantillas.DatosTc(12, 0);
            var sinLista = new DatosArreglo(datos.Valores, datos.Plazo, datos.Cuotas, null);

            Assert.Throws<DatosInvalidosException>(() => Generar(Plantillas.MapaTcV01(), sinLista));
        }

        [Fact]
        public void Generar_NumeroDeTarjetaConCaracterInvalido_LanzaDatosInvalidosSinMostrarElNumero()
        {
            var tarjetas = new List<TarjetaDato> { new TarjetaDato(1, "HUMO\u0001TC", 1m, 1m, 1.03m) };

            var ex = Assert.Throws<DatosInvalidosException>(() => Generar(Plantillas.MapaTcV01(), Plantillas.DatosTc(12, tarjetas)));

            Assert.Contains("U+0001", ex.Message);
            Assert.DoesNotContain("HUMO", ex.Message);
        }

        // ---- Préstamo: sin cambios ----

        [Fact]
        public void Generar_V07ConTarjetasEnLosDatos_LasIgnoraYLaHojaQuedaIgualQueSinTarjetas()
        {
            var plantilla = Plantillas.V07;
            var huella = GeneradorFormato.CalcularHuella(plantilla);
            var sin = Plantillas.Datos(60);
            var con = new DatosArreglo(sin.Valores, sin.Plazo, sin.Cuotas, Plantillas.TarjetasHumo(3));

            var a = Paquete.Abrir(GeneradorFormato.Generar(plantilla, huella, Plantillas.MapaV07(), sin));
            var b = Paquete.Abrir(GeneradorFormato.Generar(plantilla, huella, Plantillas.MapaV07(), con));

            foreach (var nombre in a.Nombres) Assert.Equal(a.Bytes(nombre), b.Bytes(nombre));
        }

        [Fact]
        public void DatosArreglo_ConElConstructorDeTresArgumentos_NoTraeTarjetas()
        {
            var datos = Plantillas.Datos(1);

            Assert.NotNull(datos.Tarjetas);
            Assert.Empty(datos.Tarjetas);
        }

        // ---- Validación del mapeo ----

        [Fact]
        public void ValidarMapeo_ElMapeoTcV01_EsValido()
        {
            GeneradorFormato.ValidarMapeo(Plantillas.MapaTcV01());
        }

        [Fact]
        public void ValidarMapeo_SinBloqueDeTarjetas_EsValido()
        {
            var mapa = Plantillas.MapaTcV01().Where(m => m.Tipo != TipoMapeo.BloqueTarjetas).ToList();

            GeneradorFormato.ValidarMapeo(mapa);
        }

        [Fact]
        public void ValidarMapeo_SoloBloqueDeTarjetasSinCuotas_LanzaMapeoInvalido()
        {
            var mapa = Plantillas.MapaTcV01().Where(m => m.Tipo != TipoMapeo.Bloque).ToList();

            var ex = Assert.Throws<MapeoInvalidoException>(() => GeneradorFormato.ValidarMapeo(mapa));

            Assert.Contains(ex.Errores, e => e.Contains("Bloque de cuotas incompleto"));
        }

        private sealed class CasoInvalido
        {
            public string Nombre;
            public Func<List<MapeoCelda>> Mapa;
            public string Esperado;
        }

        private static CasoInvalido Caso(string nombre, Func<List<MapeoCelda>> mapa, string esperado)
        {
            return new CasoInvalido { Nombre = nombre, Mapa = mapa, Esperado = esperado };
        }

        private static readonly List<CasoInvalido> MapeosDeTarjetasInvalidos = new List<CasoInvalido>
        {
            Caso("falta tarjeta.saldoDolarizado", () => Sin(Plantillas.MapaTcV01(), Campos.TarjetaSaldoDolarizado), "Bloque de tarjetas incompleto"),
            Caso("tarjeta.numero dos veces", () => Mas(Plantillas.MapaTcV01(), Tj("G15", Campos.TarjetaNumero, 10)), "'tarjeta.numero' está mapeada más de una vez"),
            Caso("tarjeta.numero en otra fila", () => Cambiar(Plantillas.MapaTcV01(), Campos.TarjetaNumero, Tj("B16", Campos.TarjetaNumero, 10)), "bloque de tarjetas deben tener la misma fila inicial"),
            Caso("filas máximas distintas", () => Cambiar(Plantillas.MapaTcV01(), Campos.TarjetaNumero, Tj("B15", Campos.TarjetaNumero, 9)), "bloque de tarjetas deben tener las mismas filas máximas"),
            Caso("filas máximas 0", () => Plantillas.MapaTcV01(filasTarjetas: 0), "entre 1 y 10"),
            Caso("filas máximas 11", () => Plantillas.MapaTcV01(filasTarjetas: 11), "entre 1 y 10"),
            Caso("en otra hoja", () => Cambiar(Plantillas.MapaTcV01(), Campos.TarjetaNumero,
                new MapeoCelda("OTRA", "B15", TipoMapeo.BloqueTarjetas, Campos.TarjetaNumero, 10)), "El bloque de tarjetas debe estar en una sola hoja"),
            Caso("un valor simple dentro del rango", () => Mas(Plantillas.MapaTcV01(), Plantillas.S(T, "B20", "comentarios")), "se pisa con el bloque de tarjetas"),
            Caso("un total dentro del rango", () => Mas(Plantillas.MapaTcV01(), new MapeoCelda(T, "C24", TipoMapeo.Total, Campos.TotalMontoPagado)), "se pisa con el bloque de tarjetas"),
            Caso("el bloque de cuotas pisa el de tarjetas", () => Plantillas.MapaTcV01(filaCuotas: 20), "se pisa con el bloque de tarjetas"),
            Caso("el bloque de tarjetas pisa el de cuotas", () => Plantillas.MapaTcV01(filaCuotas: 10, filasCuotas: 6), "se pisa con el bloque de cuotas"),
            Caso("clave de tarjeta como valor simple", () => Mas(Plantillas.MapaTcV01(), Plantillas.S(T, "G1", Campos.TarjetaNumero)), "no corresponde al tipo valor simple"),
            Caso("clave de cuota en el bloque de tarjetas", () => Mas(Plantillas.MapaTcV01(), Tj("G15", Campos.CuotaMonto, 10)), "no es una columna válida del bloque de tarjetas"),
            Caso("clave de tarjeta en el bloque de cuotas", () => Mas(Plantillas.MapaTcV01(), Plantillas.B(T, "G62", Campos.TarjetaNumero, 48)), "no es una columna válida del bloque de cuotas")
        };

        public static TheoryData<string> NombresDeMapeosInvalidos()
        {
            var d = new TheoryData<string>();
            foreach (var c in MapeosDeTarjetasInvalidos) d.Add(c.Nombre);
            return d;
        }

        [Theory]
        [MemberData(nameof(NombresDeMapeosInvalidos))]
        public void ValidarMapeo_BloqueDeTarjetasInvalido_LanzaMapeoInvalido(string nombre)
        {
            var caso = MapeosDeTarjetasInvalidos.First(c => c.Nombre == nombre);

            var ex = Assert.Throws<MapeoInvalidoException>(() => GeneradorFormato.ValidarMapeo(caso.Mapa()));

            Assert.True(ex.Errores.Any(e => e.Contains(caso.Esperado)), nombre + ": se esperaba '" + caso.Esperado + "' y fue: " + string.Join(" | ", ex.Errores));
        }

        [Theory]
        [InlineData("total.saldoCordobas")]
        [InlineData("total.saldoDolares")]
        [InlineData("total.saldoDolarizado")]
        public void ValidarMapeo_TotalesDeTarjetas_SonTotalesConocidos(string campo)
        {
            Assert.Contains(campo, Campos.Totales);
        }

        private static MapeoCelda Tj(string celda, string campo, int filas)
        {
            return new MapeoCelda(T, celda, TipoMapeo.BloqueTarjetas, campo, filas);
        }

        private static List<MapeoCelda> Sin(List<MapeoCelda> mapa, string campo)
        {
            return mapa.Where(m => m.Campo != campo).ToList();
        }

        private static List<MapeoCelda> Mas(List<MapeoCelda> mapa, params MapeoCelda[] extra)
        {
            return mapa.Concat(extra).ToList();
        }

        private static List<MapeoCelda> Cambiar(List<MapeoCelda> mapa, string campo, MapeoCelda nueva)
        {
            return mapa.Select(m => m.Campo == campo && m.Tipo == nueva.Tipo ? nueva : m).ToList();
        }
    }
}

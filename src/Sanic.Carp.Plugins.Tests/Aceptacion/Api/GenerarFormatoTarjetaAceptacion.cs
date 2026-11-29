using System;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Sanic.Carp.Plugins.Dominio;
using Sanic.Carp.Plugins.Dominio.Errores;
using Sanic.Carp.Plugins.Tests.Apoyo;
using Xunit;

namespace Sanic.Carp.Plugins.Tests.Aceptacion.DominioApi
{
    /// <summary>
    /// Generar el formato de un arreglo de tarjeta (diseno/09 5.3 y 6; D-54, D-55): las tarjetas y las claves de TC viajan al generador, sin número de arreglo ni provisional, y el archivo se nombra
    /// con el prefijo de la versión. IDs: <c>PA12_GEN_*</c>.
    /// </summary>
    public class GenerarFormatoTarjetaAceptacion
    {
        private const string Tj = "sanic_carp_tbl_tarjetaarreglo";

        private static EscenarioDeGenerarFormato Tc(bool conTarjetas = true, string prefijo = null)
        {
            var s = EscenarioDeGenerarFormato.Armar(plazo: 2, ajustarVersion: v => { if (prefijo == null) v.Sin("sanic_prefijoarchivo"); else v.Con("sanic_prefijoarchivo", prefijo); },
                ajustarArreglo: a => a
                .Con("sanic_producto", new OptionSetValue((int)ProductoCrediticio.Tarjeta))
                .Con("sanic_tipocambio", 36.6243m)
                .Con("sanic_congelacargos", true)
                .Con("sanic_diapago", 5));
            if (conTarjetas)
            {
                foreach (var i in new[] { 2, 1 })
                {
                    s.E.Sembrar(new ConstructorDeFila(Tj)
                        .Con("sanic_arregloid", new EntityReference(EscenarioDeGenerarFormato.TablaArreglo, s.ArregloId))
                        .Con("sanic_nombre", s.NombreDelArreglo + "-T0" + i).Con("sanic_orden", i).Con("sanic_numerotarjeta", "HUMO" + i)
                        .Con("sanic_saldocordobas", 1000m * i).Con("sanic_saldodolares", 0m).Con("sanic_saldodolarizado", 27.30m * i)
                        .Con("ownerid", new EntityReference("team", s.E.TeamDelArea)));
                }
            }
            s.E.Almacen.LimpiarRegistros();
            return s;
        }

        [Fact]
        public void PA12_GEN_01_LasTarjetasViajanEnOrden_ConLasClavesDeTc()
        {
            var s = Tc();

            s.Generar();

            var datos = s.Generador.UltimosDatos;
            Assert.Equal(new[] { 1, 2 }, datos.Tarjetas.Select(t => t.Orden).ToArray());
            Assert.Equal("HUMO1", datos.Tarjetas[0].Numero);
            Assert.Equal(54.60m, datos.Tarjetas[1].SaldoDolarizado);
            Assert.Equal(36.6243m, datos.Valores["tipoCambio"]);
            Assert.Equal("SI", datos.Valores["congelaCargos"]);
            Assert.Equal(5, datos.Valores["diaPago"]);
            Assert.Null(datos.Valores["numeroArreglo"]);
        }

        [Fact]
        public void PA12_GEN_02_UnTcBorrador_SeCongelaSinProvisional()
        {
            var s = Tc();

            var r = s.Generar();

            Assert.True(r.Congelado);
            Assert.Equal(0, r.NumeroProvisional);
            var fila = s.E.Fila(EscenarioDeGenerarFormato.TablaArreglo, s.ArregloId);
            Assert.True(fila.Contains("sanic_fechacongelamiento"));
            Assert.False(fila.Contains("sanic_numeroprovisional"));
        }

        [Fact]
        public void PA12_GEN_03_UnTcSinTarjetas_CARP_GEN_013()
        {
            var s = Tc(conTarjetas: false);

            EscenarioDeGenerarFormato.Rechaza(() => s.Generar(), CodigosDeError.GEN_013);
            Assert.Equal(0, s.Generador.LlamadasAGenerar);
        }

        [Fact]
        public void PA12_GEN_04_SinPrefijo_ElArchivoSeLlamaComoElArreglo()
        {
            var s = Tc(prefijo: null);

            Assert.Equal(s.NombreDelArreglo + ".xlsx", s.Generar().NombreDelArchivo);
        }

        [Fact]
        public void PA12_GEN_05_ConPrefijo_ElArchivoLoLleva()
        {
            var s = Tc(prefijo: "ARP-TC");

            Assert.Equal("ARP-TC-" + s.NombreDelArreglo + ".xlsx", s.Generar().NombreDelArchivo);
        }

        [Fact]
        public void PA12_GEN_06_UnPrestamo_NoLeeTarjetas_YSuArchivoSigueConElPrefijoDeLaV07()
        {
            var s = EscenarioDeGenerarFormato.Armar();

            var r = s.Generar();

            Assert.Equal("F-NIC-0000052-" + s.NombreDelArreglo + ".xlsx", r.NombreDelArchivo);
            Assert.Empty(s.Generador.UltimosDatos.Tarjetas);
            Assert.DoesNotContain(s.Consultas, c => c.Tabla == Tj);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Sanic.Carp.Plugins.Datos;
using Sanic.Carp.Plugins.Dominio;
using Sanic.Carp.Plugins.Dominio.Tarjeta;
using Sanic.Carp.Plugins.Infraestructura;

namespace Sanic.Carp.Plugins.Steps
{
    /// <summary>
    /// S-42 a S-45 (diseno/09-arreglo-tarjetas.md 5.1 punto 4 y 5.2 puntos 4 y 5; diseno/03 2.12): PostOperation · síncrono. Sobre <c>sanic_carp_tbl_tarjetaarreglo</c>: Create (orden 10), Update con filtro
    /// <c>sanic_saldocordobas,sanic_saldodolares</c> (orden 10) y Delete con pre-imagen <c>PreImagen</c> (<c>sanic_arregloid</c>, orden 10); sobre <c>sanic_carp_tbl_arreglo</c>: Update con filtro
    /// <c>sanic_tipocambio,sanic_cuotamensual</c> (orden 5, ANTES del calendario S-22). Todo con SYSTEM: lee el arreglo, su capacidad y sus tarjetas, aplica <see cref="RecalculoDeTarjetas.Calcular"/> y escribe solo lo
    /// que cambió (las tarjetas renumeradas o con otro dolarizado, y el arreglo). La escritura del arreglo dispara el calendario (S-22). Un rechazo revierte todo: un arreglo sin calendario no existe.
    /// Un arreglo que no es de Tarjeta, o que ya no existe (borrado en cascada), no se toca.
    /// </summary>
    public sealed class TarjetaRecalculoStep : BaseDeStep
    {
        private static readonly IReadOnlyList<RegistroEsperado> Registros = new ReadOnlyCollection<RegistroEsperado>(new[]
        {
            new RegistroEsperado("Create", EtapaDelPipeline.PostOperation, false, 10, new[] { TablasDelArea.TarjetaDelArreglo }, null, null),
            new RegistroEsperado("Update", EtapaDelPipeline.PostOperation, false, 10, new[] { TablasDelArea.TarjetaDelArreglo }, new[] { "sanic_saldocordobas", "sanic_saldodolares" }, null),
            new RegistroEsperado("Delete", EtapaDelPipeline.PostOperation, false, 10, new[] { TablasDelArea.TarjetaDelArreglo }, null, new[] { "sanic_arregloid" }),
            new RegistroEsperado("Update", EtapaDelPipeline.PostOperation, false, 5, new[] { TablasDelArea.Arreglo }, new[] { "sanic_tipocambio", "sanic_cuotamensual" }, null)
        });

        private static readonly IReadOnlyList<string> ColumnasDelArreglo = new ReadOnlyCollection<string>(new[]
        {
            "sanic_nombre", "sanic_producto", "sanic_tipocambio", "sanic_cuotamensual", "sanic_fechainicio", "sanic_diapago", "sanic_versionplantillaid",
            "sanic_totalcordobas", "sanic_totaldolares", "sanic_saldoinicial", "sanic_montoabonado", "sanic_plazo", "sanic_saldoremanente", "sanic_totalpagar", "sanic_fechafin"
        });

        private static readonly IReadOnlyList<string> ColumnasDeLaTarjeta = new ReadOnlyCollection<string>(new[] { "sanic_orden", "sanic_saldocordobas", "sanic_saldodolares", "sanic_saldodolarizado", "sanic_nombre" });

        internal override string Area { get { return "TAR"; } }

        internal override IReadOnlyList<RegistroEsperado> RegistrosEsperados { get { return Registros; } }

        internal override void Ejecutar(ContextoDeStep contexto)
        {
            var sistema = contexto.ServicioComoSistema;
            var arregloId = ArregloDelContexto(contexto, sistema);
            if (!arregloId.HasValue) return;

            var arreglos = new ArreglosDataverse(sistema);
            var fila = arreglos.Leer(arregloId.Value, ColumnasDelArreglo);
            if (fila == null) return;
            var v = fila.Valores;
            if (!Dominio.Arreglo.ReglasDeArreglo.EsTarjeta(Valor(v, "sanic_producto"))) return;

            int? capacidad = null;
            var version = Valor(v, "sanic_versionplantillaid") as ReferenciaDeEntidad;
            if (version != null)
            {
                var filaVersion = new VersionesDataverse(sistema).Leer(version.Id, new[] { "sanic_capacidad" });
                if (filaVersion != null) capacidad = Valor(filaVersion.Valores, "sanic_capacidad") as int?;
            }

            var actuales = new Dictionary<string, object>(StringComparer.Ordinal);
            foreach (var c in new[] { "sanic_totalcordobas", "sanic_totaldolares", "sanic_saldoinicial", "sanic_montoabonado", "sanic_plazo", "sanic_saldoremanente", "sanic_totalpagar", "sanic_fechafin" })
                actuales[c] = Valor(v, c);
            var datos = new DatosDelArregloTc(Valor(v, "sanic_nombre") as string, Monto(Valor(v, "sanic_tipocambio")), Monto(Valor(v, "sanic_cuotamensual")),
                Valor(v, "sanic_fechainicio") as DateTime?, Valor(v, "sanic_diapago") as int?, capacidad, actuales);

            var tarjetasDv = new TarjetasDataverse(sistema);
            var tarjetas = tarjetasDv.Listar(arregloId.Value, ColumnasDeLaTarjeta)
                .Select(t => new TarjetaParaRecalcular(t.Id, Valor(t.Valores, "sanic_orden") as int?, Monto(Valor(t.Valores, "sanic_saldocordobas")) ?? 0m,
                    Monto(Valor(t.Valores, "sanic_saldodolares")) ?? 0m, Monto(Valor(t.Valores, "sanic_saldodolarizado")), Valor(t.Valores, "sanic_nombre") as string)).ToList();

            var resultado = RecalculoDeTarjetas.Calcular(datos, tarjetas);
            if (!resultado.Ok) throw resultado.Error;
            foreach (var cambio in resultado.CambiosDeTarjetas) tarjetasDv.Actualizar(cambio.Key, cambio.Value);
            if (resultado.CambiosDelArreglo.Count > 0) arreglos.Actualizar(arregloId.Value, resultado.CambiosDelArreglo);
            contexto.Trazar("recalculo: " + resultado.CambiosDeTarjetas.Count + " tarjetas, " + resultado.CambiosDelArreglo.Count + " columnas del arreglo");
        }

        private static Guid? ArregloDelContexto(ContextoDeStep contexto, Microsoft.Xrm.Sdk.IOrganizationService sistema)
        {
            if (string.Equals(contexto.Tabla, TablasDelArea.Arreglo, StringComparison.Ordinal)) return contexto.IdPrimario;
            if (string.Equals(contexto.Mensaje, "Delete", StringComparison.Ordinal))
            {
                var previa = contexto.PreImagenNeutra();
                var referencia = previa == null ? null : Valor(previa, "sanic_arregloid") as ReferenciaDeEntidad;
                return referencia == null ? (Guid?)null : referencia.Id;
            }
            var desdeElTarget = Valor(contexto.TargetNeutro(), "sanic_arregloid") as ReferenciaDeEntidad;
            if (desdeElTarget != null) return desdeElTarget.Id;
            var fila = AyudaDeConsultas.LeerFila(sistema, TablasDelArea.TarjetaDelArreglo, contexto.IdPrimario, new[] { "sanic_arregloid" });
            var leida = fila == null ? null : Valor(fila.Valores, "sanic_arregloid") as ReferenciaDeEntidad;
            return leida == null ? (Guid?)null : leida.Id;
        }

        private static object Valor(IReadOnlyDictionary<string, object> valores, string columna)
        {
            object valor;
            return valores.TryGetValue(columna, out valor) ? valor : null;
        }

        private static decimal? Monto(object valor)
        {
            var dinero = valor as ValorDeDinero;
            if (dinero != null) return dinero.Valor;
            return valor as decimal?;
        }
    }
}

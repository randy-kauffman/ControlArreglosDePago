using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Sanic.Carp.Plugins.Dominio;
using Sanic.Carp.Plugins.Dominio.Puertos;
using Sanic.Carp.Plugins.Dominio.Tarjeta;
using Sanic.Carp.Plugins.Infraestructura;

namespace Sanic.Carp.Plugins.Datos
{
    /// <summary>Acceso a <c>sanic_carp_tbl_tarjetaarreglo</c> (diseno/09 4.1). Las lecturas y escrituras de los steps de tarjeta van con SYSTEM.</summary>
    internal sealed class TarjetasDataverse : ITarjetas
    {
        private const string Tabla = TablasDelArea.TarjetaDelArreglo;
        private readonly IOrganizationService _servicio;

        public TarjetasDataverse(IOrganizationService servicio)
        {
            if (servicio == null) throw new ArgumentNullException(nameof(servicio));
            _servicio = servicio;
        }

        /// <summary>Las tarjetas del arreglo, por orden.</summary>
        public IReadOnlyList<FilaDeDatos> Listar(Guid arregloId, IReadOnlyCollection<string> columnas)
        {
            var consulta = new QueryExpression(Tabla) { ColumnSet = AyudaDeConsultas.Columnas(columnas) };
            consulta.Criteria.AddCondition("sanic_arregloid", ConditionOperator.Equal, arregloId);
            consulta.AddOrder("sanic_orden", OrderType.Ascending);
            return AyudaDeConsultas.AFilas(AyudaDeConsultas.Todas(_servicio, consulta));
        }

        /// <summary>Los arreglos (distintos de <paramref name="excluirArregloId"/>) que tienen una tarjeta con ese número normalizado.</summary>
        public IReadOnlyList<Guid> ArreglosConElNumero(string numero, Guid excluirArregloId)
        {
            var consulta = new QueryExpression(Tabla) { ColumnSet = new ColumnSet("sanic_arregloid") };
            consulta.Criteria.AddCondition("sanic_numerotarjeta", ConditionOperator.Equal, numero);
            consulta.Criteria.AddCondition("sanic_arregloid", ConditionOperator.NotEqual, excluirArregloId);
            return AyudaDeConsultas.Todas(_servicio, consulta)
                .Select(e => e.GetAttributeValue<EntityReference>("sanic_arregloid"))
                .Where(r => r != null).Select(r => r.Id).Distinct().ToList();
        }

        public void Actualizar(Guid id, IReadOnlyDictionary<string, object> cambios)
        {
            AyudaDeEscrituras.Actualizar(_servicio, Tabla, id, cambios);
        }
    }

    /// <summary><see cref="ILecturasDeTarjeta"/> con SYSTEM: la regla decide por el estado del arreglo, no por lo que la persona vea.</summary>
    internal sealed class LecturasDeTarjetaDataverse : ILecturasDeTarjeta
    {
        private static readonly IReadOnlyList<string> ColumnasDelArreglo = new System.Collections.ObjectModel.ReadOnlyCollection<string>(new[] { "sanic_nombre", "sanic_producto", "statecode", "sanic_fechacongelamiento", "sanic_tipocambio", "ownerid" });
        private readonly IOrganizationService _servicio;

        public LecturasDeTarjetaDataverse(IOrganizationService servicio)
        {
            if (servicio == null) throw new ArgumentNullException(nameof(servicio));
            _servicio = servicio;
        }

        public ArregloDeLaTarjeta Arreglo(Guid arregloId)
        {
            var fila = new ArreglosDataverse(_servicio).Leer(arregloId, ColumnasDelArreglo);
            if (fila == null) return null;
            var v = fila.Valores;
            var producto = Valor(v, "sanic_producto") as ValorDeOpcion;
            var estado = Valor(v, "statecode") as ValorDeOpcion;
            var editable = estado != null && estado.Valor == Estados.Activo && Valor(v, "sanic_fechacongelamiento") == null;
            var tipoCambio = Valor(v, "sanic_tipocambio") as decimal?;
            return new ArregloDeLaTarjeta(arregloId, Valor(v, "sanic_nombre") as string, producto != null && producto.Valor == (int)ProductoCrediticio.Tarjeta,
                editable, tipoCambio, Valor(v, "ownerid") as ReferenciaDeEntidad);
        }

        public IReadOnlyList<TarjetaExistente> Tarjetas(Guid arregloId)
        {
            return new TarjetasDataverse(_servicio).Listar(arregloId, new[] { "sanic_orden", "sanic_numerotarjeta" })
                .Select(f => new TarjetaExistente(f.Id, Valor(f.Valores, "sanic_orden") as int?, Valor(f.Valores, "sanic_numerotarjeta") as string)).ToList();
        }

        public bool NumeroEsDePrestamo(string numero)
        {
            var consulta = AyudaDeConsultas.SoloId(TablasDelArea.Arreglo);
            consulta.Criteria.AddCondition("sanic_numeroproducto", ConditionOperator.Equal, numero);
            consulta.Criteria.AddCondition("sanic_producto", ConditionOperator.Equal, (int)ProductoCrediticio.Prestamo);
            return AyudaDeConsultas.Existe(_servicio, consulta);
        }

        private static object Valor(IReadOnlyDictionary<string, object> valores, string columna)
        {
            object valor;
            return valores.TryGetValue(columna, out valor) ? valor : null;
        }
    }
}

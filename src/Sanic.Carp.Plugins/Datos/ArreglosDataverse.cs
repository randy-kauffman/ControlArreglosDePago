using System;
using System.Collections.Generic;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Sanic.Carp.Plugins.Dominio;
using Sanic.Carp.Plugins.Dominio.Puertos;
using Sanic.Carp.Plugins.Infraestructura;

namespace Sanic.Carp.Plugins.Datos
{
    /// <summary><see cref="IArreglos"/> sobre <c>sanic_carp_tbl_arreglo</c> y la bitácora <c>sanic_carp_tbl_generacionformato</c>. Contrato en el puerto y en diseno/03 4.2.</summary>
    internal sealed class ArreglosDataverse : IArreglos
    {
        private const string Tabla = "sanic_carp_tbl_arreglo";
        private const string TablaDeGeneracion = "sanic_carp_tbl_generacionformato";
        private const string TablaDeVersion = "sanic_carp_tbl_versionplantilla";

        private readonly IOrganizationService _servicio;

        public ArreglosDataverse(IOrganizationService servicio)
        {
            if (servicio == null) throw new ArgumentNullException(nameof(servicio));
            _servicio = servicio;
        }

        public FilaDeDatos Leer(Guid id, IReadOnlyCollection<string> columnas)
        {
            return AyudaDeConsultas.LeerFila(_servicio, Tabla, id, columnas);
        }

        public IReadOnlyList<int> NumerosDelCredito(ProductoCrediticio producto, string numeroProducto)
        {
            if (string.IsNullOrEmpty(numeroProducto)) throw new ArgumentException("El numero de producto es obligatorio.", nameof(numeroProducto));
            var consulta = new QueryExpression(Tabla) { ColumnSet = new ColumnSet("sanic_numeroarreglo") };
            // El valor de la condicion es el int del enum, no un OptionSetValue: Dev responde 0x80040203 (RESULTADO.md punto 1).
            consulta.Criteria.AddCondition("sanic_producto", ConditionOperator.Equal, (int)producto);
            consulta.Criteria.AddCondition("sanic_numeroproducto", ConditionOperator.Equal, numeroProducto);
            consulta.Criteria.AddCondition("sanic_numeroarreglo", ConditionOperator.NotNull);

            // Sin filtro de estado: el consecutivo no se reutiliza, tampoco el de un arreglo anulado o descartado (2.0.5).
            var numeros = new List<int>();
            foreach (var arreglo in AyudaDeConsultas.Todas(_servicio, consulta))
            {
                var numero = arreglo.GetAttributeValue<int?>("sanic_numeroarreglo");
                if (numero.HasValue) numeros.Add(numero.Value);
            }
            return numeros;
        }

        public IReadOnlyList<int?> VigentesDelCredito(string numeroProducto, Guid excluirId)
        {
            if (string.IsNullOrEmpty(numeroProducto)) throw new ArgumentException("El numero de producto es obligatorio.", nameof(numeroProducto));
            var vigente = Estados.De(EstadoDeArreglo.Vigente);
            var consulta = new QueryExpression(Tabla) { ColumnSet = new ColumnSet("sanic_numeroarreglo") };
            // Mismo credito = mismo numero, sin mirar el producto (el numero de credito es unico entre productos; decision del usuario, 2026-11-04).
            consulta.Criteria.AddCondition("sanic_numeroproducto", ConditionOperator.Equal, numeroProducto);
            consulta.Criteria.AddCondition("statecode", ConditionOperator.Equal, vigente.StateCode);
            consulta.Criteria.AddCondition("statuscode", ConditionOperator.Equal, vigente.StatusCode);
            consulta.Criteria.AddCondition(AyudaDeConsultas.ColumnaDeId(Tabla), ConditionOperator.NotEqual, excluirId);

            var numeros = new List<int?>();
            foreach (var arreglo in AyudaDeConsultas.Todas(_servicio, consulta)) numeros.Add(arreglo.GetAttributeValue<int?>("sanic_numeroarreglo"));
            return numeros;
        }

        public IReadOnlyList<int> ProductosDelNumero(string numeroProducto, Guid excluirId)
        {
            if (string.IsNullOrEmpty(numeroProducto)) throw new ArgumentException("El numero de producto es obligatorio.", nameof(numeroProducto));
            var consulta = new QueryExpression(Tabla) { ColumnSet = new ColumnSet("sanic_producto") };
            consulta.Criteria.AddCondition("sanic_numeroproducto", ConditionOperator.Equal, numeroProducto);
            consulta.Criteria.AddCondition(AyudaDeConsultas.ColumnaDeId(Tabla), ConditionOperator.NotEqual, excluirId);

            var productos = new List<int>();
            foreach (var arreglo in AyudaDeConsultas.Todas(_servicio, consulta))
            {
                var producto = arreglo.GetAttributeValue<OptionSetValue>("sanic_producto");
                if (producto != null && !productos.Contains(producto.Value)) productos.Add(producto.Value);
            }
            // diseno/09 D-51: el número también puede ser el de una tarjeta de otro arreglo (que es de Tarjeta).
            var tarjetas = new QueryExpression(TablasDelArea.TarjetaDelArreglo) { ColumnSet = new ColumnSet("sanic_arregloid") };
            tarjetas.Criteria.AddCondition("sanic_numerotarjeta", ConditionOperator.Equal, numeroProducto);
            tarjetas.Criteria.AddCondition("sanic_arregloid", ConditionOperator.NotEqual, excluirId);
            if (AyudaDeConsultas.Existe(_servicio, tarjetas) && !productos.Contains((int)ProductoCrediticio.Tarjeta)) productos.Add((int)ProductoCrediticio.Tarjeta);
            return productos;
        }

        public IReadOnlyList<Guid> IdsDeConversacion(Guid conversacionId)
        {
            var consulta = AyudaDeConsultas.SoloId(Tabla);
            consulta.Criteria.AddCondition("sanic_conversacionid", ConditionOperator.Equal, conversacionId);
            return AyudaDeConsultas.Ids(AyudaDeConsultas.Todas(_servicio, consulta));
        }

        public void Actualizar(Guid id, IReadOnlyDictionary<string, object> cambios)
        {
            AyudaDeEscrituras.Actualizar(_servicio, Tabla, id, cambios);
        }

        public Guid RegistrarGeneracion(Guid arregloId, Guid versionId, Guid generadoPorId, DateTime fechaGeneracion, Guid propietarioTeamId)
        {
            // Exactamente cinco columnas y sin sanic_nombre, que completa el autonumerico GEN- (1.1 paso 10b).
            var valores = new Dictionary<string, object>
            {
                { "sanic_arregloid", new ReferenciaDeEntidad(Tabla, arregloId) },
                { "sanic_versionplantillaid", new ReferenciaDeEntidad(TablaDeVersion, versionId) },
                { "sanic_generadoporid", new ReferenciaDeEntidad("systemuser", generadoPorId) },
                { "sanic_fechageneracion", fechaGeneracion },
                { "ownerid", new ReferenciaDeEntidad("team", propietarioTeamId) }
            };
            return AyudaDeEscrituras.Crear(_servicio, TablaDeGeneracion, valores);
        }
    }
}

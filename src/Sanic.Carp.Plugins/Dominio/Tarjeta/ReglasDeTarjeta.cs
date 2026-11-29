using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Sanic.Carp.Plugins.Dominio.Errores;
using Sanic.Carp.Plugins.Dominio.Puertos;

namespace Sanic.Carp.Plugins.Dominio.Tarjeta
{
    /// <summary>Lo que la regla de la tarjeta necesita de su arreglo (lectura con SYSTEM).</summary>
    public sealed class ArregloDeLaTarjeta
    {
        public Guid Id { get; }
        public string Nombre { get; }
        /// <summary><c>sanic_producto</c> = Tarjeta.</summary>
        public bool EsTarjeta { get; }
        /// <summary>Activo (Borrador o Vigente) y sin congelar: un Vigente reabierto también (diseno/09 5.3).</summary>
        public bool Editable { get; }
        public decimal? TipoCambio { get; }
        /// <summary>El <c>ownerid</c> del arreglo: la tarjeta nace con el mismo (diseno/09 4.1).</summary>
        public ReferenciaDeEntidad Propietario { get; }

        public ArregloDeLaTarjeta(Guid id, string nombre, bool esTarjeta, bool editable, decimal? tipoCambio, ReferenciaDeEntidad propietario = null)
        {
            Propietario = propietario;
            Id = id;
            Nombre = nombre;
            EsTarjeta = esTarjeta;
            Editable = editable;
            TipoCambio = tipoCambio;
        }
    }

    /// <summary>Una tarjeta ya guardada del mismo arreglo.</summary>
    public sealed class TarjetaExistente
    {
        public Guid Id { get; }
        public int? Orden { get; }
        /// <summary>Normalizado (como se guarda).</summary>
        public string Numero { get; }

        public TarjetaExistente(Guid id, int? orden, string numero)
        {
            Id = id;
            Orden = orden;
            Numero = numero;
        }
    }

    /// <summary>Las lecturas con SYSTEM de la regla de la tarjeta (las implementa <c>Datos/LecturasDeTarjetaDataverse</c>).</summary>
    public interface ILecturasDeTarjeta
    {
        /// <summary>El arreglo, o <c>null</c> si no existe o no se puede leer.</summary>
        ArregloDeLaTarjeta Arreglo(Guid arregloId);

        /// <summary>Las tarjetas del arreglo (id, orden y número).</summary>
        IReadOnlyList<TarjetaExistente> Tarjetas(Guid arregloId);

        /// <summary>¿Algún arreglo de Préstamo, en cualquier estado, tiene ese <c>sanic_numeroproducto</c>? (D-43, D-51).</summary>
        bool NumeroEsDePrestamo(string numero);
    }

    /// <summary>Un Create, Update o Delete de <c>sanic_carp_tbl_tarjetaarreglo</c>.</summary>
    public sealed class PedidoDeTarjeta
    {
        public string Mensaje { get; }
        public Guid TarjetaId { get; }
        public IReadOnlyDictionary<string, object> Target { get; }
        public IReadOnlyDictionary<string, object> PreImagen { get; }
        public IIdentidadDeEjecucion Identidad { get; }
        public ILecturasDeTarjeta Lecturas { get; }

        public PedidoDeTarjeta(string mensaje, Guid tarjetaId, IReadOnlyDictionary<string, object> target, IReadOnlyDictionary<string, object> preImagen,
            IIdentidadDeEjecucion identidad, ILecturasDeTarjeta lecturas)
        {
            if (mensaje == null) throw new ArgumentNullException(nameof(mensaje));
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (preImagen == null) throw new ArgumentNullException(nameof(preImagen));
            if (identidad == null) throw new ArgumentNullException(nameof(identidad));
            if (lecturas == null) throw new ArgumentNullException(nameof(lecturas));
            Mensaje = mensaje;
            TarjetaId = tarjetaId;
            Target = target;
            PreImagen = preImagen;
            Identidad = identidad;
            Lecturas = lecturas;
        }
    }

    /// <summary>
    /// Las tarjetas del arreglo antes de guardarse (diseno/09-arreglo-tarjetas.md 5.2; step <c>TarjetaArregloStep</c>). El sistema pasa sin validar (DC-03). Para una persona, gana el primero:
    /// (1) Update: cambió el arreglo, el orden, el dolarizado o el código ⇒ <c>CARP-TAR-006</c>; sin ningún cambio, permite sin leer nada. Create: sin arreglo ⇒ <c>CARP-TAR-007</c>; orden, dolarizado
    /// o código con valor ⇒ <c>CARP-TAR-006</c>. (2) El arreglo (de la pre-imagen en Update y Delete): no existe o no es de Tarjeta ⇒ <c>CARP-TAR-001</c>; congelado o cerrado ⇒ <c>CARP-TAR-002</c>; un Delete
    /// cuyo arreglo ya no existe pasa (cascada). (3) Número normalizado y saldos efectivos vacíos ⇒ <c>CARP-TAR-007</c>; los dos saldos en 0 ⇒ <c>CARP-TAR-005</c>. (4) Create con 10 ⇒ <c>CARP-TAR-003</c>;
    /// número repetido en el arreglo ⇒ <c>CARP-TAR-004</c>; número de un préstamo ⇒ <c>CARP-ARR-032</c>. Escribe el número normalizado, el dolarizado y, en Create, el primer orden libre y el código.
    /// </summary>
    public static class ReglasDeTarjeta
    {
        public const int MaximoPorArreglo = 10;
        private const string ColArreglo = "sanic_arregloid";
        private const string ColNombre = "sanic_nombre";
        private const string ColOrden = "sanic_orden";
        private const string ColNumero = "sanic_numerotarjeta";
        private const string ColCordobas = "sanic_saldocordobas";
        private const string ColDolares = "sanic_saldodolares";
        private const string ColDolarizado = "sanic_saldodolarizado";

        private static readonly IReadOnlyList<string> PreImagen = new ReadOnlyCollection<string>(new[]
        {
            ColArreglo, ColNombre, ColOrden, ColNumero, ColCordobas, ColDolares, ColDolarizado
        });

        private static readonly IReadOnlyList<string> DelSistema = new ReadOnlyCollection<string>(new[] { ColArreglo, ColNombre, ColOrden, ColDolarizado });

        /// <summary>Las columnas de la pre-imagen del step de Update y de Delete.</summary>
        public static IReadOnlyList<string> ColumnasDeLaPreImagen { get { return PreImagen; } }

        /// <summary>El código de la tarjeta: <c>ARR-000200-T03</c>.</summary>
        public static string NombreDeTarjeta(string nombreDelArreglo, int orden)
        {
            return (nombreDelArreglo ?? string.Empty) + "-T" + orden.ToString("D2", CultureInfo.InvariantCulture);
        }

        public static ResultadoDeEvaluacion Evaluar(PedidoDeTarjeta pedido)
        {
            if (pedido == null) throw new ArgumentNullException(nameof(pedido));
            var esCreate = pedido.Mensaje == "Create";
            var esDelete = pedido.Mensaje == "Delete";
            var target = pedido.Target;

            if (!esCreate && !esDelete)
            {
                var cambiadas = PreImagen.Where(c => Cambios.Distinto(target, pedido.PreImagen, c)).ToList();
                if (cambiadas.Count == 0) return ResultadoDeEvaluacion.Permitir();
                if (pedido.Identidad.EsEscrituraDelSistema) return ResultadoDeEvaluacion.Permitir();
                var delSistema = cambiadas.Where(c => DelSistema.Contains(c)).ToList();
                if (delSistema.Count > 0) return ResultadoDeEvaluacion.Rechazar(CodigosDeError.TAR_006.Crear(string.Join(", ", delSistema)));
            }
            else if (pedido.Identidad.EsEscrituraDelSistema)
            {
                return ResultadoDeEvaluacion.Permitir();
            }

            if (esCreate)
            {
                if (Referencia(target, ColArreglo) == null) return ResultadoDeEvaluacion.Rechazar(CodigosDeError.TAR_007.Crear(ColArreglo));
                var conValor = DelSistema.Where(c => c != ColArreglo && ConValor(target, c)).ToList();
                if (conValor.Count > 0) return ResultadoDeEvaluacion.Rechazar(CodigosDeError.TAR_006.Crear(string.Join(", ", conValor)));
            }

            var referencia = esCreate ? Referencia(target, ColArreglo) : Referencia(pedido.PreImagen, ColArreglo);
            var arreglo = referencia == null ? null : pedido.Lecturas.Arreglo(referencia.Id);
            if (esDelete && arreglo == null) return ResultadoDeEvaluacion.Permitir();
            if (arreglo == null || !arreglo.EsTarjeta) return ResultadoDeEvaluacion.Rechazar(CodigosDeError.TAR_001.Crear());
            if (!arreglo.Editable) return ResultadoDeEvaluacion.Rechazar(CodigosDeError.TAR_002.Crear());
            if (esDelete) return ResultadoDeEvaluacion.Permitir();

            var numero = NormalizadorDeTexto.NumeroDeProducto(Efectivo(pedido, ColNumero) as string);
            var cordobas = Monto(Efectivo(pedido, ColCordobas));
            var dolares = Monto(Efectivo(pedido, ColDolares));
            var faltan = new List<string>();
            if (numero == null) faltan.Add(ColNumero);
            if (!cordobas.HasValue) faltan.Add(ColCordobas);
            if (!dolares.HasValue) faltan.Add(ColDolares);
            if (faltan.Count > 0) return ResultadoDeEvaluacion.Rechazar(CodigosDeError.TAR_007.Crear(string.Join(", ", faltan)));
            if (cordobas.Value == 0m && dolares.Value == 0m) return ResultadoDeEvaluacion.Rechazar(CodigosDeError.TAR_005.Crear());

            var existentes = pedido.Lecturas.Tarjetas(arreglo.Id).Where(t => t.Id != pedido.TarjetaId).ToList();
            if (esCreate && existentes.Count >= MaximoPorArreglo) return ResultadoDeEvaluacion.Rechazar(CodigosDeError.TAR_003.Crear());
            if (existentes.Any(t => string.Equals(t.Numero, numero, StringComparison.Ordinal))) return ResultadoDeEvaluacion.Rechazar(CodigosDeError.TAR_004.Crear(numero));
            if (pedido.Lecturas.NumeroEsDePrestamo(numero)) return ResultadoDeEvaluacion.Rechazar(CodigosDeError.ARR_032.Crear(numero, "préstamo"));

            var escribir = new Dictionary<string, object>(StringComparer.Ordinal) { { ColNumero, numero } };
            if (arreglo.TipoCambio.HasValue && arreglo.TipoCambio.Value > 0m)
                escribir[ColDolarizado] = CalculosDeTarjeta.SaldoDolarizado(cordobas.Value, dolares.Value, arreglo.TipoCambio.Value);
            if (esCreate)
            {
                var usados = new HashSet<int>(existentes.Where(t => t.Orden.HasValue).Select(t => t.Orden.Value));
                var orden = Enumerable.Range(1, MaximoPorArreglo).First(n => !usados.Contains(n));
                escribir[ColOrden] = orden;
                escribir[ColNombre] = NombreDeTarjeta(arreglo.Nombre, orden);
                if (arreglo.Propietario != null) escribir["ownerid"] = arreglo.Propietario;
            }
            return ResultadoDeEvaluacion.Permitir(escribir);
        }

        private static object Valor(IReadOnlyDictionary<string, object> valores, string columna)
        {
            object valor;
            return valores.TryGetValue(columna, out valor) ? valor : null;
        }

        private static object Efectivo(PedidoDeTarjeta pedido, string columna)
        {
            object valor;
            return pedido.Target.TryGetValue(columna, out valor) ? valor : Valor(pedido.PreImagen, columna);
        }

        private static bool ConValor(IReadOnlyDictionary<string, object> valores, string columna)
        {
            var valor = Valor(valores, columna);
            var texto = valor as string;
            return valor != null && (texto == null || texto.Length > 0);
        }

        private static ReferenciaDeEntidad Referencia(IReadOnlyDictionary<string, object> valores, string columna)
        {
            return Valor(valores, columna) as ReferenciaDeEntidad;
        }

        internal static decimal? Monto(object valor)
        {
            var dinero = valor as ValorDeDinero;
            if (dinero != null) return dinero.Valor;
            return valor as decimal?;
        }
    }
}

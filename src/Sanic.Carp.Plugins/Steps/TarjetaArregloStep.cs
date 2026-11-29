using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Sanic.Carp.Plugins.Datos;
using Sanic.Carp.Plugins.Dominio;
using Sanic.Carp.Plugins.Dominio.Tarjeta;
using Sanic.Carp.Plugins.Infraestructura;

namespace Sanic.Carp.Plugins.Steps
{
    /// <summary>
    /// S-39 a S-41 (diseno/09-arreglo-tarjetas.md 5.2; diseno/03 2.12): Create, Update y Delete · PreOperation · síncrono · orden 10 sobre <c>sanic_carp_tbl_tarjetaarreglo</c>; Update y Delete con
    /// pre-imagen <c>PreImagen</c> (<see cref="ReglasDeTarjeta.ColumnasDeLaPreImagen"/>). Área de error: <c>TAR</c>. La regla vive en <see cref="ReglasDeTarjeta"/>; el step completa la pre-imagen (las nulas que
    /// Dev omite pasan a <c>null</c>), lee con SYSTEM y pone en el <c>Target</c> lo que la regla escribe (en Delete no hay nada que escribir).
    /// </summary>
    public sealed class TarjetaArregloStep : BaseDeStep
    {
        private static readonly IReadOnlyList<RegistroEsperado> Registros = new ReadOnlyCollection<RegistroEsperado>(new[]
        {
            new RegistroEsperado("Create", EtapaDelPipeline.PreOperation, false, 10, new[] { TablasDelArea.TarjetaDelArreglo }, null, null),
            new RegistroEsperado("Update", EtapaDelPipeline.PreOperation, false, 10, new[] { TablasDelArea.TarjetaDelArreglo }, null, ReglasDeTarjeta.ColumnasDeLaPreImagen),
            new RegistroEsperado("Delete", EtapaDelPipeline.PreOperation, false, 10, new[] { TablasDelArea.TarjetaDelArreglo }, null, ReglasDeTarjeta.ColumnasDeLaPreImagen)
        });

        internal override string Area { get { return "TAR"; } }

        internal override IReadOnlyList<RegistroEsperado> RegistrosEsperados { get { return Registros; } }

        internal override void Ejecutar(ContextoDeStep contexto)
        {
            var esDelete = string.Equals(contexto.Mensaje, "Delete", StringComparison.Ordinal);
            var esCreate = string.Equals(contexto.Mensaje, "Create", StringComparison.Ordinal);
            var target = esDelete ? (IReadOnlyDictionary<string, object>)new Dictionary<string, object>(StringComparer.Ordinal) : contexto.TargetNeutro();

            var previa = new Dictionary<string, object>(StringComparer.Ordinal);
            if (!esCreate)
            {
                var imagen = contexto.PreImagenNeutra();
                if (imagen != null) foreach (var par in imagen) previa[par.Key] = par.Value;
                foreach (var columna in ReglasDeTarjeta.ColumnasDeLaPreImagen)
                    if (!previa.ContainsKey(columna)) previa[columna] = null;
            }

            var resultado = ReglasDeTarjeta.Evaluar(new PedidoDeTarjeta(contexto.Mensaje, contexto.IdPrimario, target, previa, contexto.Identidad,
                new LecturasDeTarjetaDataverse(contexto.ServicioComoSistema)));
            if (!resultado.Permitida) throw resultado.Error;
            if (esDelete) return;

            var entidad = contexto.Target;
            foreach (var par in resultado.Escribir) entidad[par.Key] = ConversorDeEntidades.AValorDelSdk(par.Value);
        }
    }
}

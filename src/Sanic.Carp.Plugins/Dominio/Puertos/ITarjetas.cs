using System;
using System.Collections.Generic;

namespace Sanic.Carp.Plugins.Dominio.Puertos
{
    /// <summary>Las tarjetas de un arreglo de tarjeta (<c>sanic_carp_tbl_tarjetaarreglo</c>, diseno/09 4.1). Lo implementa <c>Datos/TarjetasDataverse</c>.</summary>
    internal interface ITarjetas
    {
        /// <summary>Las tarjetas del arreglo, por <c>sanic_orden</c>, con las columnas pedidas.</summary>
        IReadOnlyList<FilaDeDatos> Listar(Guid arregloId, IReadOnlyCollection<string> columnas);
    }
}

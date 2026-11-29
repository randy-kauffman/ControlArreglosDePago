#!/usr/bin/env python3
"""Migración de 1.2.0 (diseno/09-arreglo-tarjetas.md §8): marca la versión de plantilla `v07` como Préstamo con prefijo `F-NIC-0000052`.

    python3 herramientas/migrar/v07_a_prestamo.py [--solo-verificar]

Idempotente. Busca las versiones `v07` (todas las que haya); si exactamente una tiene el producto vacío, le escribe `sanic_producto` = Préstamo y
`sanic_prefijoarchivo` = `F-NIC-0000052`, y no toca ninguna otra columna. El plugin de la versión lo admite aunque esté Vigente: es la excepción de
migración (`ReglasDeVersion`, una versión sin producto completa producto y prefijo, y nada más). Una v07 que ya tiene producto Préstamo es `ya_existia`; con
otro producto, o más de una sin producto, es `difiere` y no se escribe nada. Nunca borra.

Última línea: JSON con `estado` (actualizado | ya_existia | difiere | error), `componente`, `detalle`.
"""
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

PRESTAMO = 159460001
PREFIJO = "F-NIC-0000052"
TABLA = "sanic_carp_tbl_versionplantillas"


def salida(estado, detalle):
    print(json.dumps({"estado": estado, "componente": "v07", "detalle": detalle}, ensure_ascii=False))
    return 0 if estado in ("actualizado", "ya_existia") else 1


def migrar(dv, solo_verificar):
    est, cuerpo, _ = dv.call("GET", f"{TABLA}?$select=sanic_carp_tbl_versionplantillaid,sanic_producto,sanic_prefijoarchivo,sanic_estado&$filter=sanic_nombre eq 'v07'")
    if est != 200:
        return "error", f"la lectura de las versiones v07 devolvió HTTP {est}: {cuerpo}"
    filas = cuerpo.get("value") or []
    if not filas:
        return "difiere", "no hay ninguna versión v07"
    con_prestamo = [f for f in filas if f.get("sanic_producto") == PRESTAMO]
    sin_producto = [f for f in filas if f.get("sanic_producto") is None]
    otras = [f for f in filas if f.get("sanic_producto") not in (None, PRESTAMO)]
    if otras:
        return "difiere", f"hay {len(otras)} v07 con otro producto; no se toca nada"
    if not sin_producto:
        prefijos = {f.get("sanic_prefijoarchivo") for f in con_prestamo}
        if prefijos == {PREFIJO}:
            return "ya_existia", f"{len(con_prestamo)} v07 de Préstamo con prefijo {PREFIJO}"
        return "difiere", f"la v07 de Préstamo tiene prefijo {sorted(map(str, prefijos))}, se esperaba {PREFIJO}"
    if len(sin_producto) > 1 or con_prestamo:
        return "difiere", f"hay {len(sin_producto)} v07 sin producto y {len(con_prestamo)} de Préstamo; se esperaba una sola v07"
    fila = sin_producto[0]
    vid = fila["sanic_carp_tbl_versionplantillaid"]
    if solo_verificar:
        return "difiere", f"la v07 {vid} no tiene producto (correr sin --solo-verificar para migrarla)"
    est, cuerpo, _ = dv.call("PATCH", f"{TABLA}({vid})", {"sanic_producto": PRESTAMO, "sanic_prefijoarchivo": PREFIJO})
    if est not in (200, 204):
        return "error", f"el PATCH de la v07 devolvió HTTP {est}: {cuerpo}"
    return "actualizado", f"la v07 {vid} (estado {fila.get('sanic_estado')}) quedó como Préstamo con prefijo {PREFIJO}"


def main():
    from dataverse_api import Dataverse
    estado, detalle = migrar(Dataverse(), "--solo-verificar" in sys.argv[1:])
    return salida(estado, detalle)


if __name__ == "__main__":
    sys.exit(main())

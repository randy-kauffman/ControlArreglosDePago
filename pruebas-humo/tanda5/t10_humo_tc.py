"""Tanda 5 de humo (2026-11-28), Dev, datos ficticios HUMO-TC-*. Sin correos. Versión 1.2.0: arreglo de tarjeta (diseno/09). Las acciones de personas van como
`# User 8` (Oficial) con MSCRMCallerID. Nunca imprime secretos, tokens ni direcciones. No borra nada: las filas HUMO quedan en estado.json."""
import base64
import io
import json
import os
import sys
import urllib.error
import urllib.request

AQUI5 = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(AQUI5, "..", "tanda1"))
import hlib as _h  # noqa: E402
from hlib import *  # noqa: E402,F401,F403

_h.ESTADO = os.path.join(AQUI5, "estado.json")
_h.EVID = os.path.join(AQUI5, "evidencia")
os.makedirs(_h.EVID, exist_ok=True)

OFICIAL = "fab4b6ed-6116-f111-8342-000d3a316609"  # # User 8
API = "sanic_carp_capi_generarformato"
CAB = {"MSCRMCallerID": OFICIAL}
dv = adm()
CL, AR, CU = conjuntos(dv)["cliente"], conjuntos(dv)["arreglo"], conjuntos(dv)["cuota"]
TJ = get(dv, "EntityDefinitions(LogicalName='sanic_carp_tbl_tarjetaarreglo')?$select=EntitySetName")["EntitySetName"]
RES = []


def v(paso, ok, esperado, obtenido):
    RES.append({"paso": paso, "ok": bool(ok), "esperado": esperado, "obtenido": obtenido})
    print(("OK   " if ok else "FALLA"), paso, "->", str(obtenido)[:230])


def msg(b):
    return (b.get("error") if isinstance(b, dict) else str(b)) or ""


def como_oficial(metodo, ruta, cuerpo=None):
    return dv.call(metodo, ruta, cuerpo, cabeceras={**PREFER_REP, **CAB} if metodo == "POST" else CAB)


def tarjeta(arreglo, numero, cordobas, dolares):
    est, b, _ = como_oficial("POST", TJ, {"sanic_arregloid@odata.bind": f"/{AR}({arreglo})", "sanic_numerotarjeta": numero,
                                          "sanic_saldocordobas": cordobas, "sanic_saldodolares": dolares})
    rid = b.get("sanic_carp_tbl_tarjetaarregloid") if est == 201 else None
    if rid:
        registrar("tarjeta-" + numero, TJ, rid, "HUMO TC")
    return est, b, rid


def arreglo(rid):
    r = get(dv, f"{AR}({rid})?$select=sanic_nombre,statecode,statuscode,sanic_moneda,sanic_saldoinicial,sanic_plazo,sanic_totalcordobas,sanic_totaldolares,"
                f"sanic_fechafin,sanic_numeroarreglo,sanic_numeroprovisional,sanic_fechacongelamiento")
    return {k: x for k, x in r.items() if not k.startswith("@")}


def cuotas(rid):
    return get(dv, f"{CU}?$select=sanic_numero,sanic_fechavencimiento,sanic_monto&$filter=_sanic_arregloid_value eq {rid}&$orderby=sanic_numero")["value"]


def subir(rid, nombre, contenido):
    h = {"Authorization": "Bearer " + dv._token, "Accept": "application/json", "OData-MaxVersion": "4.0", "OData-Version": "4.0",
         "Content-Type": "application/octet-stream", "x-ms-file-name": nombre, "MSCRMCallerID": OFICIAL}
    req = urllib.request.Request(dv.api + f"{AR}({rid})/sanic_documentofirmado", method="PATCH", headers=h, data=contenido)
    try:
        with urllib.request.urlopen(req, timeout=300) as r:
            return r.status, ""
    except urllib.error.HTTPError as e:
        return e.code, e.read().decode()[:300]


def alta_tc(cliente, **mas):
    c = {"sanic_producto": PROD_TARJETA, "sanic_tipo": TIPO_TEMPORAL, "sanic_tipocambio": 36.6243, "sanic_cuotamensual": 64.03, "sanic_fechainicio": "2026-12-10",
         "sanic_diapago": 5, "sanic_congelacargos": True, "sanic_cuentadebitar": "HUMO-cta-TC", "sanic_fechaformalizacion": "2026-11-28", **OWNER,
         "sanic_clienteid@odata.bind": f"/{CL}({cliente})", "sanic_oficialid@odata.bind": f"/systemusers({OFICIAL})"}
    c.update(mas)
    est, b, _ = como_oficial("POST", AR, c)
    rid = b.get("sanic_carp_tbl_arregloid") if est == 201 else None
    if rid:
        registrar("arreglo-tc-" + str(len(RES)), AR, rid, "HUMO TC")
    return est, b, rid


# --- 1. alta TC sin tarjetas
est, b, CLIENTE = crear(dv, "cliente-tc", "cliente", {"sanic_nombrecompleto": "HUMO TC Cliente", "sanic_cedula": "HUMO-ced-tc", **OWNER}, "HUMO TC")
v("1a cliente HUMO (admin)", est == 201, 201, est)
est, b, A = alta_tc(CLIENTE)
v("1b alta TC como Oficial", est == 201, 201, est if est == 201 else (est, msg(b)[:200]))
a = arreglo(A)
v("1c nace en dólares, saldo 0, sin plazo ni cuotas", a.get("sanic_moneda") == MONEDA_USD and float(a.get("sanic_saldoinicial") or 0) == 0 and a.get("sanic_plazo") is None
  and not cuotas(A), "USD/0/None/0", a)

# --- 2. generar sin tarjetas
est, b, _ = llamar(dv, API, {"arregloid": A}, caller=OFICIAL)
# Una Custom API devuelve el mensaje CON su código (CARP-GEN-013: …); el JS del formulario lo quita al mostrarlo (textoDeError). Los steps, en cambio, van sin código.
v("2 generar sin tarjetas: GEN-013", est >= 400 and msg(b).startswith("CARP-GEN-013:") and "no tiene tarjetas" in msg(b), "4xx", (est, msg(b)[:200]))

# --- 3. tres tarjetas
ids = []
for i, (c, d) in enumerate([(1000, 100.5), (2000, 201), (3000, 301.5)], start=1):
    est, b, rid = tarjeta(A, f"HUMO TC 000{i}", c, d)
    ids.append(rid)
    v(f"3.{i} tarjeta {i} como Oficial", est == 201, 201, est if est == 201 else (est, msg(b)[:200]))
a = arreglo(A)
cs = cuotas(A)
v("3.4 saldo 766.82, plazo 12, totales y 12 cuotas", abs(float(a.get("sanic_saldoinicial") or 0) - 766.82) < 0.001 and a.get("sanic_plazo") == 12 and len(cs) == 12
  and float(a.get("sanic_totalcordobas") or 0) == 6000, "766.82/12/12", {**a, "cuotas": len(cs)})
v("3.5 calendario: 2026-12-10, 2027-01-05 ... 2027-11-05", bool(cs) and cs[0]["sanic_fechavencimiento"].startswith("2026-12-10") and cs[1]["sanic_fechavencimiento"].startswith("2027-01-05")
  and cs[-1]["sanic_fechavencimiento"].startswith("2027-11-05"), "fechas", [c["sanic_fechavencimiento"][:10] for c in cs[:2]] + [cs[-1]["sanic_fechavencimiento"][:10]] if cs else [])
t3 = get(dv, f"{TJ}({ids[2]})?$select=sanic_orden,sanic_nombre,sanic_numerotarjeta,sanic_saldodolarizado")
v("3.6 la tercera: orden 3, código -T03, número normalizado, dolarizado 383.41", t3.get("sanic_orden") == 3 and str(t3.get("sanic_nombre")).endswith("-T03")
  and t3.get("sanic_numerotarjeta") == "HUMOTC0003" and abs(float(t3.get("sanic_saldodolarizado") or 0) - 383.41) < 0.001, "3/-T03", {k: x for k, x in t3.items() if not k.startswith("@")})

# --- 4. rechazos de tarjetas
est, b, _ = tarjeta(A, "humo tc 0001", 1, 1)
v("4a número repetido en el arreglo: TAR-004", est >= 400 and "ya está en este arreglo" in msg(b), "4xx", (est, msg(b)[:200]))
est, b, _ = tarjeta(A, "HUMO TC 0009", 0, 0)
v("4b saldos en 0: TAR-005", est >= 400 and "saldo en córdobas o en dólares" in msg(b), "4xx", (est, msg(b)[:200]))
est, b = actualizar(dv, "arreglo", A, {"sanic_producto": PROD_PRESTAMO}, cabeceras=CAB)
v("4c cambiar el producto: ARR-033", est >= 400 and "no se cambia" in msg(b), "4xx", (est, msg(b)[:200]))
cp = {"sanic_producto": PROD_PRESTAMO, "sanic_numeroproducto": "HUMO TC 0001", "sanic_tipo": TIPO_TEMPORAL, "sanic_moneda": MONEDA_COR, "sanic_saldoinicial": 1000,
      "sanic_montoabonado": 0, "sanic_plazo": 4, "sanic_cuotamensual": 300, "sanic_fechainicio": "2026-12-05", "sanic_cuentadebitar": "HUMO-cta-TC",
      "sanic_fechaformalizacion": "2026-11-28", **OWNER, "sanic_clienteid@odata.bind": f"/{CL}({CLIENTE})", "sanic_oficialid@odata.bind": f"/systemusers({OFICIAL})"}
est, b, _ = como_oficial("POST", AR, cp)
v("4d un préstamo con el número de una tarjeta: ARR-032", est >= 400 and "tarjeta" in msg(b) and "HUMOTC0001" in msg(b), "4xx", (est, msg(b)[:200]))

# --- 5. borrar la segunda tarjeta: renumera y recalcula
est, b, _ = como_oficial("DELETE", f"{TJ}({ids[1]})")
t3 = get(dv, f"{TJ}({ids[2]})?$select=sanic_orden,sanic_nombre")
a = arreglo(A)
v("5 borrar la 2.ª: la 3.ª pasa a orden 2 y el saldo a 511.21 (8 cuotas)", est in (200, 204) and t3.get("sanic_orden") == 2 and abs(float(a.get("sanic_saldoinicial") or 0) - 511.21) < 0.001
  and len(cuotas(A)) == 8, "2/511.21/8", (est, t3.get("sanic_orden"), a.get("sanic_saldoinicial"), len(cuotas(A))))

# --- 6. generar el formato TC
est, b, seg = llamar(dv, API, {"arregloid": A}, caller=OFICIAL)
ok = est == 200
v("6a generar formato TC (Oficial)", ok, 200, est if ok else (est, msg(b)[:200]))
if ok:
    nombre = b.get("nombrearchivo")
    v("6b el archivo se llama como el arreglo, sin prefijo (D-55)", nombre == a.get("sanic_nombre") + ".xlsx", a.get("sanic_nombre") + ".xlsx", nombre)
    contenido = base64.b64decode(b.get("archivo"))
    with open(os.path.join(_h.EVID, "10_" + nombre.replace("ARR", "HUMO-ARR")), "wb") as f:
        f.write(contenido)
    import openpyxl
    ws = openpyxl.load_workbook(io.BytesIO(contenido)).active
    v("6c celdas: B15 número, E15 dolarizado, E25 total, E12 tipo de cambio, E8 SI, E10 plazo", ws["B15"].value == "HUMOTC0001" and abs(float(ws["E15"].value) - 127.80) < 0.001
      and abs(float(ws["E25"].value) - 511.21) < 0.001 and abs(float(ws["E12"].value) - 36.6243) < 0.0001 and ws["E8"].value == "SI" and ws["E10"].value == 8,
      "valores", [ws[c].value for c in ("B15", "E15", "B16", "E25", "E12", "E8", "E10", "C10")])
    a = arreglo(A)
    v("6d queda congelado y sin provisional", a.get("sanic_fechacongelamiento") is not None and a.get("sanic_numeroprovisional") is None and b.get("numeroprovisional") in (0, None),
      "congelado", (a.get("sanic_fechacongelamiento"), a.get("sanic_numeroprovisional")))

# --- 7. congelado: no se tocan tarjetas; formalizar
est, b, _ = tarjeta(A, "HUMO TC 0004", 10, 10)
v("7a agregar tarjeta a un TC congelado: TAR-002", est >= 400 and "congelado o cerrado" in msg(b), "4xx", (est, msg(b)[:200]))
est, t = subir(A, "firmado.pdf", b"%PDF-1.4 HUMO ficticio\n%%EOF\n")
v("7b subir documento firmado", est in (200, 204), "2xx", (est, t[:160]))
est, b = actualizar(dv, "arreglo", A, {"statecode": 0, "statuscode": 159460001}, cabeceras=CAB)
a = arreglo(A)
v("7c formalizar el TC: Vigente sin número de arreglo (D-54)", est in (200, 204) and a.get("statuscode") == 159460001 and a.get("sanic_numeroarreglo") is None,
  "Vigente/None", (est, msg(b)[:150], a.get("statuscode"), a.get("sanic_numeroarreglo")))

# --- 8. un Vigente por tarjeta
est, b, B = alta_tc(CLIENTE)
v("8a segundo TC", est == 201, 201, est if est == 201 else (est, msg(b)[:200]))
est, b, _ = tarjeta(B, "HUMO TC 0001", 500, 0)
v("8b la misma tarjeta en un borrador: se permite", est == 201, 201, est if est == 201 else (est, msg(b)[:200]))
est, b, _ = llamar(dv, API, {"arregloid": B}, caller=OFICIAL)
v("8c generar el segundo", est == 200, 200, est if est == 200 else (est, msg(b)[:200]))
subir(B, "firmado.pdf", b"%PDF-1.4 HUMO ficticio\n%%EOF\n")
est, b = actualizar(dv, "arreglo", B, {"statecode": 0, "statuscode": 159460001}, cabeceras=CAB)
v("8d formalizar con la tarjeta en otro Vigente: ARR-030 nombra la tarjeta", est >= 400 and "HUMOTC0001" in msg(b) and "CARP-" not in msg(b), "4xx", (est, msg(b)[:200]))

# --- 9. regresión de préstamo: el nombre del archivo sigue con el prefijo de la v07
cp["sanic_numeroproducto"] = "HUMO-TC-PRE-0001"
est, b, P = como_oficial("POST", AR, cp)
P = b.get("sanic_carp_tbl_arregloid") if est == 201 else None
if P:
    registrar("prestamo-regresion", AR, P, "HUMO TC")
v("9a alta de préstamo", est == 201, 201, est if est == 201 else (est, msg(b)[:200]))
if P:
    est, b, _ = llamar(dv, API, {"arregloid": P}, caller=OFICIAL)
    nombre = b.get("nombrearchivo") if est == 200 else None
    v("9b el préstamo genera F-NIC-0000052-ARR-….xlsx", est == 200 and str(nombre).startswith("F-NIC-0000052-ARR-"), "F-NIC-0000052-…", (est, nombre or msg(b)[:200]))

volcar("10_humo_tc.json", RES)
print(sum(1 for r in RES if r["ok"]), "de", len(RES), "OK")

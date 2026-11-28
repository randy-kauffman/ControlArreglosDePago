#!/usr/bin/env python3
"""Genera la plantilla TC v01 (Arreglo de Pagos Administrativo) desde el formato de negocio, editando el XML del paquete.

Mismo método que crear_v07.py: no se usa openpyxl (descarta printerSettings y calcChain y reescribe
todas las partes). Solo se tocan sheet1, sharedStrings, workbook, docProps/core y se quita calcChain.
Cambios (diseno/09-arreglo-tarjetas.md 2.1):

  1. C4 (=TODAY()) y E4 (nombre del oficial) quedan vacías: las escribe el generador.
  2. E10 (plazo) = ROUNDUP(C9/E9,0) (D-47).
  3. B14 dice "Numero de Tarjeta" (reutiliza el texto de B29).
  4. Números preimpresos de tarjeta (A15:A24) y de cuota (A57:A104) vacíos.
  5. Detalle de pagos (oculto, D-48): fórmulas explícitas por tarjeta, corregidas (las filas 33 y 34
     tomaban las tarjetas 9 y 10) y de 5 a 10 filas. Todo lo que está debajo baja 5 filas.
  6. Sin calcChain y con fullCalcOnLoad: Excel recalcula al abrir.
  7. Sin metadatos de personas (autor, última modificación, ruta del archivo).
  8. Con --marcador-correo, el correo del pie se reemplaza por un marcador (copia para el repo público).

Uso: crear_tc_v01.py <formato_negocio.xlsx> <salida.xlsx> [--marcador-correo]
"""
import copy
import re
import sys
import zipfile

from lxml import etree

NS = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
N = {"m": NS}
Q = lambda t: "{%s}%s" % (NS, t)

HOJA = "xl/worksheets/sheet1.xml"
TARJETAS = 10
PRIMERA_TARJETA = 15             # saldos: filas 15 a 24
PRIMERA_DETALLE = 30             # detalle: filas 30 a 34 en el original
ULTIMA_DETALLE_ORIGINAL = 34
DESPLAZAMIENTO = 5               # filas que se agregan al detalle (5 -> 10)
PRIMERA_CUOTA, ULTIMA_CUOTA = 57, 104
CORREO = "arreglosdepagos@baccredomatic.ni"
MARCADOR = "correo-del-area@ejemplo.invalid"


def parse(data):
    return etree.fromstring(data)


def serialize(root):
    return etree.tostring(root, xml_declaration=True, encoding="UTF-8", standalone=True)


def celda(root, ref):
    r = root.xpath("//m:c[@r='%s']" % ref, namespaces=N)
    if len(r) != 1:
        raise SystemExit("celda %s no encontrada de forma única" % ref)
    return r[0]


def vaciar_celda(c):
    """Deja la celda vacía conservando r y s (estilo)."""
    for hijo in list(c):
        c.remove(hijo)
    c.attrib.pop("t", None)


def poner_formula(c, texto):
    vaciar_celda(c)
    etree.SubElement(c, Q("f")).text = texto


def desplazar_ref(ref, delta):
    m = re.fullmatch(r"(\$?[A-Z]+\$?)(\d+)", ref)
    return "%s%d" % (m.group(1), int(m.group(2)) + delta)


def desplazar_formula(texto, desde, delta):
    """Baja delta filas las referencias a filas >= desde (las de las filas desplazadas)."""
    def sub(m):
        col, fila = m.group(1), int(m.group(2))
        return "%s%d" % (col, fila + delta) if fila >= desde else m.group(0)
    return re.sub(r"(\$?[A-Z]{1,3}\$?)(\d+)", sub, texto)


def editar_hoja(data, i_tarjeta):
    root = parse(data)
    sheet_data = root.find(Q("sheetData"))
    filas = {int(f.get("r")): f for f in sheet_data.findall(Q("row"))}

    # 1. Fecha y oficial: los escribe el generador.
    vaciar_celda(celda(root, "C4"))
    vaciar_celda(celda(root, "E4"))

    # 2. Plazo sin decimales.
    poner_formula(celda(root, "E10"), "ROUNDUP(C9/E9,0)")

    # 3. Encabezado de la columna de tarjetas.
    b14 = celda(root, "B14")
    b14.find(Q("v")).text = str(i_tarjeta)

    # 4. Números preimpresos.
    for r in range(PRIMERA_TARJETA, PRIMERA_TARJETA + TARJETAS):
        vaciar_celda(celda(root, "A%d" % r))
    for r in range(PRIMERA_CUOTA, ULTIMA_CUOTA + 1):
        vaciar_celda(celda(root, "A%d" % r))

    # Saldo dolarizado de cada tarjeta, explícito (deshace la fórmula compartida E18:E22).
    for r in range(PRIMERA_TARJETA, PRIMERA_TARJETA + TARJETAS):
        poner_formula(celda(root, "E%d" % r), "(C%d/$E$12)+D%d" % (r, r))

    # 5. Desplazar las filas debajo del detalle (35 en adelante) 5 filas.
    desde = ULTIMA_DETALLE_ORIGINAL + 1
    for r in sorted(filas, reverse=True):
        if r >= desde:
            fila = filas[r]
            fila.set("r", str(r + DESPLAZAMIENTO))
            for c in fila.findall(Q("c")):
                c.set("r", desplazar_ref(c.get("r"), DESPLAZAMIENTO))
                f = c.find(Q("f"))
                if f is not None and f.text:
                    f.text = desplazar_formula(f.text, desde, DESPLAZAMIENTO)

    # Filas nuevas 35..39 del detalle: clon de la 34 (oculta, mismo estilo).
    modelo = filas[ULTIMA_DETALLE_ORIGINAL]
    anterior = modelo
    for r in range(ULTIMA_DETALLE_ORIGINAL + 1, PRIMERA_DETALLE + TARJETAS):
        nueva = copy.deepcopy(modelo)
        nueva.set("r", str(r))
        for c in nueva.findall(Q("c")):
            c.set("r", re.sub(r"\d+$", str(r), c.get("r")))
        anterior.addnext(nueva)
        anterior = nueva

    # Detalle: número de orden y fórmulas correctas para las 10 tarjetas.
    for i in range(TARJETAS):
        r, origen = PRIMERA_DETALLE + i, PRIMERA_TARJETA + i
        a = celda(root, "A%d" % r)
        vaciar_celda(a)
        etree.SubElement(a, Q("v")).text = str(i + 1)
        poner_formula(celda(root, "C%d" % r), "C%d/$E$10" % origen)
        poner_formula(celda(root, "D%d" % r), "D%d/$E$10" % origen)
        poner_formula(celda(root, "E%d" % r), "(C%d/$E$12)+D%d" % (r, r))
    total = PRIMERA_DETALLE + TARJETAS
    for col in "CDE":
        c = celda(root, "%s%d" % (col, total))
        assert c.find(Q("f")).text == "SUM(%s30:%s34)" % (col, col), "total inesperado en %s%d" % (col, total)
        poner_formula(c, "SUM(%s%d:%s%d)" % (col, PRIMERA_DETALLE, col, total - 1))

    # Ningún valor en caché de fórmula: se recalcula al abrir.
    for f in root.iter(Q("f")):
        c = f.getparent()
        v = c.find(Q("v"))
        if v is not None:
            c.remove(v)
        c.attrib.pop("t", None)

    # Celdas combinadas, salto de página y dimensión.
    for m in root.find(Q("mergeCells")).findall(Q("mergeCell")):
        ini, fin = m.get("ref").split(":")
        if int(re.search(r"\d+$", ini).group()) >= desde:
            m.set("ref", "%s:%s" % (desplazar_ref(ini, DESPLAZAMIENTO), desplazar_ref(fin, DESPLAZAMIENTO)))
    for brk in root.find(Q("rowBreaks")).findall(Q("brk")):
        if int(brk.get("id")) >= desde:
            brk.set("id", str(int(brk.get("id")) + DESPLAZAMIENTO))
    dim = root.find(Q("dimension"))
    dim.set("ref", desplazar_formula(dim.get("ref"), desde, DESPLAZAMIENTO))
    return serialize(root)


def editar_workbook(data):
    root = parse(data)
    for dn in root.iter(Q("definedName")):
        if dn.get("name") == "_xlnm.Print_Area":
            dn.text = desplazar_formula(dn.text, ULTIMA_DETALLE_ORIGINAL + 1, DESPLAZAMIENTO)
    # Ruta local de quien guardó el archivo.
    for ac in root.findall("{http://schemas.openxmlformats.org/markup-compatibility/2006}AlternateContent"):
        if b"absPath" in etree.tostring(ac):
            root.remove(ac)
    calc = root.find(Q("calcPr"))
    calc.set("fullCalcOnLoad", "1")
    return serialize(root)


def editar_core(data):
    root = parse(data)
    for tag in ("{http://purl.org/dc/elements/1.1/}creator",
                "{http://schemas.openxmlformats.org/package/2006/metadata/core-properties}lastModifiedBy"):
        e = root.find(tag)
        if e is not None:
            e.text = ""
    return serialize(root)


def main(origen, destino, marcador):
    zin = zipfile.ZipFile(origen)
    partes = {i.filename: zin.read(i.filename) for i in zin.infolist()}
    orden = [i.filename for i in zin.infolist() if i.filename != "xl/calcChain.xml"]

    sst = parse(partes["xl/sharedStrings.xml"])
    sis = sst.findall(Q("si"))
    textos = ["".join(si.itertext()) for si in sis]
    i_tarjeta = textos.index("Numero de Tarjeta")
    i_roger = textos.index("Roger Moran")
    i_cuenta = textos.index("Numero de Cuenta")
    if marcador:
        i_pie = next(i for i, t in enumerate(textos) if CORREO in t)
        for t in sis[i_pie].iter(Q("t")):
            if t.text and CORREO in t.text:
                t.text = t.text.replace(CORREO, MARCADOR)

    hoja = parse(editar_hoja(partes[HOJA], i_tarjeta))
    # Purga de los textos que ya no usa ninguna celda (de mayor a menor índice).
    for borrado in sorted((i_roger, i_cuenta), reverse=True):
        for c in hoja.xpath("//m:c[@t='s']", namespaces=N):
            v = c.find(Q("v"))
            i = int(v.text)
            assert i != borrado, "un texto purgado sigue referenciado"
            if i > borrado:
                v.text = str(i - 1)
        sst.remove(sst.findall(Q("si"))[borrado])
    n = len(sst.findall(Q("si")))
    sst.set("uniqueCount", str(n))
    sst.set("count", str(len(hoja.xpath("//m:c[@t='s']", namespaces=N))))

    partes["xl/sharedStrings.xml"] = serialize(sst)
    partes[HOJA] = serialize(hoja)
    partes["xl/workbook.xml"] = editar_workbook(partes["xl/workbook.xml"])
    partes["docProps/core.xml"] = editar_core(partes["docProps/core.xml"])
    ct = partes["[Content_Types].xml"].decode("utf-8")
    partes["[Content_Types].xml"] = re.sub(r'<Override PartName="/xl/calcChain.xml"[^>]*/>', "", ct).encode("utf-8")
    rels = partes["xl/_rels/workbook.xml.rels"].decode("utf-8")
    partes["xl/_rels/workbook.xml.rels"] = re.sub(r'<Relationship [^>]*Target="calcChain.xml"/>', "", rels).encode("utf-8")
    assert "calcChain" not in partes["[Content_Types].xml"].decode() + partes["xl/_rels/workbook.xml.rels"].decode()

    with zipfile.ZipFile(destino, "w", zipfile.ZIP_DEFLATED) as zout:
        for nombre in orden:
            zi = zipfile.ZipInfo(nombre, date_time=(1980, 1, 1, 0, 0, 0))   # reproducible
            zi.compress_type = zipfile.ZIP_DEFLATED
            zout.writestr(zi, partes[nombre])


if __name__ == "__main__":
    args = [a for a in sys.argv[1:] if a != "--marcador-correo"]
    if len(args) != 2:
        raise SystemExit(__doc__)
    main(args[0], args[1], "--marcador-correo" in sys.argv)

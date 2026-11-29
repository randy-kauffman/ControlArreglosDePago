import os
import sys
import unittest

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import v07_a_prestamo as m  # noqa: E402


class Falso:
    def __init__(self, filas, patch=(204, {}, {})):
        self.filas, self.patch, self.llamadas = filas, patch, []

    def call(self, metodo, ruta, cuerpo=None, **kw):
        self.llamadas.append((metodo, ruta, cuerpo))
        if metodo == "GET":
            return 200, {"value": self.filas}, {}
        return self.patch


def fila(producto=None, prefijo=None):
    return {"sanic_carp_tbl_versionplantillaid": "id-1", "sanic_producto": producto, "sanic_prefijoarchivo": prefijo, "sanic_estado": 159460002}


class Migracion(unittest.TestCase):
    def test_sin_producto_la_migra_con_un_solo_patch(self):
        dv = Falso([fila()])
        self.assertEqual("actualizado", m.migrar(dv, False)[0])
        self.assertEqual([("PATCH", "sanic_carp_tbl_versionplantillas(id-1)", {"sanic_producto": m.PRESTAMO, "sanic_prefijoarchivo": m.PREFIJO})], dv.llamadas[1:])

    def test_solo_verificar_no_escribe(self):
        dv = Falso([fila()])
        self.assertEqual("difiere", m.migrar(dv, True)[0])
        self.assertEqual(1, len(dv.llamadas))

    def test_ya_migrada_es_ya_existia(self):
        self.assertEqual("ya_existia", m.migrar(Falso([fila(m.PRESTAMO, m.PREFIJO)]), False)[0])

    def test_dos_sin_producto_o_una_de_tarjeta_no_toca_nada(self):
        for filas in ([fila(), fila()], [fila(159460002)], [fila(), fila(m.PRESTAMO, m.PREFIJO)]):
            dv = Falso(filas)
            self.assertEqual("difiere", m.migrar(dv, False)[0])
            self.assertEqual(1, len(dv.llamadas))

    def test_sin_v07_es_difiere(self):
        self.assertEqual("difiere", m.migrar(Falso([]), False)[0])


if __name__ == "__main__":
    unittest.main()

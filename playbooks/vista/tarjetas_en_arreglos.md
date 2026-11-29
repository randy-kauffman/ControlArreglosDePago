# Playbook: vista · Tarjetas en arreglos

## 1. Identidad

```json
{
  "tipo_playbook": "vista",
  "version_skill": "0.3.0",
  "proyecto": "2026-003-control-arreglos-pago",
  "inventario": "12.13",
  "fase": 1,
  "entorno_url": "https://org36e60d9d.crm.dynamics.com/",
  "solucion": "sanic_carp_sol_controlarreglospago",
  "publisher": "Sistemas_Abiertos_Nicaragua",
  "prefijo": "sanic",
  "abrev": "carp",
  "prefijo_opciones": 15946,
  "idiomas": [
    1033,
    3082
  ]
}
```

De dónde sale cada dato: los mismos de las demás vistas. La vista es de 1.2.0, `diseno/09-arreglo-tarjetas.md` §7.

## 2. Qué se crea

```json
{
  "tipo": "vista",
  "nombre": "Tarjetas en arreglos",
  "tabla": "sanic_carp_tbl_tarjetaarreglo",
  "clase": "Publica",
  "descripcion": "Todas las tarjetas con su arreglo y el estado del arreglo. Sirve para encontrar un arreglo de tarjeta por cualquiera de sus tarjetas.",
  "pordefecto": true,
  "columnas": [
    {
      "nombre": "sanic_numerotarjeta",
      "ancho": 170
    },
    {
      "nombre": "sanic_arregloid",
      "ancho": 130
    },
    {
      "nombre": "statuscode",
      "ancho": 110,
      "enlace": "arr"
    },
    {
      "nombre": "sanic_clienteid",
      "ancho": 200,
      "enlace": "arr"
    },
    {
      "nombre": "sanic_saldodolarizado",
      "ancho": 130
    }
  ],
  "orden": [
    {
      "columna": "sanic_numerotarjeta",
      "sentido": "asc"
    }
  ],
  "filtro": {
    "tipo": "and",
    "condiciones": [],
    "enlaces": [
      {
        "tipo": "inner",
        "tabla": "sanic_carp_tbl_arreglo",
        "de": "sanic_carp_tbl_arregloid",
        "a": "sanic_arregloid",
        "alias": "arr"
      }
    ]
  }
}
```

El `fetchxml` y el `layoutxml` los genera `vista.py` desde las columnas, el orden y el filtro.

Es la vista por defecto de la tabla (`diseno/09` §7): se busca una tarjeta y se ve en qué arreglo está y en qué estado. El estado y el cliente salen del arreglo (enlace `arr`).

## 3. Precondiciones

| # | Qué tiene que cumplirse | Esperado |
|---|---|---|
| 1 | La solución existe, no es managed, su publisher coincide y cada idioma está provisionado | los de la sección 1 |
| 2 | La tabla existe y figura en la solución con `rootcomponentbehavior` 0 (la vista viaja dentro de ella) | `sanic_carp_tbl_tarjetaarreglo` |
| 3 | Cada columna del playbook existe en la tabla | las de la sección 2 |

Si alguna falla: estado `bloqueado`, no se crea nada.

## 4. Cómo se construye

Receta: `power-platform-construir`, vistas (`savedquery`). Herramienta del proyecto: `herramientas/construir/vista.py`.

```
python3 herramientas/construir/vista.py playbooks/vista/tarjetas_en_arreglos.md
```

## 5. Verificación

```
python3 herramientas/construir/vista.py playbooks/vista/tarjetas_en_arreglos.md --solo-verificar
```

| # | Comprobación | Esperado |
|---|---|---|
| 1 | `GET savedqueries` por `name` + `returnedtypecode` | una vista · `querytype` 0 · `isdefault` = false · la descripción de la sección 2 |
| 2 | `fetchxml` y `layoutxml` contra los que genera el playbook | iguales (se ignora el `savedqueryid` que la plataforma inyecta) |
| 3 | Pertenencia a la solución | la tabla figura en la solución con `rootcomponentbehavior` 0 |
| 4 | Segunda ejecución sin `--solo-verificar` | estado `ya_existia`, código de salida 0 |
| 5 | `GET <conjunto de entidades de la tabla>?savedQuery=<savedqueryid>` (solo lectura) | responde 200 sin error; con datos de humo, la cantidad de filas queda anotada en el informe del lote |

No existe `muestra_vista.py`: la comprobación independiente de este tipo es la del punto 5 y la relectura de `savedqueries`.

## 6. Si ya existe

Se hacen todas las comprobaciones de la sección 5. Si todas pasan: `ya_existia`. Si alguna no: `difiere`, con la diferencia exacta, sin tocar nada. `--completar` corrige `name`, `description`, `isdefault`, `fetchxml` y `layoutxml` y publica la tabla; el `querytype` no se corrige (conviene borrar la vista y rehacerla), y eso lo decide quien dirige la construcción.

## 7. Reversa

`DELETE savedqueries(<savedqueryid>)`. No lo usa ningún dato; las subgrillas y selectores que la nombren dejan de encontrarla.

## 8. Fuera de alcance

- La subgrilla del formulario de Arreglo y la app: playbooks `formulario/arreglo.md` y `app/controlarreglospago.md` (lote 4 de 1.2.0).

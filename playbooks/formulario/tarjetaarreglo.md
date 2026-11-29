# Playbook: formulario · FRM - CARP - Tarjeta del arreglo - Principal

## 1. Identidad

```json
{
  "tipo_playbook": "formulario",
  "version_skill": "0.3.0",
  "proyecto": "2026-003-control-arreglos-pago",
  "inventario": "12.26",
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

La tabla es de 1.2.0 (`diseno/09-arreglo-tarjetas.md` §4.1 y §7). `formulario.py` actualiza el Main que la tabla trae al crearse.

## 2. Qué se crea

```json
{
  "tipo": "formulario",
  "nombre": "FRM - CARP - Tarjeta del arreglo - Principal",
  "tabla": "sanic_carp_tbl_tarjetaarreglo",
  "descripcion": "Formulario principal de la tarjeta de un arreglo de tarjeta: número y saldos. El orden, el código y el saldo dolarizado los calcula el sistema.",
  "solo_lectura": false,
  "pestana": {
    "1033": "General",
    "3082": "General"
  },
  "encabezado": [],
  "secciones": [
    {
      "titulo": {
        "1033": "Tarjeta",
        "3082": "Tarjeta"
      },
      "campos": [
        {
          "nombre": "sanic_arregloid",
          "solo_lectura": true
        },
        {
          "nombre": "sanic_numerotarjeta",
          "solo_lectura": false
        },
        {
          "nombre": "sanic_saldocordobas",
          "solo_lectura": false
        },
        {
          "nombre": "sanic_saldodolares",
          "solo_lectura": false
        },
        {
          "nombre": "sanic_saldodolarizado",
          "solo_lectura": true
        },
        {
          "nombre": "sanic_orden",
          "solo_lectura": true
        }
      ]
    }
  ],
  "bibliotecas": [],
  "eventos": []
}
```

`sanic_nombre` (primaria calculada por el plugin y "requerida") no va en el formulario: la validación de requerido de la interfaz solo mira lo que está en el formulario (`diseno/07` §4.1). El arreglo va de solo lectura: lo carga la subgrilla al crear la tarjeta y no cambia (`CARP-TAR-006`).

## 3. Precondiciones

| # | Qué tiene que existir | Cómo se comprueba |
|---|---|---|
| 1 | La tabla y las 7 columnas, con etiqueta en 1033 y 3082 | `GET EntityDefinitions(LogicalName='sanic_carp_tbl_tarjetaarreglo')/Attributes` |
| 2 | La tabla figura en la solución con `rootcomponentbehavior` 0 | `GET solutioncomponents` |
| 3 | El web resource `sanic_carp_wr_js_comandos` existe y es JavaScript | `GET webresourceset?...` |

## 4. Cómo se construye

```
python3 herramientas/construir/formulario.py playbooks/formulario/tarjetaarreglo.md
```

## 5. Verificación

```
python3 herramientas/construir/formulario.py playbooks/formulario/tarjetaarreglo.md --solo-verificar
```

| # | Comprobación | Esperado |
|---|---|---|
| 1 | `GET systemforms?$filter=objecttypecode eq 'sanic_carp_tbl_tarjetaarreglo' and type eq 2` | un solo Main · `name` y `description` los de la sección 2 · activo · no managed |
| 2 | `formxml` | igual al generado, etiquetas en los dos idiomas |
| 3 | Estructura | 1 pestaña, 1 sección, 6 campos, 0 subgrillas, 0 en el encabezado, sin bibliotecas ni manejadores |
| 4 | Pertenencia | la tabla figura en la solución con `rootcomponentbehavior` 0 |
| 5 | Segunda ejecución | `ya_existia` |

## 6. Si ya existe

Mismas comprobaciones que la sección 5. Si pasan: `ya_existia`; si no: `difiere` (corrige con `PATCH` y publica).

## 7. Reversa

Se restituye el `formxml` anterior desde la solución exportada. Reversible mientras no llegue a Test o Prod.

## 8. Fuera de alcance

- Formulario de creación rápida: no se hace (decisión del lote 4 de 1.2.0). Exige `IsQuickCreateEnabled` en la tabla, y el "Nuevo" de la subgrilla del arreglo abre este formulario con el arreglo ya cargado.
- Reglas (solo en un TC editable, tope de 10, número único): `TarjetaArregloStep`, `diseno/03` §2.12.

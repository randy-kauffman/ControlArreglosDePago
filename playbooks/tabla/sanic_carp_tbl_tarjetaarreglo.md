# Playbook: tabla · sanic_carp_tbl_tarjetaarreglo

## 1. Identidad

```json
{
  "tipo_playbook": "tabla",
  "version_skill": "0.2.0",
  "proyecto": "2026-003-control-arreglos-pago",
  "inventario": "3.9",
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

De dónde sale cada dato: `diseno/01-convenciones.md` §0 (publisher, prefijo, abreviatura, solución e idiomas), los mismos de las demás tablas. El componente está definido en `diseno/09-arreglo-tarjetas.md` §4.1 (versión 1.2.0, 2026-11-28). El número de inventario sigue el orden de construcción: 3 tablas; la 3.9 es la primera tabla nueva después de `email` (3.8).

Advertencias: el idioma base del entorno de desarrollo es 1033. Las etiquetas son las mismas, en español y sin tildes (BP-PP-197), en los dos idiomas. La descripción va en prosa con tildes: no es un nombre visible.

## 2. Qué se crea

```json
{
  "tipo": "tabla",
  "nombre": "sanic_carp_tbl_tarjetaarreglo",
  "displayname": {
    "1033": "Tarjeta del arreglo",
    "3082": "Tarjeta del arreglo"
  },
  "displayname_plural": {
    "1033": "Tarjetas del arreglo",
    "3082": "Tarjetas del arreglo"
  },
  "descripcion": "Tarjeta de crédito incluida en un arreglo de pagos de tarjeta, con sus saldos. Una fila por tarjeta, hasta 10 por arreglo.",
  "propiedad": "usuario",
  "notas": false,
  "actividades": false,
  "auditoria": true,
  "motivos_estado": null,
  "primaria": {
    "nombre": "sanic_nombre",
    "displayname": {
      "1033": "Codigo",
      "3082": "Codigo"
    },
    "descripcion": "Código de la tarjeta en el arreglo: el código interno del arreglo y el orden de la tarjeta. Lo calcula el plugin.",
    "largo": 30,
    "requerida": true,
    "autonumerico": ""
  },
  "columnas": [
    {
      "nombre": "sanic_orden",
      "displayname": {
        "1033": "Orden",
        "3082": "Orden"
      },
      "descripcion": "Posición de la tarjeta en el formato, de 1 a 10. La asigna el sistema al crear la tarjeta y la corre al borrar otra.",
      "tipo": "entero",
      "minimo": 1,
      "maximo": 10,
      "requerida": true,
      "protegida": false,
      "auditoria": false
    },
    {
      "nombre": "sanic_numerotarjeta",
      "displayname": {
        "1033": "Numero de tarjeta",
        "3082": "Numero de tarjeta"
      },
      "descripcion": "Número de la tarjeta, en claro, normalizado como el número de producto del arreglo. Se busca con quick find. Su tratamiento queda pendiente de Cumplimiento.",
      "tipo": "texto",
      "largo": 30,
      "requerida": true,
      "protegida": false,
      "auditoria": false
    },
    {
      "nombre": "sanic_saldocordobas",
      "displayname": {
        "1033": "Saldo en cordobas",
        "3082": "Saldo en cordobas"
      },
      "descripcion": "Saldo de la tarjeta en córdobas. Puede ser 0, pero no junto con el saldo en dólares.",
      "tipo": "decimal",
      "precision": 2,
      "minimo": 0,
      "maximo": 999999999.99,
      "requerida": true,
      "protegida": false,
      "auditoria": false
    },
    {
      "nombre": "sanic_saldodolares",
      "displayname": {
        "1033": "Saldo en dolares",
        "3082": "Saldo en dolares"
      },
      "descripcion": "Saldo de la tarjeta en dólares. Puede ser 0, pero no junto con el saldo en córdobas.",
      "tipo": "decimal",
      "precision": 2,
      "minimo": 0,
      "maximo": 999999999.99,
      "requerida": true,
      "protegida": false,
      "auditoria": false
    },
    {
      "nombre": "sanic_saldodolarizado",
      "displayname": {
        "1033": "Saldo dolarizado",
        "3082": "Saldo dolarizado"
      },
      "descripcion": "Saldo total de la tarjeta en dólares: córdobas entre el tipo de cambio del arreglo más dólares, redondeado a 2 decimales. Lo calcula el plugin.",
      "tipo": "decimal",
      "precision": 2,
      "minimo": 0,
      "maximo": 999999999.99,
      "requerida": false,
      "protegida": false,
      "auditoria": false
    }
  ]
}
```

### Conteo de columnas

`diseno/09` §4.1 lista 6 columnas propias que no son lookup, la primaria incluida, y 1 lookup. Este playbook declara **6**: la primaria más 5 en `columnas[]`. El lookup `sanic_arregloid` nace con su relación (`playbooks/relacion/sanic_carp_arreglo_tarjetaarreglo.md`).

### Viene del diseño (no lo decide este playbook)

- Nombre lógico de la tabla y de cada columna, tipo, rango, requerida: `09` §4.1.
- Auditoría de la tabla = `true`, con el mismo criterio que el arreglo: los saldos y el número no se auditan (P-15, D-20). La primaria hereda `true`.
- Propiedad `usuario` (DD-01), `notas` y `actividades` en `false`, como Cuota.
- Primaria `sanic_nombre`, texto de 30, requerida, sin autonumérico: la calcula el plugin (`<primaria del arreglo>-T<NN>`).
- Sin clave alterna: la unicidad de la tarjeta depende del estado del arreglo y la valida un plugin (`09` §4.1 y §5.2).

### Decisiones que este playbook toma

| # | Qué | Decisión | Motivo |
|---|---|---|---|
| 1 | Rango de `sanic_saldodolarizado` | 0 a 999999999.99, el de los demás montos (P-04) | `09` §4.1 no trae rango. La suma de los dolarizados es `sanic_saldoinicial` del arreglo, que tiene ese tope: el plugin rechaza lo que no entra (lote 3) |
| 2 | Requerida de `sanic_saldodolarizado` | No | Es solo-sistema y la escribe el post-operation del plugin (`09` §5.2 punto 4) |
| 3 | Orden de `columnas[]` | El de `09` §4.1, sin la primaria | El formato pide «el orden en que se quieren ver» |

## 3. Precondiciones

Las de la receta (`power-platform-construir`, `references/modelo-datos/patrones.md` §2.2), con estos valores esperados:

| # | Qué tiene que cumplirse | Esperado |
|---|---|---|
| 1 | La solución existe, no es administrada, y su publisher coincide en unique name, prefijo y prefijo de opciones | los de la sección 1 |
| 2 | Cada idioma de `idiomas` está provisionado, la lista incluye 1033 y el idioma base del entorno está en ella | `[1033, 3082]` |
| 3 | Choices globales que usa la tabla | ninguno: ninguna columna es `choice` |
| 4 | Nombres lógicos con el patrón del proyecto, en minúscula y de 95 caracteres o menos; nombres visibles sin tildes ni ñ (BP-PP-197) | tabla `sanic_carp_tbl_tarjetaarreglo`; columnas `sanic_<nombre>`; los de la sección 2 |
| 5 | La tabla no existe todavía (si existe, se aplica la sección 6) | `GET EntityDefinitions(LogicalName='sanic_carp_tbl_tarjetaarreglo')` devuelve 404 |

Si alguna falla: estado `bloqueado`, no se crea nada.

## 4. Cómo se construye

Receta: `power-platform-construir`, `references/modelo-datos/patrones.md` §2.2 "Tabla con sus columnas", con el contrato de `references/herramientas/patrones.md`.

```
python3 herramientas/construir/tabla.py playbooks/tabla/sanic_carp_tbl_tarjetaarreglo.md
```

La herramienta crea la tabla, la primaria y las columnas propias en un solo POST; reenvía la definición de la primaria (largo y requerida) y publica.

## 5. Verificación

```
python3 herramientas/construir/tabla.py playbooks/tabla/sanic_carp_tbl_tarjetaarreglo.md --solo-verificar
python3 herramientas/construir/muestra_tabla.py playbooks/tabla/sanic_carp_tbl_tarjetaarreglo.md --guardar
```

| # | Comprobación | Esperado |
|---|---|---|
| 1 | `GET EntityDefinitions(LogicalName='sanic_carp_tbl_tarjetaarreglo')` | 200 · `OwnershipType = UserOwned` · `HasNotes = false` · `HasActivities = false` · `IsAuditEnabled = true` · `IsManaged = false` · `IsCustomEntity = true` · `PrimaryNameAttribute = sanic_nombre` |
| 2 | Nombre, plural y descripción de la tabla | «Tarjeta del arreglo» y «Tarjetas del arreglo», en 1033 y 3082; descripción como en la sección 2 |
| 3 | Cada columna, con la tabla de abajo | las 6 filas de la tabla de abajo |
| 4 | Ninguna columna propia de más, salvo lookups | solo las 6 de abajo; lookup que nace con su relación: `sanic_arregloid` |
| 5 | Pertenece a la solución de la sección 1 | exactamente una fila en `solutioncomponents` |
| 6 | Segunda ejecución de `tabla.py` sin `--solo-verificar` | `ya_existia`, código de salida 0, no cambia nada |
| 7 | Motivos de estado (`motivos_estado = null`) | `statecode` 0 y 1; `statuscode` 1 (estado 0) y 2 (estado 1) |

| # | Nombre lógico | Nombre visible | Tipo en la plataforma y lo propio | Requerida | Protegida | Auditada |
|---|---|---|---|---|---|---|
| 0 | `sanic_nombre` | Codigo | StringType · MaxLength 30 · `IsPrimaryName = true` | Sí | No | Sí |
| 1 | `sanic_orden` | Orden | IntegerType · MinValue 1 · MaxValue 10 | Sí | No | No |
| 2 | `sanic_numerotarjeta` | Numero de tarjeta | StringType · MaxLength 30 | Sí | No | No |
| 3 | `sanic_saldocordobas` | Saldo en cordobas | DecimalType · Precision 2 · 0 a 999999999.99 | Sí | No | No |
| 4 | `sanic_saldodolares` | Saldo en dolares | DecimalType · Precision 2 · 0 a 999999999.99 | Sí | No | No |
| 5 | `sanic_saldodolarizado` | Saldo dolarizado | DecimalType · Precision 2 · 0 a 999999999.99 | No | No | No |

## 6. Si ya existe

Se hacen todas las comprobaciones de la sección 5. Si todas pasan: `ya_existia`. Si alguna no: `difiere`, con la diferencia exacta, **sin tocar nada** (ni columnas, ni nombres visibles, ni la primaria).

## 7. Reversa

`DELETE EntityDefinitions(LogicalName='sanic_carp_tbl_tarjetaarreglo')`, posible solo mientras la tabla esté vacía y nada dependa de ella (relación, vistas, formularios, steps). **Irreversible desde que se crea**: el nombre lógico de la tabla y de cada columna, el tipo de propiedad (`usuario`), el tipo de cada columna y el conjunto de estados. Se puede cambiar después: nombres visibles, descripciones, requerida, auditoría y ampliar un largo.

## 8. Fuera de alcance

- Lookup `sanic_arregloid` (parental, requerido, Cascade All): nace con `playbooks/relacion/sanic_carp_arreglo_tarjetaarreglo.md`. Es la única relación parental de la tabla.
- Plugins (lote 3 de 1.2.0): calculan la primaria, el orden y el dolarizado; validan tope de 10, unicidad y estado del arreglo; recalculan totales, plazo y calendario del arreglo (`09` §5.2).
- Formulario rápido, subgrilla, vista "Tarjetas en arreglos", roles (lote 4, `09` §7).

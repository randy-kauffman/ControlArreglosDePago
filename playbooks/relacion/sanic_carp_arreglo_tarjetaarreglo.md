# Playbook: relación · sanic_carp_arreglo_tarjetaarreglo

## 1. Identidad

```json
{
  "tipo_playbook": "relacion",
  "version_skill": "0.2.0",
  "proyecto": "2026-003-control-arreglos-pago",
  "inventario": "4.20",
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

De dónde sale cada dato: `diseno/01-convenciones.md` §0 (publisher, prefijo, abreviatura, solución e idiomas), verificados contra Dev el 2026-10-09: el publisher `Sistemas_Abiertos_Nicaragua` tiene prefijo `sanic` y prefijo de opciones `15946`, la solución existe sin administrar y `RetrieveProvisionedLanguages` devuelve `[1033, 3082]`. La relación está definida en `diseno/09-arreglo-tarjetas.md` §4.1 (versión 1.2.0, 2026-11-28): `sanic_arregloid` requerido, parental, Cascade All, igual que REL-05 de Cuota. El número de inventario sigue el orden de construcción: 1 solución, 2 choices globales, 3 tablas, 4 relaciones.

Advertencias: el idioma base del entorno de desarrollo es 1033. Los nombres visibles van en español y sin tildes ni ñ (BP-PP-197), con el mismo texto en los dos idiomas. La descripción es prosa y lleva ortografía completa. Existe otro publisher con el prefijo `sanic` ("Sanic Corp", unique name `sanic`): el playbook fija el publisher por su unique name.

## 2. Qué se crea

```json
{
  "tipo": "relacion",
  "nombre": "sanic_carp_arreglo_tarjetaarreglo",
  "tabla_padre": "sanic_carp_tbl_arreglo",
  "tabla_hija": "sanic_carp_tbl_tarjetaarreglo",
  "comportamiento": "parental",
  "lookup": {
    "nombre": "sanic_arregloid",
    "displayname": {
      "1033": "Arreglo",
      "3082": "Arreglo"
    },
    "descripcion": "Arreglo de tarjeta al que pertenece la tarjeta. Las tarjetas se borran con su arreglo.",
    "requerida": true,
    "auditoria": false
  }
}
```

Es una relación parental: asignar, compartir, reasignar y borrar el padre se propagan a los hijos (el borrado en cascada es lo que purga las hijas con su padre). Crea la columna lookup `sanic_arregloid` en `sanic_carp_tbl_tarjetaarreglo`.

Decisiones que este playbook toma y el diseño no traía, o aclara:

| Decisión | Valor | Por qué |
|---|---|---|
| Descripción del lookup | «Arreglo de tarjeta al que pertenece la tarjeta. Las tarjetas se borran con su arreglo.» | El diccionario trae el nombre lógico, el nombre visible, requerida y auditoría de cada lookup, pero no su descripción. La redacta el playbook a partir de la función del lookup en el diseño; es prosa, con ortografía completa |
| Nombre visible en los dos idiomas | `{"1033": "Arreglo", "3082": "Arreglo"}` | Mismo nombre que el lookup de Cuota (REL-05); `01-convenciones.md` §0 pide el mismo texto en español en 1033 y 3082, sin tildes ni ñ (BP-PP-197) |

Viene del diseño, no lo decide este playbook:

- Padre e hija: `09` §4.1. El nombre de la relación sigue el patrón de REL-05 (`sanic_carp_<padre>_<hija>`).
- Nombre lógico del lookup: `sanic_arregloid`, de `09` §4.1.
- Comportamiento `parental` (Cascade All): `09` §4.1. Se purga con el arreglo.
- Requerida = sí (`09` §4.1). El lookup de una relación parental es requerido.
- Auditoría del lookup = no: la tarjeta nunca cambia de arreglo, igual que la cuota.
- Es la única relación parental de `sanic_carp_tbl_tarjetaarreglo`: una tabla hija admite una sola relación con cascadas.

## 3. Precondiciones

Las de la receta (`power-platform-construir`, `references/modelo-datos/patrones.md` §2.3), con estos valores esperados:

| # | Qué tiene que cumplirse | Esperado |
|---|---|---|
| 1 | La solución existe, no es administrada, y su publisher coincide en unique name, prefijo y prefijo de opciones | los de la sección 1 |
| 2 | Cada idioma de `idiomas` está provisionado, y la lista incluye 1033 | `[1033, 3082]` |
| 3 | Las dos tablas existen y la hija es una tabla de la solución | `sanic_carp_tbl_arreglo` (inventario 3.3, construida) y `sanic_carp_tbl_tarjetaarreglo` (inventario 3.9, playbook `playbooks/tabla/sanic_carp_tbl_tarjetaarreglo.md`) |

Si alguna falla: estado `bloqueado`, no se crea nada.

## 4. Cómo se construye

Receta: `power-platform-construir`, `references/modelo-datos/patrones.md` §2.3 "Relación 1:N con su lookup". Herramienta del proyecto: `herramientas/construir/relacion.py`.

```
python3 herramientas/construir/relacion.py playbooks/relacion/sanic_carp_arreglo_tarjetaarreglo.md
```

## 5. Verificación

```
python3 herramientas/construir/relacion.py playbooks/relacion/sanic_carp_arreglo_tarjetaarreglo.md --solo-verificar
```

| # | Comprobación | Esperado |
|---|---|---|
| 1 | `GET RelationshipDefinitions(SchemaName='sanic_carp_arreglo_tarjetaarreglo')/Microsoft.Dynamics.CRM.OneToManyRelationshipMetadata` | 200 · `ReferencedEntity = sanic_carp_tbl_arreglo` · `ReferencedAttribute` = la clave primaria de `sanic_carp_tbl_arreglo` · `ReferencingEntity = sanic_carp_tbl_tarjetaarreglo` · `ReferencingAttribute = sanic_arregloid` · `IsCustomRelationship = true` · `IsManaged = false` · `IsHierarchical = false` |
| 2 | Cascadas del comportamiento `parental` | `Assign = Cascade` · `Delete = Cascade` · `Merge = NoCascade` · `Reparent = Cascade` · `Share = Cascade` · `Unshare = Cascade` · `RollupView = NoCascade` |
| 3 | El lookup `sanic_arregloid` | tipo lookup · `Targets = [sanic_carp_tbl_arreglo]` · requerida = sí · auditoría = no · sin seguridad de columna · nombre visible «Arreglo» en 1033 y en 3082 · descripción de la sección 2; ninguna etiqueta en otro idioma |
| 4 | Pertenencia a la solución | la de la tabla hija: `sanic_carp_tbl_tarjetaarreglo` está una vez en la solución de la sección 1, con todos sus subcomponentes (`rootcomponentbehavior = 0`); una relación no es un componente propio |
| 5 | Segunda ejecución sin `--solo-verificar` | estado `ya_existia`, código de salida 0, no cambia nada |
| 6 | La tabla hija sigue coincidiendo con su propio playbook | `python3 herramientas/construir/tabla.py playbooks/tabla/sanic_carp_tbl_tarjetaarreglo.md --solo-verificar` da `ya_existia`: un lookup no la hace diferir |
| 7 | Muestra real: `python3 herramientas/construir/muestra_relacion.py playbooks/relacion/sanic_carp_arreglo_tarjetaarreglo.md --guardar` (exporta la solución y compara contra `customizations.xml`) | `OK`, y el XML queda en `playbooks/relacion/muestras/` |

## 6. Si ya existe

Se hacen todas las comprobaciones de la sección 5. Si todas pasan: `ya_existia`. Si alguna no: `difiere`, con la diferencia exacta, **sin tocar nada**.

## 7. Reversa

`DELETE RelationshipDefinitions(SchemaName='sanic_carp_arreglo_tarjetaarreglo')`. **Borra también la columna lookup `sanic_arregloid` de `sanic_carp_tbl_tarjetaarreglo` y sus datos**, y no es posible mientras el lookup esté en un formulario o en una vista. **Irreversible desde que se crea**: el nombre de la relación y el nombre lógico del lookup. El comportamiento de cascada, el requerida y la auditoría se pueden cambiar después.

## 8. Fuera de alcance

- Claves alternativas: ninguna usa este lookup (K-01 a K-03 usan solo texto, choice y entero; inventario 5.1 a 5.3, `02` §7).
- Lo que el borrado en cascada arrastra: al borrar un `Arreglo` se borran sus `Tarjeta del arreglo`. La purga por retención (BulkDelete) y su orden son del rol de purga (inventario 6.5), no de este playbook.
- Quién y cuándo puede crear, cambiar o borrar tarjetas (solo en un arreglo TC en Borrador sin congelar): plugins del lote 3 (`09` §5.2).
- Vistas, formularios y seguridad de registro que muestran este lookup: inventario 12 y 6.

# 09. Arreglo de tarjetas de crédito con varias tarjetas

Proyecto: 2026-003-control-arreglos-pago · Cambio pedido por negocio · Estado: **diseño decidido, 2026-11-28**. Dirección decidida por el usuario: **opción A, tabla hija de tarjetas**. Las preguntas de la sección 9 quedaron cerradas el mismo día.

Fuente: `material/Formulario de Arreglos de Pagos TC.xlsx` (hoja `ARP ESPECIAL`). Ese archivo **no se versiona**: trae el nombre de un oficial real y el correo real del área, y el repositorio es público.

## 1. Qué pide negocio

Hasta hoy, un arreglo de **Tarjeta** se registra con un solo número y se imprime con el formato de préstamos (F-NIC-0000052, v07). Negocio pide dos cosas:

1. **Dos formatos.** El de préstamos queda como está. Las tarjetas usan el formato "Arreglo de Pagos Administrativo".
2. **Varias tarjetas en un solo arreglo**, hasta 10. Cada tarjeta trae su saldo en córdobas y en dólares. El arreglo se paga en dólares con una cuota mensual única.

Los préstamos no cambian: un número, una moneda, la v07 y las mismas reglas.

## 2. El formato TC

| Bloque | Celdas | Contenido |
|---|---|---|
| Encabezado | B4:E6 | Fecha de elaboración, oficial, nombre, cédula, correo, celular |
| Condiciones | B8:E13 | Tipo (Temporal o Cancelación), **congelamiento de cargos e intereses (SI/NO)**, monto total adeudado en US$, cuota mensual en US$, **día de pago**, plazo en meses, fecha del primer pago, fecha del último pago, **tipo de cambio**, cuenta donde se aplican los pagos (E13) |
| Saldos por tarjeta | filas 15 a 24, totales en la 25 | Número de tarjeta, saldo en C$, saldo en US$, saldo dolarizado |
| Nota y comentarios | B26, C27:E27 | "Todas las tarjetas quedarán canceladas…" (texto fijo) y comentarios |
| Detalle de pagos | filas 28 a 35, **ocultas** en el archivo de negocio (pasan a 28 a 40) | Cuota por tarjeta en C$, en US$ y total en US$. No se imprime |
| Cláusula y firma | B39:E51, B53 (en la v01: B44:E56, B58) | Texto legal de TC. **Solo firma el cliente** |
| Calendario | filas 57 a 104, total en la 105 (en la v01: 62 a 109, total en la 110) | 48 cuotas: fecha, monto en US$, fecha de pago, monto pagado |

### 2.1 Correcciones de la plantilla (autorizadas por el usuario el 2026-11-28)

1. El detalle de pagos (oculto) pasa de 5 filas a **10**, una por tarjeta, alineado con los saldos. **Sigue oculto** (D-48).
2. Se corrigen las fórmulas de las filas 33 y 34, que tomaban las tarjetas 9 y 10 (`C23`, `C24`, `D23`, `D24`) en lugar de la 4 y la 5. No se imprimen, pero quedan correctas si negocio muestra el bloque.
3. El plazo (E10) pasa a `=ROUNDUP(C9/E9,0)` (D-47).
3b. **Las celdas mapeadas las escribe el generador como valor**: plazo, saldos dolarizados y totales. Es el mismo criterio de la v07 (D-16): las fórmulas quedan para quien llene el formato a mano, y lo que firma el cliente es lo mismo que guarda el sistema.
3c. Los números preimpresos de tarjeta (A15:A24) y de cuota (A57:A104) se vacían: el generador los escribe solo en las filas que existen, como en la v07.
4. El encabezado B14 dice "Numero de Tarjeta", no "Numero de Cuenta".
5. Fuera de la plantilla quedan el nombre del oficial (E4, que se mapea) y `=TODAY()` (C4, que pasa a ser la fecha de formalización almacenada).
6. El pie (A107, en la v01 A112) conserva el contacto del área en el archivo que se carga al entorno. La copia que entra al repo lleva un marcador en lugar del correo.
7. Sin metadatos de personas: autor, última modificación y ruta local del archivo (observación 7 de la v07).

La plantilla la genera `spikes/plantilla/tools/crear_tc_v01.py` editando el XML del paquete, como la v07. Copia del repo (con marcador): `spikes/plantilla/ARP-TC_v01_borrador.xlsx`, SHA-256 `7228327f6e194fa2ec796a6d3bab4c45f3ec135512da698742db01d078bc8dd9`. Copia para el entorno (con el correo real, no versionada): `material/ARP-TC_v01_entorno.xlsx`, SHA-256 `d67cef49adcc7f9bf6e75699404b64657db53b0cecc8220716e36fb4e13169ba`. Comparadas en PDF (LibreOffice) con el original: mismas dos páginas, mismo salto, solo cambian las celdas de esta lista.

## 3. Decisiones (2026-11-28, decididas por el usuario)

| ID | Decisión |
|---|---|
| D-44 | Opción A: las tarjetas de un arreglo viven en una tabla hija, **de 1 a 10 por arreglo**. Solo un arreglo de producto Tarjeta tiene tarjetas; uno de Préstamo no. |
| D-45 | **Congelamiento de cargos e intereses**: un indicador sí/no del arreglo TC que dice si los cargos y los intereses se congelan. En la app se llama **"Congela cargos e intereses"**, no "Congelamiento", para no confundirlo con el congelamiento del formato (`sanic_fechacongelamiento`). |
| D-46 | **Calendario TC**: la primera cuota vence en la **fecha del primer pago**. Las siguientes vencen el **día de pago** de cada mes siguiente; si el mes no tiene ese día, el último día del mes. La segunda cuota vence **siempre en el mes siguiente** al del primer pago, aunque el día de pago de ese mismo mes todavía no haya llegado. Ejemplos: día 5 y primer pago el 10 de marzo dan 10/03, 05/04, 05/05…; día 5 y primer pago el 3 de marzo dan 03/03, 05/04, 05/05… (confirmado por el usuario, 9.3) |
| D-47 | **Plazo TC calculado**: plazo = total adeudado en US$ ÷ cuota mensual, **redondeado siempre hacia arriba**. Nadie lo digita. La última cuota se achica al saldo que queda (misma regla R-04 que en préstamos). |
| D-48 | **El detalle de pagos por tarjeta queda oculto, como en el formato de negocio** (decidido por el usuario el 2026-11-28, al encontrarse que las filas 28 a 35 están ocultas). No se calcula, no se guarda y no se mapea. Si negocio lo muestra más adelante, se agregan las columnas de cuota por tarjeta (saldo ÷ plazo en cada moneda) sin migrar datos. |
| D-49 | **Sin abono en TC**: el cliente paga a una cuenta fija y los oficiales ARP hacen la parte contable por detrás. Saldo inicial = total adeudado en US$, monto abonado = 0, saldo remanente = total. El seguimiento del pago (fecha y monto por cuota) es igual que en préstamos. |
| D-50 | **Tipo de cambio digitado por el oficial**, propio de cada arreglo. Lo bloquea el congelamiento como cualquier dato del acuerdo. |
| D-51 | **Una tarjeta, un solo arreglo Vigente a la vez.** D-43 baja de "número del arreglo" a "número de cada tarjeta". El número único entre productos también: una tarjeta no puede figurar como préstamo. |
| D-52 | **Capacidad del calendario TC: 48 cuotas** (la de la versión de plantilla TC). Préstamos sigue en 60. |
| D-53 | **Plantilla Vigente por producto**: hay una Vigente de Préstamo y una de Tarjeta a la vez. Publicar una versión pasa a Histórica la anterior **del mismo producto**. |
| D-54 | **Sin número de arreglo en TC** (opción B de 9.1): un arreglo TC no lleva consecutivo, ni número provisional, ni número de producto propio. La unicidad que importa (una tarjeta, un solo Vigente) la da D-51. |
| D-55 | **El código del formulario no lo pone el sistema** (9.2): los formatos son paramétricos y el código, si negocio lo agrega, viaja en la plantilla. El prefijo del nombre del archivo generado pasa a ser un dato de la versión de plantilla (`sanic_prefijoarchivo`): la v07 queda con `F-NIC-0000052`, la de TC vacío. |
| D-56 | **Redondeo por tarjeta** (9.4): cada valor de una tarjeta se redondea a 2 decimales y los totales suman los redondeados. Se acepta un centavo de diferencia frente a un cálculo sin redondear. |

## 4. Modelo de datos

### 4.1 Tabla nueva `sanic_carp_tbl_tarjetaarreglo`

| Dato | Valor |
|---|---|
| Display name | `Tarjeta del arreglo` / `Tarjetas del arreglo` |
| Propiedad | usuario o equipo (DD-01); hereda el propietario del arreglo |
| Auditoría | Sí, por columna, con el mismo criterio que el arreglo: los saldos y el número no se auditan (P-15, D-20) |
| Primaria | `sanic_nombre`, calculada por plugin: `<primaria del arreglo>-T<NN>` (`ARR-001090-T03`), solo-sistema |
| Relación | `sanic_arregloid` requerido, parental, Cascade All. Se purga con el arreglo |

| Nombre lógico | Display name | Tipo | Req | Sis | Descripción |
|---|---|---|---|---|---|
| `sanic_orden` | Orden | entero [1..10] | Sí | Sí | Posición en el formato. La asigna el sistema al crear: la primera libre |
| `sanic_numerotarjeta` | Numero de tarjeta | texto T(30), normalizado como `sanic_numeroproducto` (P-06) | Sí | No | En claro, como el número de producto (D-29, R-09). Quick find de la tabla |
| `sanic_saldocordobas` | Saldo en cordobas | decimal(2) [0..999999999.99] | Sí | No | Puede ser 0 |
| `sanic_saldodolares` | Saldo en dolares | decimal(2) [0..999999999.99] | Sí | No | Puede ser 0. Una tarjeta con los dos saldos en 0 se rechaza |
| `sanic_saldodolarizado` | Saldo dolarizado | decimal(2) | No | Sí | `round(C$ ÷ TC + US$, 2)` |

Sin clave alterna: la unicidad de la tarjeta depende del estado del arreglo, y eso lo valida un plugin (sección 5.3).

### 4.2 Columnas nuevas del arreglo

| Nombre lógico | Display name | Tipo | Req | Sis | Descripción |
|---|---|---|---|---|---|
| `sanic_tipocambio` | Tipo de cambio | decimal(4) [0.0001..9999.9999] | Solo TC (plugin) | No | C$ por US$. Dato del acuerdo |
| `sanic_congelacargos` | Congela cargos e intereses | sí/no; defecto No | Solo TC | No | D-45 |
| `sanic_diapago` | Dia de pago | entero [1..31] | Solo TC (plugin) | No | D-46 |
| `sanic_totalcordobas` | Total saldos en cordobas | decimal(2) | No | Sí | Suma de las tarjetas |
| `sanic_totaldolares` | Total saldos en dolares | decimal(2) | No | Sí | Suma de las tarjetas |

### 4.3 Columnas que cambian de sentido en un arreglo TC

| Columna | En Préstamo | En Tarjeta |
|---|---|---|
| `sanic_numeroproducto` | Lo digita el oficial | **Vacío** (D-54). Los números viven en las tarjetas y se buscan con la vista "Tarjetas en arreglos" |
| `sanic_numeroarreglo`, `sanic_numeroprovisional` | Consecutivo por crédito (D-09) | **Vacíos** (D-54). Formalizar no calcula `max+1` y no compara el provisional. K-02 no aplica: con el número vacío la plataforma no exige unicidad |
| `sanic_moneda` | Córdobas o dólares | **Dólares**, fijo |
| `sanic_saldoinicial` | Lo digita el oficial | **Solo-sistema**: suma de los saldos dolarizados (D-49). Se imprime como "monto total adeudado en US$" |
| `sanic_montoabonado` | Lo digita el oficial | **0**, solo-sistema |
| `sanic_plazo` | Lo digita el oficial | **Solo-sistema**, D-47 |
| `sanic_fechainicio` | Primera cuota | "Fecha del primer pago" |
| `sanic_fechafin` | Última cuota | "Fecha del último pago" |
| `sanic_cuentadebitar` | Cuenta a debitar | Cuenta donde el cliente aplica los pagos (E13) |

"Solo-sistema según el producto" es una regla nueva: hoy la lista de solo-sistema (2.0.8 de `03`) es fija. El paso que rechaza columnas solo-sistema (`CARP-ARR-009`) recibe el producto efectivo.

### 4.4 Versión de plantilla y mapeo

- **`sanic_producto`** en `sanic_carp_tbl_versionplantilla` (choice `sanic_carp_ch_productocrediticio`), requerido. Lo bloquea la inmutabilidad: no cambia fuera de Borrador. La v07 existente se migra a Préstamo.
- **K-03 pasa a (producto, número de versión).** Hoy es solo el número, y una "v01" de tarjetas chocaría con una "v01" de préstamos.
- **`sanic_prefijoarchivo`** (Prefijo del archivo, texto T(50), opcional, inmutable fuera de Borrador) en la versión de plantilla (D-55). El archivo generado se llama `<prefijo>-<primaria del arreglo>.xlsx`, o `<primaria del arreglo>.xlsx` si está vacío. La v07 se migra con `F-NIC-0000052`, así el archivo de préstamos no cambia de nombre.
- **Tipo de mapeo nuevo** `Columna de bloque de tarjetas` (`sanic_carp_ch_tipomapeo`, 159460004).
- **Campos mapeables nuevos** (`sanic_carp_ch_campomapeable`, desde 159460028):

| Clave del generador | Tipo de mapeo | Celda en el formato TC |
|---|---|---|
| `tipoCambio` | Valor simple | E12 |
| `congelaCargos` (imprime SI o NO) | Valor simple | E8 |
| `diaPago` | Valor simple | C10 |
| `tarjeta.orden` | Bloque de tarjetas | A15 |
| `tarjeta.numero` | Bloque de tarjetas | B15 |
| `tarjeta.saldoCordobas` | Bloque de tarjetas | C15 |
| `tarjeta.saldoDolares` | Bloque de tarjetas | D15 |
| `tarjeta.saldoDolarizado` | Bloque de tarjetas | E15 |
| `total.saldoCordobas`, `total.saldoDolares`, `total.saldoDolarizado` | Total calculado | C25, D25, E25 |

Los demás campos del formato TC usan las claves que ya existen: `fechaFormalizacion` (C4), `oficial` (E4), los datos del cliente, `tipo` (C8), `saldoInicial` (C9), `cuota` (E9), `plazo` (E10), `fechaInicio` (C11), `fechaFin` (E11), `cuentaDebitar` (E13), `comentarios` (C27) y las columnas del bloque de cuotas (fila 62 de la v01: A número, B fecha, C monto, D fecha de pago, E monto pagado; totales C110 y E110). El formato TC no mapea `numeroArreglo` ni `montoAbonado` (ver 9.1).

## 5. Reglas (plugins)

### 5.1 Alta y edición del arreglo TC (`ArregloCrearStep`, edición 2.6)

1. **Versión Vigente del producto del `Target`**: `CARP-ARR-001` y `-002` pasan a decir de qué producto.
2. **Obligatorias del alta TC**: producto, tipo de cambio, cuota mensual, fecha del primer pago y día de pago. No se piden el número (D-54), los saldos ni el plazo: un arreglo TC nace **sin tarjetas** y con plazo vacío.
3. Mientras no tenga tarjetas, el borrador TC no tiene calendario. `ArregloCalendarioStep` no corre sin plazo, y el formulario muestra "Agregue al menos una tarjeta".
4. Un cambio del tipo de cambio o de la cuota recalcula las tarjetas, los totales, el plazo y el calendario.
5. **Cambiar el producto** de un borrador con tarjetas se rechaza (código nuevo). Hay que quitar las tarjetas antes.

### 5.2 Tarjetas (steps nuevos sobre `sanic_carp_tbl_tarjetaarreglo`)

1. **Create, Update y Delete solo en un arreglo TC en Borrador y sin congelar.** Congelado o Vigente se rechaza con el mensaje del arreglo congelado (`CARP-ARR-011`).
2. Como máximo **10 por arreglo**. Dentro del mismo arreglo, una tarjeta no se repite.
3. **Número único entre productos** (D-43 y D-51): si el número de la tarjeta ya figura como `sanic_numeroproducto` de un arreglo de Préstamo, se rechaza (`CARP-ARR-032` con el número de la tarjeta). Y al revés: el alta o el cambio de número de un Préstamo también se compara contra las tarjetas.
4. **Post-operation**, síncrono y como SYSTEM: se recalculan el saldo dolarizado de cada tarjeta, los totales del arreglo, `sanic_saldoinicial`, el plazo (D-47, sin superar la capacidad: `CARP-ARR-003`) y el calendario. Si algo falla, se revierte todo (un arreglo sin calendario no existe).
5. Al borrar una tarjeta, las de orden mayor bajan un lugar. El formato queda sin huecos.

### 5.3 Formalizar, reabrir y generar

- **Generar formato** de un TC sin tarjetas: se rechaza (código nuevo).
- **Un solo Vigente por tarjeta** (D-51): al formalizar, y al reabrir un Terminado, si alguna de las tarjetas del arreglo está en otro arreglo Vigente, se rechaza con `CARP-ARR-030`. El mensaje nombra la tarjeta y el arreglo. La lectura se hace con SYSTEM y excluye al propio arreglo. Riesgo residual de dos operaciones simultáneas: el mismo de H-37.
- **Reabrir** un Vigente TC permite corregir tarjetas igual que el resto del acuerdo: se habilitan hasta volver a congelar.
- **Formalizar un TC** no asigna número de arreglo (D-54).
- **Nombre del archivo generado**: sale del prefijo de la versión de plantilla (D-55), no de una constante del código.

### 5.4 Publicación de la versión (2.8)

- La regla de una sola Vigente pasa a ser **por producto** (D-53).
- La validación de mapeos admite **dos bloques**: cuotas y tarjetas. Cada uno con sus columnas en una misma fila inicial y su `sanic_filasmaximas` (10 en tarjetas). Las celdas ocultas siguen rechazándose: el detalle de pagos no se mapea.
- Un mapeo de bloque de tarjetas en una versión de Préstamo se rechaza.
- Una versión de Tarjeta que mapee `numeroArreglo` o `montoAbonado` se rechaza: en TC esos datos no existen (D-49, D-54).

## 6. Generador (`GeneradorFormato.cs`)

- `ValidadorMapeo.Bloque` se generaliza: un bloque de cuotas (obligatorio) y uno de tarjetas (opcional, solo en una versión de Tarjeta).
- `DatosArreglo` suma las tarjetas y los campos nuevos.
- Los totales nuevos se calculan desde las tarjetas, igual que hoy los de las cuotas.
- Las filas sobrantes de cada bloque se limpian, como ya pasa con las cuotas.
- Sin cambios para Préstamo: la v07 genera lo mismo, byte a byte en las celdas mapeadas. Hay que tener una prueba de regresión sobre la v07.

**Hecho en el lote 1b (2026-11-28).** Se aplicaron estas reglas técnicas, que este documento no fijaba:

- **Filas del bloque de tarjetas.** La publicación exige exactamente 10 filas máximas, una por cada tarjeta que admite un arreglo (5.2). El generador acepta de 1 a 10, porque la vista previa genera con un mapeo que no pasó por la publicación, y rechaza con `DatosInvalidos` un arreglo que trae más tarjetas que filas. El invariante de paridad se mantiene: lo que acepta la publicación, el generador también lo acepta.
- **Capacidad (`CARP-VER-008`).** Solo se compara con el bloque de cuotas, nunca con el de tarjetas.
- **Cruce de bloques.** Una columna de un bloque que cae dentro del rango del otro bloque se rechaza, igual que una celda simple o un total que pisa un bloque.
- **Redondeo (D-56).** `CalculosDeTarjeta.SaldoDolarizado` aleja el medio punto del cero, como `ROUND` de Excel; no usa redondeo bancario. `CalculosDeTarjeta.Plazo` calcula el techo con el resto, como `ReglasDeMontos`, y devuelve `long`: el tope de la capacidad lo aplica el plugin con `CARP-ARR-003`.
- **Generación de prueba al publicar.** Siempre trae 10 tarjetas y las 3 claves de TC. Una plantilla de préstamo no las mapea y el generador las ignora.
- **Choices.** Las 11 opciones nuevas de `campomapeable` (159460028 a 159460038) y la opción 159460004 de `tipomapeo` están en sus playbooks y en `Choices.g.cs`. Se crean en Dev en el lote 2.
- **Pendiente para el lote 3.** Las reglas de 5.4 que dependen del producto de la versión, porque `Validar` todavía no lo recibe: el bloque de tarjetas solo en una versión de Tarjeta, y una versión de Tarjeta no mapea `numeroArreglo` ni `montoAbonado`.

**Hecho en el lote 2 (2026-11-28, Dev).**

- **Opciones nuevas.** `campomapeable` y `tipomapeo` se completaron con `choice_global.py --agregar-opciones`. En el ensayo, `InsertOptionValue` dejó la opción nueva **primera** en la lista; la herramienta ahora reordena siempre con `OrderOption`.
- **Tabla y relación.** Se crearon la tabla `sanic_carp_tbl_tarjetaarreglo` (inventario 3.9) y la relación parental `sanic_carp_arreglo_tarjetaarreglo` (4.20).
- **Columnas agregadas.** Al arreglo se le agregaron las 5 columnas de 4.2 y a la versión de plantilla `sanic_producto` y `sanic_prefijoarchivo`, las dos con `--agregar-columnas`.
- **Rango del saldo dolarizado.** `sanic_saldodolarizado` usa 0 a 999999999.99, el mismo rango que los demás montos. El plugin rechaza lo que no entra.
- **K-03.** Ahora es `sanic_carp_key_versionplantilla_producto_nombre` (producto, número). La clave anterior se borró con autorización del usuario. Las versiones que ya existían quedan con el producto vacío y fuera de la unicidad hasta que se migren (§8).
- **Requeridas sin cambio.** Ninguna columna existente cambió de requerida. Las que un arreglo TC deja vacías o calcula el sistema las valida el plugin según el producto (`CARP-ARR-006`, lote 3). En el formulario, un requerido deshabilitado o fuera del formulario no bloquea el guardado (lote 4).

## 7. App, seguridad y vistas

- **Formulario del arreglo**: con producto Tarjeta se muestran una subgrilla **Tarjetas**, tipo de cambio, congela cargos, día de pago y los totales. Se ocultan o bloquean número, saldo inicial, monto abonado y plazo. Con Préstamo, como hoy.
- **Formulario rápido de la tarjeta**: número, saldo en C$ y saldo en US$.
- **Vista nueva "Tarjetas en arreglos"**: número, arreglo y estado del arreglo, con quick find por número. Así se encuentra un arreglo por cualquiera de sus tarjetas, no solo por la primera.
- **Roles (`04`)**: sobre la tabla nueva, Oficial y Jefe tienen Create, Read, Write y Delete con la misma profundidad que sobre el arreglo; Servicio tiene Read; Supervisión, lo mismo que sobre Cuota. La matriz se actualiza en su documento.
- **Perfil de columnas**: ninguna columna nueva es sensible por sí sola. El número de tarjeta sigue el tratamiento de `sanic_numeroproducto` (R-09 sigue abierta).

## 8. Datos existentes y versión

- **Sin migración de arreglos**: en Dev y en el tenant del BAC solo hay datos de prueba (HUMO). Los arreglos de Tarjeta que existen se descartan o se purgan antes de instalar. En producción todavía no hay datos.
- La v07 se marca Préstamo, con prefijo `F-NIC-0000052`, en un paso de la instalación (script en Dev; a mano en un tenant nuevo).
- Versión de la solución: **1.2.0.0**. Los documentos `02`, `03`, `04`, `06`, `07`, `manual/` y la prueba de recorrido se actualizan con el cambio.

## 9. Preguntas cerradas (2026-11-28, decididas por el usuario)

| # | Pregunta | Decisión |
|---|---|---|
| 9.1 | ¿Cómo se lleva el número de arreglo (consecutivo por crédito, D-09) con varias tarjetas? Opciones: A, contar por la primera tarjeta; B, no llevar consecutivo en TC; C, un consecutivo por tarjeta | **B** (D-54). El formato TC no lo imprime |
| 9.2 | El formato TC no trae código de documento, como el F-NIC-0000052 de préstamos. ¿Se le asigna uno? | **No.** La plantilla queda como la entregó negocio. Los formatos son paramétricos: si más adelante calidad le pone código, viaja en la plantilla. El prefijo del nombre del archivo pasa a ser un dato de la versión (D-55) |
| 9.3 | Con primer pago el 3 de marzo y día de pago 5, ¿la segunda cuota vence el 5 de marzo o el 5 de abril? | **El 5 de abril**: siempre el mes siguiente (D-46) |
| 9.4 | Redondeo por tarjeta y totales | Redondear cada tarjeta a 2 decimales y sumar los redondeados (D-56, recomendación aplicada) |
| 9.5 | El detalle de pagos (filas 28 a 35) está oculto en el formato de negocio. ¿Se muestra? | **No**, queda oculto (D-48). Se corrigen sus fórmulas igual |

## 10. Estado de la construcción (2026-11-28, Dev)

Los lotes 1 a 5 de 1.2.0 están en Dev. Las decisiones técnicas de cada lote están en §6 y §7.

| Lote | Qué | Commit |
|---|---|---|
| 1a | Plantilla TC v01 corregida | `2b47449` |
| 1b | Generador: bloque de tarjetas, totales, claves; cálculos de TC | `3412882` |
| 2 | Esquema en Dev (tabla, columnas, opciones, K-03) | `8247f0d`, `5d33870` |
| 3 | Plugins: versión por producto, alta, edición y calendario TC, tarjetas y recálculo, formato TC, registro (paquete 1.0.5.0, S-39 a S-45) | `6e57c70` … `b08645f` |
| 4 | Formularios, vistas, roles y app | `b2b71ef` |
| 5 | v07 migrada a Préstamo, TC v01 cargada y publicada, humo 28/28 | `78c2ac3`, `881d853` |

Decisiones de construcción que el diseño no fijaba:

- **El producto de un arreglo no cambia después del alta** (`CARP-ARR-033`). Es más estricto que 5.1 punto 5, que solo lo prohibía con tarjetas.
- **Un TC Vigente reabierto permite editar tarjetas** hasta que se vuelve a congelar.
- **La tarjeta hereda el propietario del arreglo.**
- **Una versión de Tarjeta tiene que mapear el bloque de tarjetas.**
- **Códigos nuevos:**
  - `CARP-VER-015`: falta el producto;
  - `CARP-GEN-013`: un TC sin tarjetas;
  - `CARP-TAR-001` a `-008`.
- **Sin formulario de creación rápida de la tarjeta.**
- **La migración de la v07** se hace con `herramientas/migrar/v07_a_prestamo.py`.

Pendiente: el release 1.2.0.0 (versión de la solución, exportación y publicación) y la prueba de recorrido con el área.


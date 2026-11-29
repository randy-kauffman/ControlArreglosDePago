# Prueba de recorrido: Control de Arreglos de Pago

Recorrido completo de la aplicación, de punta a punta, con dos usuarios: el **Oficial** y el **Jefe**. Cada paso dice quién lo hace, dónde, qué escribir y qué tiene que pasar. Marque cada paso con OK o Falla y anote lo que vea.

Todo lo que se carga es ficticio (prefijo `HUMO NEO`). **No use datos ni correos de clientes reales.**

---

## Antes de empezar

### Requisitos

El administrador del entorno le entrega los datos de la primera columna antes de empezar.

| Qué | Detalle |
|---|---|
| Ventana A, el **Oficial** | Un usuario con el rol **SR - CARP - Oficial** (por su team), sin el rol de Jefe. Anote cuál: ____________ |
| Ventana B, el **Jefe** | Un usuario con **SR - CARP - Oficial** y **SR - CARP - Jefe** (por el team de jefatura). Anote cuál: ____________ |
| Un tercer oficial (opcional) | Solo para variar la reasignación de la etapa 5. Si no hay, se reasigna al Jefe |
| Correo del "cliente" | Una **dirección de prueba externa** (correo personal de prueba o un buzón de pruebas) que **no** sea contacto ni usuario del entorno. En esta guía se llama **dirección 1** |
| Segunda dirección (opcional) | Otra dirección de prueba, solo para la etapa 1b. Se llama **dirección 2** |
| Buzón del área | El buzón compartido conectado a la cola del área. Anote la dirección: ____________ |
| App | **Control de Arreglos de Pago**, desde make.powerapps.com o el enlace que le pase el administrador |
| Excel de escritorio | Para abrir los formatos descargados |
| Un archivo de prueba | Un PDF, JPG o PNG pequeño y ficticio (por ejemplo una captura cualquiera), para el **documento firmado** de la etapa 7; y un archivo `.txt` o `.docx` cualquiera para probar que se rechaza |

**No use un usuario administrador del sistema para probar.** Se salta todas las reglas de seguridad y nunca va a ver un error de permisos, aunque lo haya.

**Escriba solo al buzón del área**, desde la dirección 1 o la 2. Las respuestas de la aplicación van solo a esas direcciones.

### Cómo funciona el correo en este entorno

El correo entra y sale por **flujos de Power Automate**, no por la sincronización del servidor. En la práctica:

- Un correo del cliente tarda entre **1 y 3 minutos** en aparecer como conversación.
- Una respuesta del Oficial queda primero en **Pendiente de envío** y pasa a **Enviado** en **1 a 3 minutos**.
- Si algo pasa de **5 minutos**, márquelo como Falla con la hora: el administrador revisa el historial de los flujos.

### Tiempo estimado

Unas **2 horas y media** a **3 horas**, por las esperas del correo.

### Qué dicen los mensajes de error

Los mensajes de error de la aplicación están escritos para quien usa el sistema y **no muestran códigos internos** (`CARP-...`). En los resultados esperados de esta guía se cita solo el texto que usted ve; el código interno aparece entre paréntesis como referencia para quien revisa las trazas, y no se muestra en pantalla.

### Cómo reportar una falla

1. **Primero recargue con Ctrl+F5** y repita el paso. Muchas fallas son caché del navegador.
2. Si sigue fallando, anote:
   - el **paso** (por ejemplo 6.4);
   - el **texto exacto** del mensaje, copiado o en la captura;
   - el botón **Detalles** o **Descargar archivo de registro** del mensaje: copie el **Activity Id** o adjunte el archivo descargado;
   - la **hora** aproximada;
   - una **captura** de la pantalla completa.
3. Marque el paso como Falla y siga con el siguiente si no depende de él.

### Datos de prueba, listos para copiar

| Dato | Valor |
|---|---|
| Nombre completo del cliente | `HUMO NEO Cliente Uno` |
| Cédula | `999-241126-0001N` (si el sistema dice "Ya existe un cliente con esa cédula.", cambie los últimos 4 dígitos) |
| Correo del cliente | la **dirección 1** |
| Celular | `+505 8888 0001` |
| Producto crediticio | `Prestamo` |
| Número de préstamo o tarjeta (arreglo 1) | `HUMONEO0001` |
| Número de préstamo o tarjeta (arreglo 2) | `HUMONEO0002` |
| Tipo de arreglo | `Temporal` |
| Moneda | `Cordobas` |
| Canal de origen | `Correo` (se llena solo si el arreglo se crea desde la conversación) |
| Cuenta a debitar | `HUMO-0000000001` |
| Saldo inicial | `30000.00` |
| Monto abonado | `6000.00` |
| Plazo en cuotas | `6` |
| Cuota mensual | `4500.00` |
| Fecha de inicio | `31/01/2027` |

Si un número `HUMONEO...` ya está usado por otra prueba ("ya está registrado"), cambie los últimos dígitos y siga.

Con estos montos el sistema tiene que calcular:

| Resultado | Valor esperado | Por qué |
|---|---|---|
| Saldo remanente | `24,000.00` | 30,000 − 6,000 |
| Total a pagar | `24,000.00` | 6 × 4,500 = 27,000 pasa el saldo, entonces el total es el saldo |
| Cuotas 1 a 5 | `4,500.00` cada una | |
| Cuota 6 | `1,500.00` | 24,000 − 5 × 4,500 |
| Vencimientos | 31/01/2027, **28/02/2027**, 31/03/2027, **30/04/2027**, 31/05/2027, **30/06/2027** | Mismo día de cada mes desde el inicio; si el mes no tiene día 31, el último del mes |
| Fecha de fin | `30/06/2027` | Vencimiento de la última cuota |

---

## Etapa 0: preparación

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 0.1 | Usted | Abra **dos ventanas privadas de navegadores distintos** (por ejemplo, Chrome incógnito y Edge InPrivate) | Dos sesiones que no comparten cookies | [ ] OK [ ] Falla |
| 0.2 | A | Inicie sesión como el **Oficial** y abra la app | Se abre **Control de Arreglos de Pago** | [ ] OK [ ] Falla |
| 0.3 | B | Inicie sesión como el **Jefe** y abra la app | Se abre la misma app | [ ] OK [ ] Falla |
| 0.4 | A | Mire el menú de la izquierda | Dos áreas: **Conversaciones** (5 entradas) y **Clientes y arreglos** (8 entradas). **No** aparecen "Supervisión" ni "Administración del formato" | [ ] OK [ ] Falla |
| 0.5 | B | Mire el menú de la izquierda | Además de las dos anteriores: **Supervisión** (6 entradas, la última es **Panel de supervisión**) y **Administración del formato** (**Versiones de plantilla**). 20 entradas en total | [ ] OK [ ] Falla |
| 0.6 | Usted | En otra pestaña, abra el correo de la **dirección 1** | Ve su bandeja de entrada | [ ] OK [ ] Falla |

Notas:

---

## Etapa 1: llega el correo del cliente

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 1.1 | Dirección 1 | Escriba un correo nuevo **al buzón del área** con el asunto y el cuerpo de abajo. Envíelo y anote la hora | Sale sin error | [ ] OK [ ] Falla |
| 1.2 | A | Espere **1 a 3 minutos**. Vaya a **Conversaciones → Conversaciones sin asignar** y actualice la lista | Aparece una conversación `CONV-00xxxx` con el asunto `HUMO-NEO-01 Solicitud de arreglo de pago`. Anote el número: ____________ | [ ] OK [ ] Falla |
| 1.3 | A | Ábrala | Estado **Abierta**, **Oficial asignado** vacío, **Cliente** vacío, el remitente es la dirección 1. En **Correos** (la línea de tiempo) está el correo del cliente | [ ] OK [ ] Falla |

**Asunto:**
```
HUMO-NEO-01 Solicitud de arreglo de pago
```

**Cuerpo:**
```
Buenos días.

Tengo atrasadas dos cuotas de mi préstamo HUMONEO0001 y quisiera un arreglo de pago.
Puedo abonar 6,000 córdobas ahora y pagar el resto en 6 cuotas mensuales.

Quedo atento.
HUMO NEO Cliente Uno
(correo de prueba, datos ficticios)
```

### 1b (opcional): vinculación automática con un cliente que ya existe

Solo si tiene la **dirección 2**.

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 1b.0 | A | **Clientes y arreglos → Clientes → + Nuevo**: **Nombre completo** = `HUMO NEO Cliente Dos`, **Cedula** = `999-241126-0002N`, **Correo** = la dirección 2, **Celular** = `+505 8888 0002`. Guarde | Se crea el cliente | [ ] OK [ ] Falla [ ] No aplica |
| 1b.1 | Dirección 2 | Envíe al buzón del área un correo con el asunto `HUMO-NEO-1B Consulta de saldo` | Sale sin error | [ ] OK [ ] Falla [ ] No aplica |
| 1b.2 | A | A los 1 a 3 minutos, búsquelo en **Conversaciones sin asignar** y ábralo | La conversación nace **ya con Cliente** = `HUMO NEO Cliente Dos` | [ ] OK [ ] Falla [ ] No aplica |

Notas:

---

## Etapa 2: el Oficial toma la conversación

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 2.1 | A | En la conversación `HUMO-NEO-01`, pulse **Tomar** en la barra de comandos | Aviso "Conversación tomada por <nombre del Oficial>." **Oficial asignado** = el Oficial. El botón **Tomar** desaparece | [ ] OK [ ] Falla |
| 2.2 | A | Vaya a **Conversaciones → Mis conversaciones pendientes** | Aparece la conversación | [ ] OK [ ] Falla |
| 2.3 | B | Abra la misma conversación desde **Conversaciones → Conversaciones abiertas** | Ve **Oficial asignado** = el Oficial. **Tomar** no aparece (ya tiene oficial) | [ ] OK [ ] Falla |
| 2.4 | A | En **Conversaciones sin asignar**, seleccione **dos** filas y pulse **Tomar** (si no hay dos sin asignar, salte el paso) | Mensaje "Seleccione una sola conversación." y no toma nada | [ ] OK [ ] Falla [ ] No aplica |

Notas:

---

## Etapa 3: el Oficial crea y vincula el cliente

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 3.1 | A | En la conversación, en el campo **Cliente**, escriba `HUMO NEO` | No encuentra a nadie con ese nombre | [ ] OK [ ] Falla |
| 3.2 | A | Use **+ Nuevo** dentro del mismo campo. Llene **Nombre completo**, **Cedula**, **Correo** y **Celular** con los datos de la tabla, y guarde | Se crea el cliente. Su **Nombre** es una copia del nombre completo | [ ] OK [ ] Falla |
| 3.3 | A | De vuelta en la conversación, confirme que **Cliente** = `HUMO NEO Cliente Uno` y guarde | Guarda sin error | [ ] OK [ ] Falla |
| 3.4 | A | **Error esperado.** Cree otro cliente desde **Clientes y arreglos → Clientes → + Nuevo** con la **misma cédula** y otro nombre (`HUMO NEO Duplicado`) | "Ya existe un cliente con esa cédula." No se crea (código interno CARP-CLI-003, no se muestra) | [ ] OK [ ] Falla |
| 3.5 | A | **Error esperado.** En el mismo formulario nuevo, deje **Cedula** vacía e intente guardar | La plataforma pide el campo obligatorio, o el mensaje de cédula obligatoria de la aplicación. No se crea. Descarte el formulario sin guardar | [ ] OK [ ] Falla |
| 3.6 | A | Abra el cliente `HUMO NEO Cliente Uno` | Ve la **Cedula** con su valor (el Oficial tiene el permiso de datos sensibles por su team). Si la ve vacía o con asteriscos, es Falla de configuración del perfil de columnas | [ ] OK [ ] Falla |

Notas:

---

## Etapa 4: el Oficial responde y el cliente contesta

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 4.1 | A | En **Correos** de la conversación, abra el correo del cliente y pulse **Responder** | Se abre el borrador. El **De** muestra la cola del área o su usuario (el sistema lo cambia por la cola al guardar o enviar) | [ ] OK [ ] Falla |
| 4.2 | A | Escriba el cuerpo de abajo y pulse **Enviar**. Anote la hora | **No** sale error de destinatarios no resueltos. El correo queda en **Pendiente de envío** y pasa a **Enviado** en 1 a 3 minutos | [ ] OK [ ] Falla |
| 4.3 | Dirección 1 | Espere 1 a 3 minutos y revise la bandeja | Llega la respuesta con remitente **el buzón del área**, **no** el Oficial ni una cuenta de servicio | [ ] OK [ ] Falla |
| 4.4 | Dirección 1 | Pulse **Responder** sobre ese correo (en el mismo hilo), escriba `Acepto las condiciones. HUMO-NEO` y envíe | Sale sin error | [ ] OK [ ] Falla |
| 4.5 | A | Espere 1 a 3 minutos y actualice la conversación | La respuesta del cliente aparece en **la misma** conversación. **No** se crea otra conversación | [ ] OK [ ] Falla |
| 4.6 | A | Mire la sección **Tiempos** | **Tiempo hasta la primera respuesta** tiene un valor en minutos y **Cantidad de respuestas** = 1 | [ ] OK [ ] Falla |

**Cuerpo de la respuesta del Oficial:**
```
Estimado cliente:

Recibimos su solicitud. Le proponemos un abono de C$ 6,000.00 y 6 cuotas mensuales
de C$ 4,500.00, la última de C$ 1,500.00, a partir del 31/01/2027.
Si está de acuerdo, responda este correo y le enviamos el formato para firmar.

Saludos,
Área de Arreglos de Pago
(correo de prueba, datos ficticios)
```

Notas:

---

## Etapa 5: seguridad, reasignar la conversación

Reasignar no tiene botón: se cambia el campo **Oficial asignado** y se guarda. Solo la jefatura puede.

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 5.1 | A | En la conversación, cambie **Oficial asignado** al Jefe (o al tercer oficial) y guarde | "Solo la jefatura puede reasignar una conversación o dejarla sin asignar." No cambia. Descarte el cambio (o recargue con F5) (código interno CARP-CNV-008, no se muestra) | [ ] OK [ ] Falla |
| 5.2 | A | Vacíe **Oficial asignado** y guarde | El mismo mensaje del paso 5.1 (código interno CARP-CNV-008, no se muestra). Recargue | [ ] OK [ ] Falla |
| 5.3 | B | En la misma conversación, cambie **Oficial asignado** al Jefe (o al tercer oficial) y guarde | Guarda sin error | [ ] OK [ ] Falla |
| 5.4 | B | Vuelva a poner **Oficial asignado** = el Oficial y guarde | Guarda sin error. La conversación vuelve a ser del Oficial | [ ] OK [ ] Falla |

Notas:

---

## Etapa 6: el Oficial arma el arreglo en Borrador

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 6.1 | A | En la conversación, en la sección **Arreglos de la conversación**, pulse **+ Nuevo** | Se abre el arreglo con **Cliente** y **Conversacion** ya llenos | [ ] OK [ ] Falla |
| 6.2 | A | **Error esperado.** Pestaña **General**: llene todo con los datos de la tabla, **salvo Monto abonado = `40000.00`**. Guarde | "El monto abonado no puede ser mayor que el saldo inicial." (código interno CARP-ARR-004, no se muestra) | [ ] OK [ ] Falla |
| 6.3 | A | **Error esperado.** Ponga **Monto abonado** = `6000.00` y **Plazo en cuotas** = `7`. Guarde | "Con una cuota menos ya se cubre el saldo remanente. El saldo se cubre con 6 cuotas." (código interno CARP-ARR-005, no se muestra) | [ ] OK [ ] Falla |
| 6.4 | A | Ponga **Plazo en cuotas** = `6` y guarde | Guarda. Estado **Borrador**. **Código interno** `ARR-00xxxx` y un **Número provisional**. **Version de plantilla** = v07. Anote el código: ____________ | [ ] OK [ ] Falla |
| 6.5 | A | Revise **Montos y plazo** | Saldo remanente `24,000.00`, Total a pagar `24,000.00`, Fecha de fin `30/06/2027`. **Canal de origen** = Correo | [ ] OK [ ] Falla |
| 6.6 | A | Pestaña **Cuotas** | 6 cuotas: cinco de `4,500.00` y la sexta de `1,500.00`, con los vencimientos de la tabla (28/02 y 30/04 son los casos de fin de mes) | [ ] OK [ ] Falla |
| 6.7 | A | **Error esperado.** En **Cuotas**, abra la cuota 1, llene **Fecha de pago** y **Monto pagado**, y guarde | "Solo se pueden registrar pagos en un arreglo vigente." Descarte el cambio (código interno CARP-CUO-002, no se muestra) | [ ] OK [ ] Falla |
| 6.8 | A | **Error esperado.** Vuelva al arreglo. Cambie **Cuota mensual** a `4800.00` y guarde | "... El saldo se cubre con 5 cuotas." (4,800 × 5 = 24,000 ya cubre el saldo). Si guarda sin error, es una falla. Vuelva a `4500.00` o recargue (código interno CARP-ARR-005, no se muestra) | [ ] OK [ ] Falla |

Notas:

---

## Etapa 7: generar el formato, congelar, desbloquear y adjuntar el documento firmado

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 7.1 | A | En el arreglo, con todo guardado, pulse **Generar formato** | Pide confirmación y avisa que **se congelan** los datos del acuerdo y del cliente | [ ] OK [ ] Falla |
| 7.2 | A | Confirme | "Generando…" y se descarga `F-NIC-0000052...xlsx`. Sin advertencias | [ ] OK [ ] Falla |
| 7.3 | Usted | Abra el `.xlsx` en Excel de escritorio | **No** pide reparar. Están el nombre, la cédula, el producto `HUMONEO0001`, los montos y las 6 cuotas con sus fechas | [ ] OK [ ] Falla |
| 7.4 | A | Vuelva al arreglo y actualice | En el encabezado hay **Fecha de congelamiento**. La sección **Cliente al congelar** tiene nombre, cédula, correo y celular. En **Formatos** hay una fila | [ ] OK [ ] Falla |
| 7.5 | A | **Error esperado.** Cambie **Cuota mensual** a `4600.00` y guarde | "El arreglo está congelado: no se puede modificar ...". Recargue (código interno CARP-ARR-011, no se muestra) | [ ] OK [ ] Falla |
| 7.6 | A | Pulse **Desbloquear** y confirme | Se borra la **Fecha de congelamiento**. Avisa que el formato impreso deja de valer | [ ] OK [ ] Falla |
| 7.7 | A | **Error esperado.** Pulse **Desbloquear** de nuevo, si el botón sigue visible | "El arreglo no está congelado ...", o el botón ya no aparece (las dos cosas son correctas) (código interno CARP-ARR-017, no se muestra) | [ ] OK [ ] Falla |
| 7.8 | A | Pulse **Generar formato** otra vez y confirme | Vuelve a congelar y descarga otro `.xlsx`. En **Formatos** hay 2 filas | [ ] OK [ ] Falla |
| 7.9 | A | **Error esperado.** Pulse **Formalizar** sin haber adjuntado nada | Avisa: "Antes de formalizar, adjunte el documento firmado (PDF, JPG o PNG) en el campo «Documento firmado» del formulario y vuelva a pulsar Formalizar." No pide confirmación y el arreglo sigue en **Borrador** | [ ] OK [ ] Falla |
| 7.10 | A | **Error esperado.** Pestaña **Cierre**, sección **Formalizacion**, campo **Documento firmado**: adjunte el archivo `.txt` o `.docx` y pulse **Formalizar** | El archivo se adjunta (el tipo se revisa al formalizar), pero **Formalizar** responde "El documento firmado debe ser PDF, JPG o PNG." (código interno CARP-ARR-026, no se muestra). Quite el archivo y adjunte un PDF, JPG o PNG | [ ] OK [ ] Falla |
| 7.11 | A | En el mismo campo adjunte el PDF, JPG o PNG de prueba | Queda el nombre del archivo en el campo y se puede abrir o descargar. Si el campo aparece bloqueado, recargue con Ctrl+F5 y anótelo en Notas | [ ] OK [ ] Falla |
| 7.12 | A | **Error esperado.** Pulse **Desbloquear** y confirme | "Quite el documento firmado antes de desbloquear: corresponde al formato impreso que va a dejar de valer." El arreglo sigue congelado (código interno CARP-ARR-028, no se muestra) | [ ] OK [ ] Falla |

Notas:

---

## Etapa 8: formalizar, el arreglo pasa a Vigente

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 8.1 | A | Pulse **Formalizar** | Pide confirmar que **el cliente firmó** el formato impreso y que el **documento firmado adjunto** es el correcto | [ ] OK [ ] Falla |
| 8.2 | A | Confirme | El arreglo pasa a **Vigente** y el mensaje dice el **número definitivo**. Anótelo: ____________ | [ ] OK [ ] Falla |
| 8.3 | A | Mire la barra de comandos | Ya no están **Desbloquear**, **Formalizar** ni **Descartar**. Está **Anular** | [ ] OK [ ] Falla |
| 8.4 | A | Vaya a **Clientes y arreglos → Arreglos vigentes** y a **Arreglos de préstamo** | El arreglo aparece en las dos | [ ] OK [ ] Falla |
| 8.5 | A | **Error esperado.** Cambie **Plazo en cuotas** y guarde | El mismo mensaje de arreglo congelado del paso 7.5 (código interno CARP-ARR-011, no se muestra). Recargue | [ ] OK [ ] Falla |
| 8.6 | A | Pestaña **General**, sección **Acuerdo**, y pestaña **Cierre**, sección **Formalizacion** | **Conversación de origen** y **Documento firmado** están en solo lectura (bloqueados). El documento adjunto sigue visible | [ ] OK [ ] Falla |
| 8.7 | A | **Error esperado.** Si el arreglo tiene conversación de origen, intente cambiarla (si el campo está bloqueado, el paso se cumple) | El campo no se deja editar; por otra vía el sistema responde "La conversación de origen no se puede cambiar una vez formalizado el arreglo." (código interno CARP-ARR-029, no se muestra) | [ ] OK [ ] Falla |

Notas:

---

## Etapa 9: registrar el pago de una cuota

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 9.1 | A | **Error esperado.** Pestaña **Cuotas** → abra la cuota 1. Llene **solo Fecha de pago** = hoy y guarde | "El pago de una cuota se registra con su fecha y su monto juntos ...". Recargue (código interno CARP-CUO-003, no se muestra) | [ ] OK [ ] Falla |
| 9.2 | A | **Error esperado.** Cambie el **Monto** (el de la cuota, no el pagado) y guarde | "En una cuota solo se puede registrar la fecha y el monto de pago ...", o el campo está bloqueado. Recargue (código interno CARP-CUO-001, no se muestra) | [ ] OK [ ] Falla |
| 9.3 | A | Llene **Fecha de pago** = hoy y **Monto pagado** = `4500.00`. Guarde | Guarda sin error | [ ] OK [ ] Falla |
| 9.4 | A | Vuelva al arreglo y pulse **Generar formato** | Como está Vigente, **no** pide congelar: genera y descarga. El arreglo no cambia | [ ] OK [ ] Falla |
| 9.5 | Usted | Abra ese `.xlsx`, hoja **CONTROL DE PAGOS** | En **D7** está la fecha del pago **con formato de fecha** (dd/mm/aaaa, no un número) y el monto `4,500.00` | [ ] OK [ ] Falla |

Notas:

---

## Etapa 10: campos de gesto, finalizar la conversación y sus tiempos

Los campos **Resultado**, **Motivo** y **Detalle** de la conversación, y los motivos del arreglo, solo se guardan con su botón.

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 10.1 | A | **Bloqueo esperado.** En la conversación, sección **Finalización**, elija **Resultado** = `Con arreglo de pago` y pulse **Guardar** (no Finalizar) | La aplicación **no guarda** y avisa que se usa el botón **Finalizar**. Recargue | [ ] OK [ ] Falla |
| 10.2 | A | **Error esperado.** Con **Resultado** vacío, pulse **Finalizar** y confirme | "Para finalizar la conversación hay que indicar el resultado." (código interno CARP-CNV-003, no se muestra) | [ ] OK [ ] Falla |
| 10.3 | A | **Error esperado.** Elija **Resultado** = `Sin respuesta`, sin motivo ni detalle, y pulse **Finalizar** | "Si el resultado es "Sin respuesta", el motivo y el detalle son obligatorios." (código interno CARP-CNV-004, no se muestra) | [ ] OK [ ] Falla |
| 10.4 | A | Elija **Resultado** = `Con arreglo de pago` y pulse **Finalizar**. Confirme | Estado **Finalizada**. **Finalizado por** = el Oficial, y la fecha | [ ] OK [ ] Falla |
| 10.5 | A | Mire **Tiempos** | **Tiempo total** tiene valor en minutos. **Tiempo hasta la primera respuesta** sigue igual que en 4.6 | [ ] OK [ ] Falla |
| 10.6 | A | **Error esperado.** En la conversación finalizada, cambie **Cliente** y guarde | "Una conversación finalizada o unida no se puede modificar ...". Recargue (código interno CARP-CNV-009, no se muestra) | [ ] OK [ ] Falla |
| 10.7 | A | Vaya a **Conversaciones → Conversaciones finalizadas** | Aparece la conversación con sus tiempos | [ ] OK [ ] Falla |

Notas:

---

## Etapa 11: el cliente vuelve a escribir, iniciar conversación nueva y unir

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 11.1 | Dirección 1 | **Responda en el mismo hilo** a la última respuesta del área: `Tengo una consulta nueva sobre mi tarjeta. HUMO-NEO` | Sale sin error | [ ] OK [ ] Falla |
| 11.2 | A | A los 1 a 3 minutos, vaya a **Conversaciones → Correos llegados a conversaciones finalizadas** | Aparece la conversación `HUMO-NEO-01`, todavía **Finalizada**, con la marca **Correo nuevo en finalizada** | [ ] OK [ ] Falla |
| 11.3 | A | Ábrala y pulse **Iniciar conversación nueva**. Confirme | Se abre una **conversación nueva**, Abierta, con el correo nuevo. La anterior sigue Finalizada y pierde la marca. Anote el número nuevo: ____________ | [ ] OK [ ] Falla |
| 11.4 | A | **Error esperado.** Vuelva a la conversación anterior. Si el botón **Iniciar conversación nueva** sigue visible, púlselo | "Solo una conversación finalizada con correos nuevos ...", o el botón ya no aparece (código interno CARP-INI-003, no se muestra) | [ ] OK [ ] Falla |
| 11.5 | Dirección 1 | Envíe un correo **nuevo** (no respuesta) al buzón del área con el asunto `HUMO-NEO-02 Otra consulta` y cuerpo `Segunda consulta de prueba.` | Sale sin error | [ ] OK [ ] Falla |
| 11.6 | A | A los 1 a 3 minutos, abra la conversación `HUMO-NEO-02` desde **Conversaciones sin asignar** | Nace **con Cliente** = `HUMO NEO Cliente Uno` (coincide el correo). Arriba aparece el **aviso de otra conversación abierta** con el número de la conversación de 11.3 | [ ] OK [ ] Falla |
| 11.7 | A | Pulse **Tomar** | Queda asignada al Oficial | [ ] OK [ ] Falla |
| 11.8 | A | Pulse **Unir a otra conversación**, elija como destino la conversación de 11.3 y confirme | Avisa que **no se puede deshacer**. Al confirmar abre la conversación de destino e informa cuántos correos se movieron (1) | [ ] OK [ ] Falla |
| 11.9 | A | Abra `HUMO-NEO-02` | Estado **Unida**. Sus correos están ahora en la de destino | [ ] OK [ ] Falla |
| 11.10 | A | Abra la de destino (11.3) y finalícela con **Resultado** = `Sin respuesta`, **Motivo** = `Otro`, **Detalle** = `Prueba guiada HUMO, sin gestión real.` | Estado **Finalizada** | [ ] OK [ ] Falla |
| 11.11 | A | En la conversación de 11.10, pulse **Reabrir** y confirme | Vuelve a **Abierta** y se limpian resultado, motivo y detalle | [ ] OK [ ] Falla |
| 11.12 | A | Finalícela otra vez igual que en 11.10 | **Finalizada** | [ ] OK [ ] Falla |

Notas:

---

## Etapa 12: arreglo 2, descartar, anular y reabrir

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 12.1 | A | Desde el cliente `HUMO NEO Cliente Uno`, sección **Arreglos del cliente**, **+ Nuevo**. Mismos datos que el arreglo 1, pero **Número de préstamo o tarjeta** = `HUMONEO0002` y **Canal de origen** = `Telefono`. Guarde | Borrador nuevo | [ ] OK [ ] Falla |
| 12.2 | A | **Error esperado.** Pulse **Descartar** sin escribir motivo | "Para descartar el borrador hay que indicar el motivo." (código interno CARP-ARR-013, no se muestra) | [ ] OK [ ] Falla |
| 12.3 | A | **Bloqueo esperado.** Pestaña **Cierre**, escriba **Motivo de descarte** = `Prueba guiada HUMO` y pulse **Guardar** (no Descartar) | La aplicación **no guarda** y pide usar el botón | [ ] OK [ ] Falla |
| 12.4 | A | Con el motivo escrito, pulse **Descartar** y confirme | Estado **Descartado**. Aparece en **Arreglos cerrados** | [ ] OK [ ] Falla |
| 12.5 | A | Cree el arreglo 3 igual que el 12.1 pero con **Número de préstamo o tarjeta** = `HUMONEO0003`. **Generar formato**, adjunte el PDF, JPG o PNG de prueba en **Documento firmado** y **Formalizar** | **Vigente** | [ ] OK [ ] Falla |
| 12.6 | A | **Error esperado.** Pulse **Anular** sin motivo | "Para anular el arreglo hay que indicar el motivo." (código interno CARP-ARR-014, no se muestra) | [ ] OK [ ] Falla |
| 12.7 | A | En **Cierre**, **Motivo de anulación** = `Prueba guiada HUMO`, pulse **Anular** y confirme | Estado **Anulado**. Aparece en **Arreglos cerrados** | [ ] OK [ ] Falla |
| 12.8 | A | **Error esperado.** Abra el arreglo 1 (Vigente). Si ve **Reabrir arreglo**, escriba un motivo en **Cierre** y púlselo | "Solo la jefatura puede reabrir un arreglo.", o el botón no aparece para el Oficial (código interno CARP-ARR-016, no se muestra) | [ ] OK [ ] Falla |
| 12.9 | B | Abra el arreglo 1. En **Cierre**, **Motivo de reapertura** = `Corrección solicitada por el cliente (HUMO)`. Pulse **Reabrir arreglo** y confirme | Se borra la **Fecha de congelamiento**. Sigue **Vigente** y el **Documento firmado** sigue adjunto | [ ] OK [ ] Falla |
| 12.10 | A | En el arreglo 1, **Generar formato** | El mensaje avisa que **se vuelve a congelar** con los datos actuales. Descarga el `.xlsx` | [ ] OK [ ] Falla |
| 12.11 | A | Recargue el arreglo 1 (Ctrl+F5) y mire **Cierre → Formalizacion**. Hasta el paso 12.8 el campo estaba bloqueado | **Documento firmado** está **habilitado** (hay un papel nuevo que firmar). **Conversación de origen** sigue bloqueada | [ ] OK [ ] Falla |
| 12.12 | A | En **Documento firmado** del arreglo 1 adjunte otro PDF, JPG o PNG de prueba (reemplaza al anterior) | Queda el nombre del archivo nuevo. El tipo (PDF, JPG o PNG) se revisa al **Formalizar** | [ ] OK [ ] Falla |
| 12.13 | A | **Error esperado (un solo vigente por crédito).** Cree un arreglo nuevo (borrador) con el cliente `HUMO NEO Cliente Uno` y **Número de préstamo o tarjeta** = `HUMONEO0001` (el mismo crédito del arreglo 1, que está Vigente). **Generar formato**, adjunte el documento firmado de prueba y pulse **Formalizar** | "Este crédito ya tiene un arreglo vigente (1). Anúlelo antes de formalizar otro." (código interno CARP-ARR-030, no se muestra). El borrador sigue como borrador | [ ] OK [ ] Falla |
| 12.14 | A | En ese borrador, quite el documento firmado, **Desbloquear** si hace falta, escriba **Motivo de descarte** = `Prueba guiada HUMO` y pulse **Descartar** | Estado **Descartado**. El arreglo 1 sigue Vigente | [ ] OK [ ] Falla |
| 12.15 | A | **Error esperado (número único entre productos).** Cree un arreglo nuevo con el cliente `HUMO NEO Cliente Uno`, **Producto** = Tarjeta y **Número de préstamo o tarjeta** = `HUMONEO0001` (el mismo número del arreglo 1, que es un préstamo) y pulse **Guardar** | "El número HUMONEO0001 ya está registrado como préstamo en otro arreglo. Revise el producto o el número." (código interno CARP-ARR-032, no se muestra). No se crea el arreglo | [ ] OK [ ] Falla |
| 12.16 | A | En el mismo formulario cambie el **Producto** a Préstamo o el número a `HUMONEO0004` y guarde; luego descarte ese borrador como en 12.14 | Se guarda (queda como borrador) y se descarta con su motivo | [ ] OK [ ] Falla |

Notas:

---

## Etapa 13: supervisión del Jefe

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 13.1 | B | **Supervisión → Panel de supervisión** | Dos gráficos: **promedio de minutos por respuesta, por oficial** (aparece el Oficial) y **tiempo total promedio por oficial**. Dos listas: **Correos sin respuesta** y **Respuestas con error de envío** | [ ] OK [ ] Falla |
| 13.2 | B | **Supervisión → Respuestas enviadas** | Está la respuesta de la etapa 4, con quién respondió (el Oficial) y su tiempo | [ ] OK [ ] Falla |
| 13.3 | B | **Supervisión → Finalizadas sin respuesta** | Está la conversación de 11.12 | [ ] OK [ ] Falla |
| 13.4 | B | Recorra **Correos sin respuesta**, **Respuestas con error de envío** y **Borradores sin movimiento** | Abren sin error (pueden estar vacías) | [ ] OK [ ] Falla |
| 13.5 | B | Abra el arreglo 1 y vaya a la pestaña de **auditoría** (historial) | Se ve quién cambió qué y cuándo: congelamiento, formalización, reapertura. **No** aparecen montos ni la cédula | [ ] OK [ ] Falla |
| 13.6 | A | Abra el mismo arreglo 1 y su **auditoría** | El Oficial **también** ve el historial | [ ] OK [ ] Falla |
| 13.7 | A | En la barra de direcciones de la ventana A, cambie el final de la URL por la del panel (copie la de la ventana B) | El Oficial **no** puede abrir el panel (mensaje de que no tiene acceso al panel o no se encuentra) | [ ] OK [ ] Falla |

Notas:

---

## Etapa 14: plantilla del formato (solo el Jefe)

**Importante:** en esta etapa **no** publique ninguna versión. La v07 vigente es la aprobada por el área de negocio. Todo lo que se prueba acá son validaciones que **rechazan** la publicación.

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 14.1 | B | **Administración del formato → Versiones de plantilla** | Aparece **v07** en estado **Vigente**, con su **Huella**, **Fecha de aprobación** y **Aprobado por** | [ ] OK [ ] Falla |
| 14.2 | B | Abra la v07 | La barra **no** tiene **Publicar versión** ni **Vista previa**, tampoco en el menú **⋮** (solo aparecen en un Borrador) | [ ] OK [ ] Falla |
| 14.3 | B | **Error esperado.** En la v07, cambie **Capacidad de cuotas** y guarde | "Solo una versión en Borrador se puede modificar ...". Recargue (código interno CARP-VER-003, no se muestra) | [ ] OK [ ] Falla |
| 14.4 | B | **Error esperado.** **+ Nuevo**. **Numero de version** = `96` (sin la v), **Capacidad de cuotas** = `60`. Guarde | "El número de versión debe tener el formato v07 ..." (código interno CARP-VER-012, no se muestra) | [ ] OK [ ] Falla |
| 14.5 | B | Cambie a **Numero de version** = `v96` y guarde | Se crea en **Borrador** | [ ] OK [ ] Falla |
| 14.6 | B | **Error esperado.** Sin subir archivo, pulse **Vista previa** y elija el arreglo 1 | "La versión de plantilla no tiene archivo cargado." (código interno CARP-GEN-003, no se muestra) | [ ] OK [ ] Falla |
| 14.7 | B | **Error esperado.** Sin subir archivo, pulse **Publicar versión** y confirme | "La versión no tiene archivo de plantilla cargado." La v96 sigue en Borrador y la v07 sigue Vigente (código interno CARP-VER-005, no se muestra) | [ ] OK [ ] Falla |
| 14.8 | A | En la ventana del Oficial, intente abrir **Versiones de plantilla** | La entrada **no** está en el menú del Oficial | [ ] OK [ ] Falla |

La v96 queda en Borrador como dato de prueba. No hace daño: nunca se usa para generar formatos mientras no se publique.

Notas:

---

## Etapa 15: arreglo de tarjeta (versión 1.2.0)

Un arreglo de tarjeta puede llevar hasta 10 tarjetas. No tiene número de arreglo: el saldo, el plazo y el calendario salen de las tarjetas. Usa el formato de tarjetas (TC v01), que no lleva el código F-NIC.

Datos:

| Dato | Valor |
|---|---|
| Cliente | `HUMO NEO Cliente Uno` (el de la etapa 3) |
| Producto crediticio | `Tarjeta` |
| Tipo de arreglo | `Temporal` |
| Tipo de cambio | `36.6243` |
| Cuota mensual | `64.03` |
| Fecha de inicio (primer pago) | `10/02/2027` |
| Día de pago | `5` |
| Congela cargos e intereses | `Si` |
| Cuenta a debitar | `HUMO-0000000002` |
| Tarjeta 1 | `HUMONEO-TC-0001`, C$ `1000.00`, US$ `100.50` (dolarizado `127.80`) |
| Tarjeta 2 | `HUMONEO-TC-0002`, C$ `2000.00`, US$ `201.00` (dolarizado `255.61`) |
| Tarjeta 3 | `HUMONEO-TC-0003`, C$ `3000.00`, US$ `301.50` (dolarizado `383.41`) |

| # | Quién | Qué hacer | Resultado esperado | Resultado |
|---|---|---|---|---|
| 15.1 | A | Abra el cliente y, en sus arreglos, pulse **+ Nuevo**. Elija **Producto crediticio** = `Tarjeta` | Aparece la pestaña **Tarjetas**. Desaparecen **Numero de prestamo o tarjeta**, **Monto abonado** y **Numero provisional**. **Saldo inicial**, **Plazo** y **Moneda** quedan bloqueados | [ ] OK [ ] Falla |
| 15.2 | A | Llene los datos de la tabla. **Tipo de cambio**, **Día de pago** y **Congela cargos** están en la pestaña **Tarjetas**. Guarde | Guarda en **Borrador**. **Moneda** = Dólares, **Saldo inicial** = 0, sin plazo ni cuotas. Arriba aparece el aviso "Agregue al menos una tarjeta…" | [ ] OK [ ] Falla |
| 15.3 | A | **Error esperado.** Pulse **Generar formato** | "El arreglo de tarjeta no tiene tarjetas. Agregue al menos una antes de generar el formato." (código interno CARP-GEN-013, no se muestra) | [ ] OK [ ] Falla |
| 15.4 | A | Pestaña **Tarjetas**, subgrilla **Tarjetas**: **+ Nuevo**. Cargue la tarjeta 1 y guarde | La tarjeta queda con **Orden** 1 y **Saldo dolarizado** `127.80`. El número queda en mayúsculas y sin espacios | [ ] OK [ ] Falla |
| 15.5 | A | Cargue las tarjetas 2 y 3. Vuelva al arreglo y actualice | **Saldo inicial** `766.82`; totales C$ `6,000.00` y US$ `603.00`; **Plazo** `12`. En **Cuotas** hay 12, con vencimientos: 10/02/2027, **05/03/2027**, 05/04/2027 … **05/01/2028**. Las 11 primeras son de `64.03` y la última de `62.49` | [ ] OK [ ] Falla |
| 15.6 | A | **Error esperado.** Agregue otra tarjeta con el número `humoneo-tc-0001` | "La tarjeta HUMONEO-TC-0001 ya está en este arreglo." (CARP-TAR-004) | [ ] OK [ ] Falla |
| 15.7 | A | **Error esperado.** Agregue una tarjeta `HUMONEO-TC-0009` con los dos saldos en `0` | "La tarjeta tiene que tener saldo en córdobas o en dólares." (CARP-TAR-005) | [ ] OK [ ] Falla |
| 15.8 | A | En la subgrilla, elimine la tarjeta 2. Actualice el arreglo | La tarjeta 3 pasa a **Orden** 2. **Saldo inicial** `511.21`, **Plazo** `8`; hay 8 cuotas y la última es de `63.00` | [ ] OK [ ] Falla |
| 15.9 | A | **Generar formato** y confirme. Abra el `.xlsx` | El archivo se llama `ARR-00xxxx.xlsx` (sin F-NIC). Están las 2 tarjetas con sus saldos, los totales, el tipo de cambio, "SI" en congelamiento, el plazo 8 y las 8 cuotas | [ ] OK [ ] Falla |
| 15.10 | A | **Error esperado.** Con el arreglo congelado, agregue una tarjeta | "Las tarjetas de este arreglo no se pueden agregar, cambiar ni quitar: está congelado o cerrado…" (CARP-TAR-002) | [ ] OK [ ] Falla |
| 15.11 | A | Adjunte el documento firmado (PDF, JPG o PNG) y pulse **Formalizar**. Confirme | Pasa a **Vigente**. El mensaje dice "Arreglo formalizado." **sin número**: un arreglo de tarjeta no lo tiene | [ ] OK [ ] Falla |
| 15.12 | A | Menú **Clientes y arreglos → Tarjetas en arreglos**. Busque `HUMONEO-TC-0003` | Aparece la tarjeta con su arreglo, el estado **Vigente** y el cliente | [ ] OK [ ] Falla |
| 15.13 | A | **Error esperado.** Cree un arreglo de **Préstamo** con el número `HUMONEO-TC-0001` | "El número HUMONEO-TC-0001 ya está registrado como tarjeta en otro arreglo. Revise el producto o el número." (CARP-ARR-032) | [ ] OK [ ] Falla |

Notas:

---

## Resumen de resultados

| Etapa | Tema | Pasos | OK | Falla | No aplica |
|---|---|---|---|---|---|
| 0 | Preparación y menús | 6 | | | |
| 1 | Correo entrante (y 1b) | 3 (+3) | | | |
| 2 | Tomar | 4 | | | |
| 3 | Cliente | 6 | | | |
| 4 | Responder y respuesta del cliente | 6 | | | |
| 5 | Reasignar | 4 | | | |
| 6 | Arreglo en Borrador | 8 | | | |
| 7 | Formato, congelar, desbloquear, documento firmado | 12 | | | |
| 8 | Formalizar | 7 | | | |
| 9 | Pago de cuota | 5 | | | |
| 10 | Gestos y finalizar | 7 | | | |
| 11 | Iniciar nueva, unir, reabrir | 12 | | | |
| 12 | Descartar, anular, reabrir arreglo, documento nuevo | 12 | | | |
| 13 | Supervisión | 7 | | | |
| 14 | Plantilla | 8 | | | |
| 15 | Arreglo de tarjeta (1.2.0) | 13 | | | |
| **Total** | | **120 (+3)** | | | |

### Fallas encontradas

| Paso | Código o Activity Id | Hora | Qué pasó |
|---|---|---|---|
| | | | |
| | | | |
| | | | |

### Correos enviados durante la prueba

Para control (todos entre direcciones de prueba y el buzón del área):

| Paso | De | A | Asunto |
|---|---|---|---|
| 1.1 | Dirección 1 | Buzón del área | `HUMO-NEO-01 Solicitud de arreglo de pago` |
| 1b.1 | Dirección 2 | Buzón del área | `HUMO-NEO-1B Consulta de saldo` (opcional) |
| 4.2 | Buzón del área | Dirección 1 | `RE: HUMO-NEO-01 ...` (respuesta del Oficial) |
| 4.4 | Dirección 1 | Buzón del área | `RE: RE: HUMO-NEO-01 ...` |
| 11.1 | Dirección 1 | Buzón del área | `RE: ... HUMO-NEO-01 ...` (a la finalizada) |
| 11.5 | Dirección 1 | Buzón del área | `HUMO-NEO-02 Otra consulta` |

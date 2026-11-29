# Tanda 5 de humo · 1.2.0, arreglo de tarjeta (2026-11-28, Dev)

`t10_humo_tc.py` corre el recorrido TC de punta a punta con datos ficticios HUMO TC, actuando como el Oficial de pruebas (User 8). No manda correos y no borra nada: los ids quedan en `estado.json`. La evidencia está en `evidencia/10_humo_tc.json`.

El formato generado (`evidencia/*.xlsx`) **no se versiona**: sale de la plantilla TC del entorno, que trae el correo real del área en el pie, y el repo es público (`.gitignore`).

**Resultado de la corrida del 2026-11-28: 28 de 28 pasos correctos.** El script marcó 27 de 28 porque la expectativa del paso 2 estaba mal escrita. Esperaba el mensaje de `CARP-GEN-013` sin el código, pero una Custom API lo devuelve con el código y es el JS del formulario el que lo quita al mostrarlo (`textoDeError`, comportamiento de 1.1.0). El rechazo y el texto fueron los correctos. La expectativa quedó corregida en el script; la evidencia se guardó tal como salió.

Qué cubre:

1. Alta TC sin tarjetas: dólares, saldo 0, sin plazo ni cuotas.
2. Generar sin tarjetas da `GEN-013`.
3. Tres tarjetas dan saldo 766.82, plazo 12 y 12 cuotas por día de pago (2026-12-10, 2027-01-05, …, 2027-11-05), con orden, código y dolarizado.
4. Rechazos:
   - `TAR-004`: número repetido en el arreglo;
   - `TAR-005`: saldos en 0;
   - `ARR-033`: cambiar el producto;
   - `ARR-032`: un préstamo con el número de una tarjeta.
5. Borrar una tarjeta renumera y recalcula (511.21, 8 cuotas).
6. El formato TC:
   - se llama `ARR-….xlsx`, sin prefijo;
   - celdas B15, E15, E25, E12, E8 y E10 correctas;
   - el arreglo queda congelado y sin provisional.
7. TC congelado:
   - agregar una tarjeta da `TAR-002`;
   - con el documento firmado, formalizar lo deja Vigente sin número de arreglo.
8. Un Vigente por tarjeta: formalizar otro TC con la misma tarjeta da `ARR-030` y nombra la tarjeta y el arreglo.
9. Regresión de préstamo: el formato sigue siendo `F-NIC-0000052-ARR-….xlsx`.

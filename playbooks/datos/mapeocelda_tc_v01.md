# Playbook: datos · mapeo de la TC v01 (sanic_carp_tbl_mapeocelda)

## 1. Identidad

```json
{
  "tipo_playbook": "datos",
  "version_skill": "0.3.0",
  "proyecto": "2026-003-control-arreglos-pago",
  "inventario": "9.2",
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

El mapeo sale de `diseno/09-arreglo-tarjetas.md` §4.4 (versión 1.2.0) sobre la plantilla `spikes/plantilla/ARP-TC_v01_borrador.xlsx` (hoja `ARP ESPECIAL`). Son las mismas celdas que prueban `BloqueTarjetasAceptacion` y `VersionPlantillaActualizarStepAceptacion`.

## 2. Qué se crea

```json
{
  "tipo": "datos",
  "tabla": "sanic_carp_tbl_mapeocelda",
  "clave": [
    "sanic_versionplantillaid",
    "sanic_hoja",
    "sanic_celda"
  ],
  "filas": [
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C4",
      "sanic_nombre": "ARP ESPECIAL!C4",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Fecha de formalizacion"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E4",
      "sanic_nombre": "ARP ESPECIAL!E4",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Oficial de arreglo"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C5",
      "sanic_nombre": "ARP ESPECIAL!C5",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Nombre del cliente"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E5",
      "sanic_nombre": "ARP ESPECIAL!E5",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Cedula del cliente"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C6",
      "sanic_nombre": "ARP ESPECIAL!C6",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Correo del cliente"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E6",
      "sanic_nombre": "ARP ESPECIAL!E6",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Celular del cliente"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C8",
      "sanic_nombre": "ARP ESPECIAL!C8",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Tipo de arreglo"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E8",
      "sanic_nombre": "ARP ESPECIAL!E8",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Congela cargos e intereses"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C9",
      "sanic_nombre": "ARP ESPECIAL!C9",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Saldo inicial"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E9",
      "sanic_nombre": "ARP ESPECIAL!E9",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Cuota mensual"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C10",
      "sanic_nombre": "ARP ESPECIAL!C10",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Dia de pago"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E10",
      "sanic_nombre": "ARP ESPECIAL!E10",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Plazo en cuotas"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C11",
      "sanic_nombre": "ARP ESPECIAL!C11",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Fecha de inicio"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E11",
      "sanic_nombre": "ARP ESPECIAL!E11",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Fecha de finalizacion"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E12",
      "sanic_nombre": "ARP ESPECIAL!E12",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Tipo de cambio"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E13",
      "sanic_nombre": "ARP ESPECIAL!E13",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Cuenta a debitar"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C27",
      "sanic_nombre": "ARP ESPECIAL!C27",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Valor simple"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Comentarios"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "A15",
      "sanic_nombre": "ARP ESPECIAL!A15",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Columna de bloque de tarjetas"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Tarjeta: orden"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      },
      "sanic_filasmaximas": 10
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "B15",
      "sanic_nombre": "ARP ESPECIAL!B15",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Columna de bloque de tarjetas"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Tarjeta: numero"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      },
      "sanic_filasmaximas": 10
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C15",
      "sanic_nombre": "ARP ESPECIAL!C15",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Columna de bloque de tarjetas"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Tarjeta: saldo en cordobas"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      },
      "sanic_filasmaximas": 10
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "D15",
      "sanic_nombre": "ARP ESPECIAL!D15",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Columna de bloque de tarjetas"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Tarjeta: saldo en dolares"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      },
      "sanic_filasmaximas": 10
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E15",
      "sanic_nombre": "ARP ESPECIAL!E15",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Columna de bloque de tarjetas"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Tarjeta: saldo dolarizado"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      },
      "sanic_filasmaximas": 10
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C25",
      "sanic_nombre": "ARP ESPECIAL!C25",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Total calculado"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Total: saldos en cordobas"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "D25",
      "sanic_nombre": "ARP ESPECIAL!D25",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Total calculado"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Total: saldos en dolares"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E25",
      "sanic_nombre": "ARP ESPECIAL!E25",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Total calculado"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Total: saldos dolarizados"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "A62",
      "sanic_nombre": "ARP ESPECIAL!A62",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Columna de bloque de cuotas"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Cuota: numero"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      },
      "sanic_filasmaximas": 48
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "B62",
      "sanic_nombre": "ARP ESPECIAL!B62",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Columna de bloque de cuotas"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Cuota: fecha de vencimiento"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      },
      "sanic_filasmaximas": 48
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C62",
      "sanic_nombre": "ARP ESPECIAL!C62",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Columna de bloque de cuotas"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Cuota: monto"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      },
      "sanic_filasmaximas": 48
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "D62",
      "sanic_nombre": "ARP ESPECIAL!D62",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Columna de bloque de cuotas"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Cuota: fecha de pago"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      },
      "sanic_filasmaximas": 48
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E62",
      "sanic_nombre": "ARP ESPECIAL!E62",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Columna de bloque de cuotas"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Cuota: monto pagado"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      },
      "sanic_filasmaximas": 48
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "C110",
      "sanic_nombre": "ARP ESPECIAL!C110",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Total calculado"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Total: montos de cuota"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    },
    {
      "sanic_versionplantillaid": {
        "lookup": {
          "tabla": "sanic_carp_tbl_versionplantilla",
          "clave": {
            "sanic_nombre": "v01",
            "sanic_producto": 159460002
          }
        }
      },
      "sanic_hoja": "ARP ESPECIAL",
      "sanic_celda": "E110",
      "sanic_nombre": "ARP ESPECIAL!E110",
      "sanic_tipo": {
        "choice": "sanic_carp_ch_tipomapeo",
        "etiqueta": "Total calculado"
      },
      "sanic_campo": {
        "choice": "sanic_carp_ch_campomapeable",
        "etiqueta": "Total: montos pagados"
      },
      "ownerid": {
        "lookup": {
          "tabla": "team",
          "clave": {
            "name": "Arreglos de Pago",
            "isdefault": true
          }
        }
      }
    }
  ]
}
```

- **32 filas:**
  - 17 valores simples;
  - el bloque de tarjetas (5 columnas, 10 filas desde la 15) y sus 3 totales;
  - el bloque de cuotas (5 columnas, 48 filas desde la 62) y sus 2 totales.
- **Lo que no se mapea:**
  - `numeroArreglo` y `montoAbonado`, porque en TC no existen y la publicación lo rechaza;
  - el número de producto, porque los números están en las tarjetas;
  - el detalle de pagos (filas 28 a 40), que está oculto (D-48).
- **El fondo de la plantilla queda como está:** el título, el pie con el correo del área y las fórmulas del detalle no se tocan.
- **La versión se busca por (producto, número):** es K-03 de 1.2.0. El producto va como el valor del choice, `159460002` (Tarjeta): la clave de un lookup de `datos.py` solo admite escalares.

## 3. Precondiciones

- La versión `v01` de Tarjeta existe en Borrador (`playbooks/datos/versionplantilla.md`).
- Los choices tienen las opciones de 1.2.0.

## 4. Cómo se construye

```
python3 herramientas/construir/datos.py playbooks/datos/mapeocelda_tc_v01.md
```

Después el jefe (o el administrador en Dev) publica la `v01` con el gesto Publicar.
- **Qué valida la publicación:** el mapeo según el producto, y genera una prueba con 10 tarjetas.
- **Qué no toca:** la `v07` de Préstamo sigue Vigente, porque hay una Vigente por producto (D-53).

## 5. Verificación

```
python3 herramientas/construir/datos.py playbooks/datos/mapeocelda_tc_v01.md --solo-verificar
```

`ya_existia` en las 32 filas. Publicada la versión, el mapeo ya no se modifica (`CARP-MAP-*`).

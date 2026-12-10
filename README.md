# Reservas de Hotel - Brisas del Este

## 1. Nombre y matrícula

- **Nombre:** Yariel Israel Nova Moreta
- **Matrícula:** 2025-0306

## 2. Descripción del programa

Aplicación de escritorio desarrollada en **C# (.NET Windows Forms)** para calcular el costo de las reservas del hotel "Brisas del Este", que tiene habitaciones numeradas del 101 al 120. Permite registrar el nombre del huésped, su teléfono, la habitación, el tipo de habitación y las noches de estadía, calcular el importe, el ITBIS y el total de cada reserva, y mostrar un resumen con la cantidad de reservas y los ingresos acumulados en formato de pesos dominicanos (`RD$ 0.00`). Todo funciona en un solo formulario y usa `ErrorProvider` para validar los campos y `MessageBox` para los mensajes de alerta.

## 3. Datos de entrada

- **Nombre del huésped:** `txtHuesped`.
- **Teléfono:** `txtTelefono`, 10 dígitos (se permiten guiones).
- **Habitación:** `txtHabitacion`, número entero de **101 a 120**.
- **Tipo de habitación:** `cboTipo`, con las opciones Sencilla, Doble y Suite.
- **Noches:** `txtNoches`, número entero de **1 a 30**.

Tarifas por noche (RD$): Sencilla 2,000 · Doble 3,200 · Suite 5,500.

## 4. Proceso

- **Registrar:** valida los datos y calcula:
  - `importe` = tarifa × noches.
  - `descuento` = 10 % del importe si la estadía es de **5 noches o más**.
  - `itbis` = 18 % del importe (ya con el descuento aplicado).
  - `total` = importe + ITBIS.

  Luego muestra el importe, el ITBIS y el total, actualiza el contador de reservas y el acumulador de ingresos, y desactiva el botón **Registrar**.
- **Nueva reserva:** limpia los campos, quita los errores del `ErrorProvider` y activa de nuevo **Registrar**, sin borrar el contador ni el acumulador.
- **Salir:** pide confirmación y cierra la aplicación.

**Constantes usadas:** `TARIFA_SENCILLA = 2000`, `TARIFA_DOBLE = 3200`, `TARIFA_SUITE = 5500`, `DESCUENTO = 0.10` e `ITBIS = 0.18`.

## 5. Salida

- **Importe de la reserva (`lblImporte`):** muestra `Importe`, `ITBIS` y `Total` de la reserva registrada.
- **Resumen (`lblResumen`):** cantidad de reservas e ingresos acumulados.
- **Validaciones (`errorProvider1`):** se muestra un ícono de error junto al campo inválido:

| Campo | Muestra error si |
|---|---|
| `txtHuesped` | Está vacío o contiene números o símbolos |
| `txtTelefono` | No tiene 10 dígitos (se permiten guiones) |
| `txtHabitacion` | No está entre 101 y 120 |
| `cboTipo` | No hay una opción seleccionada |
| `txtNoches` | No es un entero entre 1 y 30 |

- **Mensajes de alerta (`MessageBox`):**
  - **Error:** hay campos inválidos.
  - **Warning:** estadía de más de 15 noches, que requiere confirmación de gerencia.
  - **Question (Sí/No):** confirmar la reserva y salir.
  - **Information:** reserva registrada, con habitación y total.

### Caso de prueba

| Habitación | Tipo | Noches | Importe | ITBIS | Total |
|---|---|---|---|---|---|
| 101 | Sencilla | 2 | RD$ 4,000.00 | RD$ 720.00 | RD$ 4,720.00 |
| 105 | Doble | 5 | RD$ 14,400.00 | RD$ 2,592.00 | RD$ 16,992.00 |

Resultado acumulado: **2 reservas, ingresos RD$ 21,712.00**.

## 6. Capturas de pantalla del programa en ejecución

**Formulario al iniciar**

<img width="570" height="258" alt="image" src="https://github.com/user-attachments/assets/669c42b2-c5ed-44f1-9874-6c0cb72473ec" />


**Validaciones con ErrorProvider y mensaje de error**

<img width="705" height="319" alt="image" src="https://github.com/user-attachments/assets/73adc1f9-fdfc-4c92-98c3-f3a82f81dea6" />


**Reserva registrada (101 Sencilla, 2 noches)**

<img width="734" height="254" alt="image" src="https://github.com/user-attachments/assets/69540a8c-41d6-43c5-af4e-380e8e416aa4" />


**Resultado acumulado (2 reservas, RD$ 21,712.00)**

<img width="586" height="403" alt="image" src="https://github.com/user-attachments/assets/f1f27869-3969-434d-a0f0-eeeab46405cd" />


# CASO 2 – RESERVAS DE HOTEL


Christhopher peguero nolasco
2026-1511

## Descripción
Desarrollo de una aplicación de escritorio en C# utilizando Windows Forms para gestionar las reservas del Hotel Brisas del Este. El sistema permite registrar huéspedes, seleccionar habitaciones, calcular los costos de estadía y llevar un control de las reservas e ingresos.

## Datos de entrada
- Nombre del huésped.
- Número de teléfono.
- Número de habitación (101 al 120).
- Tipo de habitación (Sencilla, Doble o Suite).
- Cantidad de noches (1 a 30).

## Proceso
- Validación de los datos utilizando ErrorProvider.
- Cálculo del importe según la tarifa y cantidad de noches.
- Aplicación de un descuento del 10% a partir de 5 noches.
- Cálculo del ITBIS del 18%.
- Cálculo del total de la reserva.
- Actualización del contador de reservas y acumulador de ingresos.
- Confirmación de gerencia para estadías superiores a 15 noches.

## Salida
- Importe de la reserva.
- ITBIS correspondiente.
- Total a pagar.
- Cantidad de reservas registradas.
- Total de ingresos acumulados.
- Mensajes de error, advertencia, confirmación e información.


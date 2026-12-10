# examen_Prestamo_biscicleta-
Sistema de Préstamos de Biblioteca

## Información del estudiante
- Nombre: Jams Ismael Ramirez
- Matrícula: 2024-3966
- Maestro: Gamalier Reyes
- Asignatura:Programacion Basica

## Descripción del proyecto
Aplicación de escritorio desarrollada en C# con Windows Forms para registrar préstamos de libros, calcular fechas límite, procesar devoluciones y calcular la mora por retraso. La tarifa establecida es de RD$25 por cada día de retraso.

## Datos de entrada
- Nombre del estudiante.
- Código del libro (exactamente cuatro dígitos).
- Título del libro.
- Fecha del préstamo.
- Cantidad de días prestados (entre 1 y 15).
- Fecha de devolución.

## Proceso
1. Validar nombre, código, título y cantidad de días.
2. Calcular la fecha límite sumando los días prestados a la fecha del préstamo.
3. Registrar el préstamo y bloquear los campos de sus datos.
4. Verificar que la fecha de devolución no sea anterior a la fecha del préstamo.
5. Calcular los días de retraso: si la devolución supera la fecha límite, obtener la diferencia en días; de lo contrario, el retraso es cero.
6. Calcular la mora multiplicando los días de retraso por RD$25.
7. Solicitar confirmación de la devolución.
8. Si se confirma, sumar la mora al acumulador y limpiar los datos del préstamo, sin reiniciar la mora acumulada.

## Salida
- Fecha límite del préstamo.
- Días de retraso.
- Mora correspondiente a la devolución.
- Mora acumulada de todos los préstamos confirmados.
- Mensajes de validación, advertencia, confirmación e información.


## Capturas de pantalla
<img width="836" height="485" alt="prestamobiblioteca1" src="https://github.com/user-attachments/assets/d738e205-f97c-44e1-8071-935fc053ea16" />
<img width="794" height="455" alt="prestamo_biblioteca2" src="https://github.com/user-attachments/assets/66980511-23ab-4af6-9934-1ddefb5ca678" />
<img width="736" height="434" alt="prestamobiblioteca3" src="https://github.com/user-attachments/assets/346ff248-cc1f-4d17-9dcb-6ed508fa722d" />








- C#
- .NET 8
- Windows Forms
- Visual Studio
- ErrorProvider
- MessageBox

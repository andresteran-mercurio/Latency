# Latency - aplicación TCP sencilla

Aplicación cliente-servidor en .NET 8 que permite escribir una palabra o frase, recibir una respuesta y medir el tiempo completo de ida y vuelta por TCP.

## Visual Studio

1. Abra `Latency.sln`.
2. Presione `Ctrl+F5`.
3. Escriba un mensaje y presione Enter.
4. Escriba `salir` para terminar.

Ejemplo:

```text
Usted: arquitectura
Servidor: RESPUESTA: arquitectura
Tiempo: 0.090000 ms (90.000 µs)
Menor a 1 ms: SÍ
```

## PowerShell

```powershell
./run.ps1
```

Cada medición se guarda automáticamente en `logs/latency.log`.

El código completo está en un solo archivo: `Program.cs`.

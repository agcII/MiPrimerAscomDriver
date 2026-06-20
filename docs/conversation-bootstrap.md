# Bootstrap de conversacion - origen del proyecto

> Extracto resumido (no verbatim) de la sesion de IA en la que se creo este
> proyecto. Sirve como complemento al `HANDOFF.md` para entender **el porque** de
> las decisiones, no solo el QUE. Lee primero `HANDOFF.md`; este archivo aporta
> el historial humano.

## Turno 1 - Pregunta inicial del usuario
> "Quiero hacer un nuevo proyecto, un driver ASCOM con el IDE Rider, que debo
> hacer?"

Respuesta de la IA (resumen):
- Hay que instalar ASCOM Platform 6.6+ y el Developer Pack de .NET Framework 4.8.
- Las plantillas oficiales de ASCOM solo se integran con Visual Studio; en Rider
  toca o usar VS para generar el esqueleto y luego abrirlo en Rider, o
  scaffoldear a mano.
- Decisiones de diseño previas: tipo de dispositivo, modelo de hospedaje
  (Local Server vs In-Process), y si soportar Alpaca.
- Estructura tipica de carpetas/archivos de un driver ASCOM.

## Turno 2 - Aclaracion del usuario
> "No tengo claro que es mejor, a que te refieres cuando dices en este workspace?"

Respuesta (resumen):
- "Este workspace" era `E:/proj/RiderProjects/MiPlugin` (un plugin de N.I.N.A.
  que el usuario ya tenia abierto). El driver ASCOM es independiente y conviene
  hacerlo en carpeta/solucion aparte.
- Comparativa Local Server vs In-Process: el primero es lo recomendado hoy (mas
  aislamiento, soporta varios clientes simultaneos, un solo .exe para 32 y 64
  bits, puede exponer varios drivers), pero In-Process es mas simple para
  empezar y aprender.
- La IA pregunto: dispositivo, solucion separada o no, Local Server o
  In-Process, hardware real o simulado.

## Turno 3 - Decisiones del usuario
> "Es mi primer driver provare con In-Process DLL, quiero exponer un Focuser,
> quiero una solucion nueva aparte, si quiero controlar un hardware real de un
> enfocador programado en una Teensy 4.1 con PlatformIO"

Decisiones registradas:
- Tipo: **In-Process COM DLL**.
- Interfaz: **IFocuserV3**.
- Solucion **nueva, separada** del plugin de N.I.N.A.
- Hardware real: Teensy 4.1 / PlatformIO via USB-CDC.

La IA confirmo plan, propuso ruta `E:/proj/RiderProjects/MiFocuserAscom`,
ProgId `ASCOM.MiFocuser.Focuser`, nombre visible `Mi Focuser Teensy`, y
protocolo serie ASCII simple (`M/P/S/H/T/X` con respuestas en una linea).

## Turno 4 - Confirmacion del usuario
> "Todo correcto, ejecuto Rider como usuario normal. Añade al proyecto cuando lo
> crees por si es necesario un resumen de todo para darselo a la nueva sesion de
> esta IA"

Asunciones tomadas por la IA:
- Sin sensor de temperatura inicialmente (`TempCompAvailable=false`, pero el
  driver intenta leer `T`; si responde `NA` queda desactivado).
- 115200 baudios.
- **`RegisterForComInterop=false`** en el .csproj porque Rider corre como
  usuario normal; el registro lo hace `register.bat` como Administrador.

Archivos creados (12 archivos):
- `MiFocuserAscom.sln`
- `MiFocuserAscom/MiFocuserAscom.csproj`
- `MiFocuserAscom/Driver.cs` + `Driver.IAscomDriver.cs` + `Driver.IFocuserV3.cs`
  (partial class para mantener cada parte legible)
- `MiFocuserAscom/SerialLink.cs` (thread-safe wrapper de SerialPort)
- `MiFocuserAscom/SetupDialogForm.cs/.Designer.cs/.resx`
- `MiFocuserAscom/Properties/AssemblyInfo.cs`
- `register.bat`, `unregister.bat`
- `HANDOFF.md` (resumen tecnico persistente)

## Turno 5 - Error de compilacion
El usuario pego el log de MSBuild con este error:
```
Driver.IAscomDriver.cs(47,32): Error CS0234 : El tipo o el nombre del espacio
de nombres 'ActionNotImplementedException' no existe en el espacio de nombres
'ASCOM'
```
Acompañado de la warning `MSB3277` por conflicto entre
`ASCOM.Exceptions v1.1.0.0` (de `Platform55\`) y `v6.0.0.0` (de `Platform\`).

**Diagnostico de la IA**: los `HintPath` originales apuntaban a
`Common Files\ASCOM\Interface\` y `Common Files\ASCOM\.NET\` para
DeviceInterfaces y Exceptions, pero en la maquina del usuario las DLLs viven
en `C:\Program Files (x86)\ASCOM\Developer\Components\Platform\`. Al no
existir los HintPath, MSBuild resolvio por nombre y se trajo la version v1.1
antigua del Platform55, que no contiene las excepciones nuevas.

**Fix aplicado** (al .csproj, via PowerShell porque esta fuera del workspace):
- HintPath de `ASCOM.DeviceInterfaces` ->
  `C:\Program Files (x86)\ASCOM\Developer\Components\Platform\ASCOM.DeviceInterfaces.dll`
- HintPath de `ASCOM.Exceptions` ->
  `C:\Program Files (x86)\ASCOM\Developer\Components\Platform\ASCOM.Exceptions.dll`
- `Include` cualificado con `Version=6.0.0.0` + `SpecificVersion=True` en
  ambas referencias, para impedir el fallback a v1.1.
- `ASCOM.Utilities` ya estaba bien en `Common Files\ASCOM\.NET\`.

## Turno 6 - Pregunta sobre traspaso de contexto
> "como puedo pasar este contexto y sesion que tenemos aqui al otro proyecto
> para el driver Ascom"

Respuesta (resumen):
- Cada workspace tiene su propio chat y su propio indice; abrir el otro
  proyecto inicia sesion vacia.
- El puente persistente es `HANDOFF.md`. Primer prompt sugerido:
  *"Lee `HANDOFF.md` y resume el estado antes de tocar nada"*.
- Opcionalmente, copiar la conversacion (este archivo) y mencionarla en el
  primer prompt para el contexto "humano" / historial de decisiones.

El `HANDOFF.md` se actualizo con las rutas reales verificadas y con una
seccion 10 dedicada a como arrancar una nueva sesion de IA.

## Turno 7 - Estado actual
> "extrae el texto del chat para la otra sesion, y el programa ha compilado
> correctamente"

- **Build OK** despues del fix de HintPath / SpecificVersion.
- Generado este archivo (`docs/conversation-bootstrap.md`).

## Que falta hacer (sigue valido)

1. Registrar la DLL con `register.bat` como Administrador y verificar que el
   driver aparece en el ASCOM Chooser.
2. Validar con **Conform Universal** (descarga oficial ASCOM).
3. Escribir la firmware de la Teensy 4.1 en PlatformIO implementando el
   protocolo de la seccion 3 del HANDOFF.
4. Prueba real desde N.I.N.A. Equipment > Focuser > ASCOM > Mi Focuser Teensy.

## Como usar este archivo en una nueva sesion de IA

Primer mensaje sugerido en la nueva sesion (workspace `MiFocuserAscom`):

> Antes de proponer nada, lee `HANDOFF.md` (estado tecnico) y
> `docs/conversation-bootstrap.md` (historial de decisiones de la sesion
> anterior). Resumeme lo entendido y espera confirmacion antes de tocar codigo.

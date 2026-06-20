# Mi Focuser Teensy - ASCOM Driver - Handoff

Documento de contexto para retomar el trabajo en otra sesion de IA o por el propio
desarrollador. Resume QUE es este proyecto, COMO esta montado y QUE falta por hacer.

> **Lee este documento entero antes de tocar nada.** En la seccion 10 hay
> instrucciones especificas para una nueva sesion de IA.

## 1. Objetivo

Driver ASCOM **IFocuserV3 In-Process (DLL COM)** que controla un enfocador casero
basado en una **Teensy 4.1** programada con **PlatformIO** sobre Arduino framework.
La comunicacion PC <-> Teensy es por **USB-CDC** (puerto serie virtual) con un
protocolo ASCII de lineas terminadas en `\n`.

Cliente principal previsto: **N.I.N.A.** (y cualquier otro cliente ASCOM como
SharpCap, APT, PHD2, etc.).

## 2. Decisiones de diseño tomadas

| Tema | Decision |
|---|---|
| Tipo de driver | In-Process COM DLL (no Local Server) |
| Framework | .NET Framework 4.8 |
| Interfaz ASCOM | `IFocuserV3` (namespace `ASCOM.DeviceInterface`) |
| ProgId | `ASCOM.MiFocuser.Focuser` |
| AssemblyName | `ASCOM.MiFocuser.Focuser` |
| RootNamespace | `ASCOM.MiFocuser` |
| GUID de clase | `F4B6A0F1-7C3E-4A2D-9B5C-1E8A3D2F5B6C` |
| GUID assembly | `a1b2c3d4-5e6f-7a8b-9c0d-1e2f3a4b5c6d` |
| `RegisterForComInterop` | `false` (Rider corre como usuario normal, registro manual) |
| Baudios por defecto | 115200 |
| Sensor temperatura | NO (TempCompAvailable = false). Driver intenta leer `T`; si responde `NA` queda desactivado |

## 3. Protocolo serie (PC -> Teensy)

Todos los comandos terminan en `\n`. Todas las respuestas terminan en `\n`.

| Accion ASCOM | Comando | Respuesta esperada |
|---|---|---|
| Mover a posicion absoluta N | `M<N>` | `OK` |
| Leer posicion actual | `P` | `<N>` (entero) |
| ¿En movimiento? | `S` | `0` parado, `1` moviendose |
| Parar (Halt) | `H` | `OK` |
| Leer temperatura | `T` | `<float>` o `NA` si no hay sensor |
| Leer paso maximo (MaxStep) | `X` | `<N>` (entero) |

El driver consulta `X` al conectar para cachear `MaxStep`. Si falla, usa `100000`.

## 4. Estructura del proyecto

```
MiFocuserAscom/
├─ MiFocuserAscom.sln           <- incluye carpeta virtual "Solution Items" con los .bat
├─ register.bat                 <- regasm 32+64 bits, autoeleva a Admin via UAC
├─ unregister.bat               <- contraparte de register.bat
├─ HANDOFF.md                   <- este documento
├─ docs/conversation-bootstrap.md
├─ .idea/.idea.MiFocuserAscom/.idea/runConfigurations/
│  ├─ Register_ASCOM_driver.xml   <- Run Config compartida de Rider (Shell Script)
│  └─ Unregister_ASCOM_driver.xml
└─ MiFocuserAscom/
   ├─ MiFocuserAscom.csproj   <- .NET Framework 4.8, old-style csproj
   ├─ Driver.cs               <- partial class Focuser: COM reg + Profile + Dispose
   ├─ Driver.IAscomDriver.cs  <- partial: Connected, Description, SetupDialog, etc.
   ├─ Driver.IFocuserV3.cs    <- partial: Move, Position, Halt, IsMoving, etc.
   ├─ SerialLink.cs           <- wrapper de System.IO.Ports.SerialPort, thread-safe
   ├─ SetupDialogForm.cs      <- WinForms config (puerto, baudios, trace)
   ├─ SetupDialogForm.Designer.cs
   ├─ SetupDialogForm.resx
   └─ Properties/AssemblyInfo.cs
```

## 5. Compilar y registrar (Rider como usuario normal)

1. Abrir `MiFocuserAscom.sln` en Rider.
2. Build > Build Solution (configuracion Debug, AnyCPU).
3. Salida: `MiFocuserAscom/bin/Debug/ASCOM.MiFocuser.Focuser.dll`.
4. Lanzar la Run Configuration **"Register ASCOM driver"** (boton verde en la
   barra de Rider) o, en su defecto, doble-clic en `register.bat`. El .bat se
   autoeleva a Admin via UAC y reporta los `errorlevel` de cada `RegAsm` y un
   OK/ERROR final. Esto:
   - Hace `RegAsm /codebase` -> registra la DLL como COM en HKCR.
   - Llama al `[ComRegisterFunction]` del driver, que registra el ProgId
     `ASCOM.MiFocuser.Focuser` en el **ASCOM Profile** (categoria `Focuser`).
5. Tras esto, el driver aparece en el **ASCOM Chooser** (categoria Focuser) con
   el nombre `Mi Focuser Teensy`.

Para desinstalar: Run Config **"Unregister ASCOM driver"** o `unregister.bat`
(mismo mecanismo de autoelevacion).

## 6. Validacion

- **Conform Universal** (herramienta oficial ASCOM) sobre el driver: debe pasar
  todos los tests obligatorios de `IFocuserV3`.
- Prueba real: abrir N.I.N.A. -> Equipment -> Focuser -> ASCOM -> elegir
  "Mi Focuser Teensy" -> Setup -> seleccionar puerto -> Connect -> probar Move.

## 7. Dependencias externas (rutas REALES verificadas en la maquina de desarrollo)

ASCOM Platform 6.6+ instalada. El `.csproj` usa estos `HintPath` absolutos con
`SpecificVersion=True` para evitar que MSBuild caiga en versiones antiguas:

- `ASCOM.DeviceInterfaces` v6.0.0.0 ->
  `C:\Program Files (x86)\ASCOM\Developer\Components\Platform\ASCOM.DeviceInterfaces.dll`
- `ASCOM.Exceptions` v6.0.0.0 ->
  `C:\Program Files (x86)\ASCOM\Developer\Components\Platform\ASCOM.Exceptions.dll`
- `ASCOM.Utilities` ->
  `C:\Program Files (x86)\Common Files\ASCOM\.NET\ASCOM.Utilities.dll`

**Trampa conocida**: existe tambien una `ASCOM.Exceptions.dll` v1.1 en
`C:\Program Files (x86)\ASCOM\Developer\Components\Platform55\`. Esa NO sirve
(le faltan tipos como `ActionNotImplementedException`). Por eso el csproj usa
`Include` con version cualificada + `SpecificVersion=True`.

Tambien hace falta el .NET Framework 4.8 Developer Pack y permisos de Admin
SOLO para regasm (resueltos via autoelevacion del .bat).

## 8. Pendiente / mejoras razonables

- [ ] Firmware de la Teensy 4.1 con PlatformIO implementando el protocolo de la seccion 3.
- [ ] Ejecutar Conform Universal y arreglar incidencias.
- [ ] Añadir soporte real de temperatura (cambiar `TempCompAvailable` a configurable).
- [ ] Reintentos / reconexion automatica en `SerialLink` si la Teensy se desconecta.
- [ ] Instalador (Inno Setup) que copie la DLL y haga el regasm sin BAT.
- [ ] Build multi-plataforma x86/x64 explicito si fuera necesario (ahora AnyCPU).

## 9. Notas tecnicas

- El driver es In-Process: NO hay `.exe` host, solo una DLL que el cliente carga.
- `RegisterForComInterop` esta en `false` a proposito; no lo cambies salvo que el
  usuario empiece a ejecutar Rider/MSBuild como Admin.
- `Focuser` es `partial class` dividida en 3 archivos para mantener cada parte legible.
- No usar `using ASCOM;` global: las excepciones ASCOM se referencian
  cualificadas (`ASCOM.NotConnectedException`, etc.) para evitar colision con el
  propio namespace `ASCOM.MiFocuser`.
- Run Configurations de Rider para registrar/desregistrar el driver estan en
  `.idea/.idea.MiFocuserAscom/.idea/runConfigurations/*.xml` (shared, NO en
  `workspace.xml`), por lo que se versionan con el repo cuando se inicie Git.
- Los `.bat` son visibles en Rider via Solution Explorer dentro de la carpeta
  virtual "Solution Items" del `.sln` (no estan en el `.csproj`).

## 10. Como arrancar una nueva sesion de IA en este proyecto

1. Abrir Rider con la carpeta `E:/proj/RiderProjects/MiFocuserAscom` como
   workspace (NO el de `MiPlugin`, que es otro proyecto distinto).
2. En el primer mensaje a la IA, indicarle textualmente:
   > "Lee `HANDOFF.md` en la raiz del workspace y resumeme el estado antes de
   > proponer cambios. Es un driver ASCOM IFocuserV3 In-Process para una Teensy
   > 4.1; las decisiones de diseño, el protocolo serie, las rutas de las DLLs y
   > los pendientes estan ahi."
3. Pedir confirmacion de lo entendido antes de seguir.
4. Si hay nuevos errores de build, pegarle el log completo de MSBuild.
5. Mantener este `HANDOFF.md` actualizado: cuando se tome una decision nueva o
   se resuelva un problema, añadirlo a la seccion correspondiente.

# Mi Focuser Teensy - ASCOM Driver

Driver ASCOM `IFocuserV3` **In-Process (COM DLL)** para controlar un enfocador casero basado en **Teensy 4.1** (PlatformIO), con comunicación por puerto serie virtual USB-CDC.

## Estado actual

- Proyecto base creado y compilando en entorno Rider (`.NET Framework 4.8`, C# 7.3, WinForms clásico).
- Identidad ASCOM definida:
  - `ProgId`: `ASCOM.MiFocuser.Focuser`
  - Nombre visible: `Mi Focuser Teensy`
  - Interfaz: `ASCOM.DeviceInterface.IFocuserV3`
- Flujo de registro/desregistro preparado con `register.bat` y `unregister.bat` (con autoelevación para `RegAsm`).

## Protocolo serie (PC -> Teensy)

Comandos y respuestas por línea (`\n`):

- `M<N>` -> `OK` (mover a posición absoluta)
- `P` -> `<N>` (posición actual)
- `S` -> `0|1` (estado en movimiento)
- `H` -> `OK` (halt)
- `T` -> `<float>` o `NA` (temperatura)
- `X` -> `<N>` (MaxStep)
- `I` -> `<N>` (MaxIncrement)
- `C` -> `0|1` (estado TempComp)
- `C0` / `C1` -> `OK` (desactivar/activar TempComp)
- `CLIENT <name>` -> `OK` (identifica cliente/sesion en firmware)
- `BYE` -> `OK` (cierre de sesion)
- `Q` -> `0|1,<name>` (estado de sesion y cliente)

Si la lectura de `X` falla al conectar, el driver usa `100000` como valor de respaldo.

El soporte de compensación de temperatura es configurable en `Setup`:

- `Firmware soporta TempComp`: habilita/deshabilita esta capacidad en el driver.
- `Activar compensacion`: estado inicial que el driver intentará aplicar al conectar.

## Estructura del proyecto

```text
MiFocuserAscom/
├─ MiFocuserAscom.sln
├─ HANDOFF.md
├─ README.md
├─ register.bat
├─ unregister.bat
├─ docs/
│  └─ conversation-bootstrap.md
└─ MiFocuserAscom/
   ├─ MiFocuserAscom.csproj
   ├─ Driver.cs
   ├─ Driver.IAscomDriver.cs
   ├─ Driver.IFocuserV3.cs
   ├─ SerialLink.cs
   ├─ SetupDialogForm.cs
   ├─ SetupDialogForm.Designer.cs
   ├─ SetupDialogForm.resx
   └─ Properties/
      └─ AssemblyInfo.cs
```

## Requisitos

- Windows con **ASCOM Platform 6.6+**.
- **.NET Framework 4.8 Developer Pack**.
- Rider o MSBuild compatible con proyectos `.NET Framework` clásicos.

Referencias ASCOM esperadas (configuradas en el `.csproj`):

- `C:\Program Files (x86)\ASCOM\Developer\Components\Platform\ASCOM.DeviceInterfaces.dll`
- `C:\Program Files (x86)\ASCOM\Developer\Components\Platform\ASCOM.Exceptions.dll`
- `C:\Program Files (x86)\Common Files\ASCOM\.NET\ASCOM.Utilities.dll`

## Build y registro

1. Abrir `MiFocuserAscom.sln` en Rider.
2. Compilar en `Debug | AnyCPU`.
3. Ejecutar `register.bat` (o la Run Configuration equivalente de Rider) para registrar COM/ASCOM.
4. Verificar en ASCOM Chooser que aparece `Mi Focuser Teensy` en categoría `Focuser`.

Para desregistrar: `unregister.bat`.

### Instalador EXE (Inno Setup)

Se incluye script listo en:

- `installer/MiFocuserAscom.iss`

Requisitos:

- Instalar Inno Setup desde `https://jrsoftware.org/isinfo.php`.

Uso:

1. Compilar el driver en `Debug` para generar `MiFocuserAscom/bin/Debug/ASCOM.MiFocuser.Focuser.dll`.
2. Abrir `installer/MiFocuserAscom.iss` con Inno Setup.
3. Compilar el script (`Build -> Compile`).
4. Se generará `MiFocuserAscom-Setup.exe` en la carpeta `installer`.

El instalador:

- Copia la DLL del driver y `README.md` a `Program Files\MiFocuserAscom`.
- Registra COM en 32/64 bits con `RegAsm /codebase` durante la instalación.
- Ejecuta `RegAsm /unregister` en 32/64 bits durante la desinstalación.
- Usa explícitamente `RegAsm` de `.NET Framework 4.x` desde:
  - `C:\Windows\Microsoft.NET\Framework\v4.0.30319\RegAsm.exe`
  - `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe`

## Validación recomendada

- Ejecutar **Conform Universal** para cumplimiento de `IFocuserV3`.
- Prueba real en N.I.N.A. (Equipment -> Focuser -> ASCOM -> `Mi Focuser Teensy`).

## Cobertura ASCOM implementada (IFocuserV3)

Implementado en driver:

- Estado y conexión: `Connected` / `Link`.
- Capacidades y movimiento: `Absolute`, `Move()`, `Halt()`, `Position`, `IsMoving`, `MaxStep`, `MaxIncrement`.
- Temperatura: `Temperature` (si firmware responde `NA`, el driver reporta propiedad no implementada).
- Compensación térmica: `TempCompAvailable`, `TempComp`.
- Metadatos: `Name`, `Description`, `DriverInfo`, `DriverVersion`, `InterfaceVersion`.
- Extensiones ASCOM de comando: `CommandString`, `CommandBool`, `CommandBlind` en modo `Raw=true` y acción `SerialRaw` en `SupportedActions`.

No implementado por diseño (sin soporte específico de firmware/protocolo):

- `StepSize` (el protocolo actual no expone tamaño de paso físico calibrado).
- `Action` distinta de `SerialRaw`.
- `Command*` con `Raw=false`.

## Archivos de contexto

- `HANDOFF.md`: estado técnico detallado y decisiones vigentes.
- `docs/conversation-bootstrap.md`: resumen del historial de decisiones que originaron el proyecto.

## Principales ya efectuados

- Se ha usado una Teensy 4.1 con pantalla TFT para control simulado de motor/pasos (actualmente hay firmware base de simulación).
- Ejecutar Conform y corregir incidencias.
- Soporte de temperatura añadido.
- Reconexión/reintentos automáticos en `SerialLink`.
- Instalador Inno Setup para despliegue.

## Firmware Teensy (protocolo simple)

Se añadió un firmware base en:

- `firmware/teensy41-simple-protocol/teensy41-simple-protocol.ino`

Este firmware implementa el protocolo esperado por el driver ASCOM:

- `M<N>` -> `OK` (si el salto supera `MaxIncrement`, responde `ERR`)
- `P` -> `<N>`
- `S` -> `0|1`
- `H` -> `OK`
- `T` -> `<float>`
- `X` -> `<N>` (`MaxStep`)
- `I` -> `<N>` (`MaxIncrement`)
- `C` -> `0|1` (estado TempComp)
- `C0` / `C1` -> `OK` (desactivar/activar TempComp)
- `CLIENT <name>` -> `OK` (identificacion de cliente/sesion)
- `BYE` -> `OK` (fin de sesion)
- `Q` -> `0|1,<name>` (estado de sesion actual)

Notas:

- Es un firmware de arranque para validar comunicación USB-CDC con N.I.N.A./ASCOM.
- El movimiento está simulado por software (`currentPosition` hacia `targetPosition`).
- Para uso real del enfocador, hay que sustituir `processMotion()` por control de motor (step/dir, finales de carrera, homing, etc.).

## Preparación para primer commit y GitHub

Ya se añadió `.gitignore` para excluir artefactos temporales/compilación y conservar configuración compartida de ejecución de Rider.

Pasos sugeridos:

```powershell
git init
git add .
git commit -m "chore: bootstrap proyecto ASCOM MiFocuser"
git branch -M main
git remote add origin <URL_DEL_REPO_GITHUB>
git push -u origin main
```

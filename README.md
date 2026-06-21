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

Si la lectura de `X` falla al conectar, el driver usa `100000` como valor de respaldo.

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

## Validación recomendada

- Ejecutar **Conform Universal** para cumplimiento de `IFocuserV3`.
- Prueba real en N.I.N.A. (Equipment -> Focuser -> ASCOM -> `Mi Focuser Teensy`).

## Archivos de contexto

- `HANDOFF.md`: estado técnico detallado y decisiones vigentes.
- `docs/conversation-bootstrap.md`: resumen del historial de decisiones que originaron el proyecto.

## Pendientes principales

- Ajustar firmware Teensy 4.1 a control real de motor/pasos (actualmente hay firmware base de simulación).
- Ejecutar Conform y corregir incidencias.
- Soporte real/configurable de temperatura.
- Reconexión/reintentos automáticos en `SerialLink`.
- Instalador (por ejemplo Inno Setup) para despliegue.

## Firmware Teensy (protocolo simple)

Se añadió un firmware base en:

- `firmware/teensy41-simple-protocol/teensy41-simple-protocol.ino`

Este firmware implementa el protocolo mínimo esperado por el driver ASCOM:

- `M<N>` -> `OK`
- `P` -> `<N>`
- `S` -> `0|1`
- `H` -> `OK`
- `T` -> `NA`
- `X` -> `100000`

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

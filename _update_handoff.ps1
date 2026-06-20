$path = Join-Path (Split-Path -Parent $MyInvocation.MyCommand.Path) 'HANDOFF.md'
$c = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
$c = $c.Replace("`r`n", "`n")
function N([string]$s) { return $s.Replace("`r`n", "`n") }

$old1 = N (@'
├─ MiFocuserAscom.sln
├─ register.bat               <- regasm (ejecutar como Admin)
├─ unregister.bat
├─ HANDOFF.md                 <- este documento
└─ MiFocuserAscom/
'@)
$new1 = N (@'
├─ MiFocuserAscom.sln           <- incluye carpeta virtual "Solution Items" con los .bat
├─ register.bat                 <- regasm 32+64 bits, autoeleva a Admin via UAC
├─ unregister.bat               <- contraparte de register.bat
├─ HANDOFF.md                   <- este documento
├─ docs/conversation-bootstrap.md
├─ .idea/.idea.MiFocuserAscom/.idea/runConfigurations/
│  ├─ Register_ASCOM_driver.xml   <- Run Config compartida de Rider (Shell Script)
│  └─ Unregister_ASCOM_driver.xml
└─ MiFocuserAscom/
'@)
if (-not $c.Contains($old1)) { throw 'old1 no encontrado' }
$c = $c.Replace($old1, $new1)

$old2 = N (@'
1. Abrir `MiFocuserAscom.sln` en Rider.
2. Build > Build Solution (configuracion Debug, AnyCPU).
3. Salida: `MiFocuserAscom/bin/Debug/ASCOM.MiFocuser.Focuser.dll`.
4. Abrir `cmd` o PowerShell **Como administrador** en la raiz del proyecto.
5. Ejecutar `register.bat` (registra en 32 y 64 bits). Esto:
   - Hace `RegAsm /codebase` -> registra la DLL como COM en HKCR.
   - Llama al `[ComRegisterFunction]` del driver, que registra el ProgId
     `ASCOM.MiFocuser.Focuser` en el **ASCOM Profile** (categoria `Focuser`).
6. Tras esto, el driver aparece en el **ASCOM Chooser** (categoria Focuser) con
   el nombre `Mi Focuser Teensy`.

Para desinstalar: `unregister.bat` como admin.
'@)
$new2 = N (@'
1. Abrir `MiFocuserAscom.sln` en Rider.
2. Build > Build Solution (configuracion Debug, AnyCPU).
3. Salida: `MiFocuserAscom/bin/Debug/ASCOM.MiFocuser.Focuser.dll`.
4. Lanzar la Run Configuration **"Register ASCOM driver"** (boton verde en
   la barra de Rider) o, en su defecto, doble-clic en `register.bat`. El .bat
   se autoeleva a Admin via UAC y reporta los `errorlevel` de cada `RegAsm`
   y un OK/ERROR final. Esto:
   - Hace `RegAsm /codebase` -> registra la DLL como COM en HKCR.
   - Llama al `[ComRegisterFunction]` del driver, que registra el ProgId
     `ASCOM.MiFocuser.Focuser` en el **ASCOM Profile** (categoria `Focuser`).
5. Tras esto, el driver aparece en el **ASCOM Chooser** (categoria Focuser) con
   el nombre `Mi Focuser Teensy`.

Para desinstalar: Run Config **"Unregister ASCOM driver"** o `unregister.bat`
(mismo mecanismo de autoelevacion).
'@)
if (-not $c.Contains($old2)) { throw 'old2 no encontrado' }
$c = $c.Replace($old2, $new2)

$old3 = N (@'
- No usar `using ASCOM;` global: las excepciones ASCOM se referencian
  cualificadas (`ASCOM.NotConnectedException`, etc.) para evitar colision con el
  propio namespace `ASCOM.MiFocuser`.
'@)
$new3 = N (@'
- No usar `using ASCOM;` global: las excepciones ASCOM se referencian
  cualificadas (`ASCOM.NotConnectedException`, etc.) para evitar colision con el
  propio namespace `ASCOM.MiFocuser`.
- Run Configurations de Rider para registrar/desregistrar el driver estan en
  `.idea/.idea.MiFocuserAscom/.idea/runConfigurations/*.xml` (shared, NO en
  `workspace.xml`), por lo que se versionan con el repo cuando se inicie Git.
- Los `.bat` son visibles en Rider via Solution Explorer dentro de la carpeta
  virtual "Solution Items" del `.sln` (no estan en el `.csproj`).
'@)
if (-not $c.Contains($old3)) { throw 'old3 no encontrado' }
$c = $c.Replace($old3, $new3)

$c = $c.Replace("`n", "`r`n")
[System.IO.File]::WriteAllText($path, $c, (New-Object System.Text.UTF8Encoding($false)))
Write-Host "HANDOFF.md actualizado OK"

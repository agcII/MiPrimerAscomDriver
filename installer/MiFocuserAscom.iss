; Inno Setup script for MiFocuser ASCOM driver

#define AppName "Mi Focuser ASCOM Driver"
#define AppVersion "0.1.0"
#define AppPublisher "MiFocuser"
#define DriverDllName "ASCOM.MiFocuser.Focuser.dll"

[Setup]
AppId={{B5B289B7-25D2-4D59-A22D-EE6E1681C09C}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\MiFocuserAscom
DefaultGroupName=MiFocuser ASCOM
OutputDir=.
OutputBaseFilename=MiFocuserAscom-Setup
Compression=lzma
SolidCompression=yes
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64compatible
WizardStyle=modern

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[Files]
Source: "..\MiFocuserAscom\bin\Debug\{#DriverDllName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\README.md"; DestDir: "{app}"; Flags: ignoreversion

[Run]
Filename: "{win}\Microsoft.NET\Framework\v4.0.30319\RegAsm.exe"; Parameters: """{app}\{#DriverDllName}"" /codebase"; Flags: runhidden waituntilterminated
Filename: "{win}\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe"; Parameters: """{app}\{#DriverDllName}"" /codebase"; Flags: runhidden waituntilterminated; Check: IsWin64

[UninstallRun]
Filename: "{win}\Microsoft.NET\Framework\v4.0.30319\RegAsm.exe"; Parameters: """{app}\{#DriverDllName}"" /unregister"; Flags: runhidden waituntilterminated; RunOnceId: "MiFocuser_Unreg_x86"
Filename: "{win}\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe"; Parameters: """{app}\{#DriverDllName}"" /unregister"; Flags: runhidden waituntilterminated; Check: IsWin64; RunOnceId: "MiFocuser_Unreg_x64"

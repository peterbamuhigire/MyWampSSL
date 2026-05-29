; Inno Setup script for WAMP SSL Automator
; Build with: ISCC.exe /DMyAppVersion=1.0.0 installer\MyWampSSL.iss
; Expects the self-contained single-file publish output to already exist at:
;   bin\Release\net8.0-windows\win-x64\publish\MyWampSSL.exe
;
; Produces: installer\Output\MyWampSSL-Setup-<version>.exe

#ifndef MyAppVersion
  #define MyAppVersion "0.0.0"
#endif

#define MyAppName "WAMP SSL Automator"
#define MyAppPublisher "Peter Bamuhigire"
#define MyAppURL "https://github.com/peterbamuhigire/MyWampSSL"
#define MyAppExeName "MyWampSSL.exe"
#define MyPublishDir "..\bin\Release\net8.0-windows\win-x64\publish"

[Setup]
; A fixed AppId keeps upgrades/uninstall consistent across versions. Do not change it.
AppId={{B3F1B0A2-7C4E-4A2D-9E1F-2A6D9C7E5B10}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}/issues
AppUpdatesURL={#MyAppURL}/releases
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
LicenseFile=..\LICENSE
OutputDir=Output
OutputBaseFilename=MyWampSSL-Setup-{#MyAppVersion}
SetupIconFile=..\ssl-certificated_icon-icons.com_72184.ico
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
; The app itself self-elevates via its manifest, but installing into Program Files
; and creating shortcuts needs admin too.
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#MyPublishDir}\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\README.md"; DestDir: "{app}"; Flags: ignoreversion isreadme
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
; Launch after install. runascurrentuser avoids a double UAC prompt — the app
; re-elevates itself via its manifest when the user actually runs it.
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent runascurrentuser

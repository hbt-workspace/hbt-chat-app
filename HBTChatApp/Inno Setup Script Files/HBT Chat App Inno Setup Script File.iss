
#define MyAppName "HBTChatApp"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "HBT Workspace"
#define MyAppExeName "HBTChatApp.exe"

[Setup]
AppId={{A2F0D38F-38C5-49A7-A7A4-2E8D8F5D97C1}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}

DefaultDirName={autopf}\HBT Workspace\HBTChatApp
DefaultGroupName=HBTChatApp

AllowNoIcons=no

OutputDir=Installer
OutputBaseFilename=HBTChatAppSetup

Compression=lzma
SolidCompression=yes
WizardStyle=modern

ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

PrivilegesRequired=admin

SetupIconFile=E:\HBT Workspace\Internal Project\Published\HBTChatApp\Windows\HBTChatApp_Published_2026_12_24\appicon.ico

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"; Flags: unchecked
Name: "startup"; Description: "Launch HBT Chat App automatically when Windows starts"; GroupDescription: "Additional options:"; Flags: unchecked

[Files]
Source: "E:\HBT Workspace\Internal Project\Published\HBTChatApp\Windows\HBTChatApp_Published_2026_12_24\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
; Start Menu shortcut directly without a folder
Name: "{autoprograms}\HBT Chat App"; Filename: "{app}\{#MyAppExeName}"

; Optional desktop shortcut
Name: "{autodesktop}\HBT Chat App"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

; Optional Windows startup shortcut
Name: "{userstartup}\HBT Chat App"; Filename: "{app}\{#MyAppExeName}"; Tasks: startup

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch HBT Chat App"; Flags: nowait postinstall skipifsilent

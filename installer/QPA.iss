#ifndef AppVersion
#define AppVersion "0.4.0-preview"
#endif
#define AppName "Qaem Print Assistant"
#define AppExe "QPA.exe"
#define AppFileVersion "0.4.0.0"

[Setup]
AppId={{A7A7A19A-6A2B-4A44-9E9B-2B6D8045C1F1}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=Qaem System
AppPublisherURL=https://qaemsystem.ir
AppSupportURL=https://qaemsystem.ir
DefaultDirName={localappdata}\Programs\Qaem Print Assistant
DefaultGroupName=Qaem Print Assistant
UninstallDisplayName=Qaem Print Assistant
UninstallDisplayIcon={app}\{#AppExe}
SetupIconFile=qpa.ico
OutputDir=Output
OutputBaseFilename=QPA-Setup-{#AppVersion}-win-x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64
DisableProgramGroupPage=yes
CloseApplications=force
RestartApplications=no
ChangesAssociations=yes
VersionInfoCompany=Qaem System
VersionInfoDescription=Qaem Print Assistant Installer
VersionInfoProductName=Qaem Print Assistant
VersionInfoProductVersion={#AppFileVersion}
VersionInfoCopyright=Copyright (C) 2026 Qaem System

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "..\artifacts\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\Qaem Print Assistant"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\Qaem Print Assistant"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Registry]
; Explorer Player verb exposes arbitrary multi-selection. QPA's single-instance
; named-pipe bridge combines any per-item shell activations into one editing window.
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\image\shell\QaemPrintAssistant"; ValueType: string; ValueName: ""; ValueData: "Print with Qaem Print Assistant"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\image\shell\QaemPrintAssistant"; ValueType: string; ValueName: "Icon"; ValueData: "{app}\{#AppExe},0"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\image\shell\QaemPrintAssistant"; ValueType: string; ValueName: "MultiSelectModel"; ValueData: "Player"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\image\shell\QaemPrintAssistant\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#AppExe}"" ""%1"""
Root: HKCU; Subkey: "Software\Classes\*\shell\QaemPrintAssistant"; ValueType: string; ValueName: ""; ValueData: "Print with Qaem Print Assistant"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\*\shell\QaemPrintAssistant"; ValueType: string; ValueName: "Icon"; ValueData: "{app}\{#AppExe},0"
Root: HKCU; Subkey: "Software\Classes\*\shell\QaemPrintAssistant"; ValueType: string; ValueName: "MultiSelectModel"; ValueData: "Player"
Root: HKCU; Subkey: "Software\Classes\*\shell\QaemPrintAssistant\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#AppExe}"" ""%1"""

[Run]
Filename: "{app}\{#AppExe}"; Description: "Launch Qaem Print Assistant"; Flags: postinstall nowait skipifsilent

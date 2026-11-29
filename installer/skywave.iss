; ─────────────────────────────────────────────────────────────────────────────
;  Skywave — Windows installer (Inno Setup 6)
;
;  1. Publish the app:
;       dotnet publish src/Skywave -c Release -r win-x64 --self-contained true ^
;         -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true ^
;         -p:DebugType=none -o publish\win-x64
;  2. Build the installer:
;       ISCC.exe installer\skywave.iss
;     → publish\Skywave-Setup-v<version>-win-x64.exe
;
;  The version is read from Skywave.exe, so it always matches Directory.Build.props.
;  The libvlc folder next to Skywave.exe holds the audio engine and is installed with it.
; ─────────────────────────────────────────────────────────────────────────────

#define MyAppName      "Skywave"
#define MyAppPublisher "Ziahes"
#define MyAppURL       "https://github.com/Ziahes/Skywave"
#define MyAppExeName   "Skywave.exe"
#define PublishDir     "..\publish\win-x64"
#define SourceExe      PublishDir + "\" + MyAppExeName

#if !FileExists(SourceExe)
  #error "publish\win-x64\Skywave.exe not found. Run dotnet publish first (see the top of this file)."
#endif

#define FileVer      GetVersionNumbersString(SourceExe)
#define MyAppVersion Copy(FileVer, 1, RPos(".", FileVer) - 1)

[Setup]
AppId={{E875C6D3-8FD2-4C4F-9C3E-3B5A837DD91F}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}/issues
AppUpdatesURL={#MyAppURL}/releases
VersionInfoVersion={#FileVer}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
; Per-user install by default (no administrator prompt); can be switched to all users.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=commandline dialog
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\publish
OutputBaseFilename=Skywave-Setup-v{#MyAppVersion}-win-x64
SetupIconFile=..\src\Skywave\Assets\skywave.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
; Skywave may be playing in the tray: close it before updating or uninstalling.
CloseApplications=force
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[CustomMessages]
english.DeleteData=Do you also want to delete your favorites, history and settings?%n%nThey are stored in %1
spanish.DeleteData=¿Quieres borrar también tus favoritas, tu historial y tus ajustes?%n%nEstán guardados en %1

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#SourceExe}"; DestDir: "{app}"; Flags: ignoreversion
; Audio engine. Only the 64-bit build is needed, and the .lib files are for developers.
Source: "{#PublishDir}\libvlc\win-x64\*"; DestDir: "{app}\libvlc\win-x64"; Excludes: "*.lib"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion

[InstallDelete]
; Remove the audio engine of a previous version before copying the new one.
Type: filesandordirs; Name: "{app}\libvlc"

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent
; After an in-app update (silent install), open Skywave again.
Filename: "{app}\{#MyAppExeName}"; Flags: nowait; Check: WizardSilent

[UninstallRun]
; Fallback in case Skywave is still playing in the tray.
Filename: "{sys}\taskkill.exe"; Parameters: "/f /im {#MyAppExeName}"; Flags: runhidden; RunOnceId: "CloseSkywave"

[UninstallDelete]
Type: filesandordirs; Name: "{app}\libvlc"

[Code]
// Favorites, history and settings live in %APPDATA%\Skywave. They are kept unless the user says otherwise.
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  DataDir: String;
begin
  if CurUninstallStep <> usPostUninstall then Exit;

  DataDir := ExpandConstant('{userappdata}\Skywave');
  if not DirExists(DataDir) then Exit;

  if UninstallSilent then Exit;

  if MsgBox(FmtMessage(CustomMessage('DeleteData'), [DataDir]), mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES then
    DelTree(DataDir, True, True, True);
end;

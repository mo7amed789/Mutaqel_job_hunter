; Script generated for Mostaql Job Hunter Windows Service Installer
#define MyAppName "Mostaql Job Hunter"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "MostaqlJobHunter"
#define MyAppExeName "MostaqlJobHunter.exe"
#define MyServiceName "MostaqlJobHunter"
#define MyServiceDisplayName "Mostaql Job Hunter Service"

[Setup]
AppId={{D1A4C2E9-6B8F-4B73-9C1D-8946E187AC74}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\MostaqlJobHunter
DefaultGroupName={#MyAppName}
OutputDir=..\release
OutputBaseFilename=MostaqlJobHunterSetup
SetupIconFile=icon.ico
Compression=lzma2/max
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog
CloseApplications=yes
RestartApplications=no
DisableProgramGroupPage=no
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Dirs]
Name: "{app}\logs"; Permissions: users-modify

[Icons]
Name: "{group}\Open Install Folder"; Filename: "{app}"; IconFilename: "{app}\icon.ico"
Name: "{group}\Edit Configuration (appsettings.json)"; Filename: "notepad.exe"; Parameters: """{app}\appsettings.json"""
Name: "{group}\View Logs"; Filename: "{app}\logs"
Name: "{group}\Uninstall Mostaql Job Hunter"; Filename: "{uninstallexe}"

[Run]
; Delete older service registration if exists before creating
Filename: "{sys}\sc.exe"; Parameters: "delete {#MyServiceName}"; Flags: runhidden waituntilterminated; StatusMsg: "Configuring Windows Service..."
; Create the Windows Service
Filename: "{sys}\sc.exe"; Parameters: "create {#MyServiceName} binPath= """"{app}\{#MyAppExeName}"""" start= auto DisplayName= ""{#MyServiceDisplayName}"""; Flags: runhidden waituntilterminated; StatusMsg: "Registering Windows Service..."
; Set Service Description
Filename: "{sys}\sc.exe"; Parameters: "description {#MyServiceName} ""Background worker service for scraping and alerting Mostaql projects and notifications."""; Flags: runhidden waituntilterminated
; Configure Auto Recovery on Failure (restart service)
Filename: "{sys}\sc.exe"; Parameters: "failure {#MyServiceName} reset= 86400 actions= restart/60000/restart/60000/restart/60000"; Flags: runhidden waituntilterminated
; Start the Service
Filename: "{sys}\sc.exe"; Parameters: "start {#MyServiceName}"; Flags: runhidden waituntilterminated; StatusMsg: "Starting Windows Service..."

[UninstallRun]
; Stop the service before removal
Filename: "{sys}\sc.exe"; Parameters: "stop {#MyServiceName}"; Flags: runhidden waituntilterminated; RunOnceId: "StopService"
; Delete the Windows Service registration
Filename: "{sys}\sc.exe"; Parameters: "delete {#MyServiceName}"; Flags: runhidden waituntilterminated; RunOnceId: "DeleteService"

[Code]
procedure StopExistingService();
var
  ResultCode: Integer;
begin
  Exec(ExpandConstant('{sys}\sc.exe'), 'stop {#MyServiceName}', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Sleep(1500);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssInstall then
  begin
    StopExistingService();
  end;
end;

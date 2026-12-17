; AIに貼る前マスク工房(無料版) Inno Setup スクリプト
; 先に build.ps1 で publish\ を作ってからコンパイルする。.NET 10 Desktop Runtime (x64) が必要。
#define MyAppName "AIに貼る前マスク工房(無料版)"
#define MyAppVersion "1.0.0"
#define MyAppExeName "AiMaskKoubou.exe"
#define MyAppPublisher "oogamiyuta"
[Setup]
AppId={{C3D1216E-1DCA-490C-ACC8-D742564B4070}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\AiMaskKoubou
DefaultGroupName={#MyAppName}
OutputBaseFilename=AiMaskKoubou-Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
[Languages]
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"
[Tasks]
Name: "desktopicon"; Description: "デスクトップにアイコンを作成する"; GroupDescription: "追加タスク:"
[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\THIRD_PARTY_NOTICES.md"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{#MyAppName} を起動する"; Flags: nowait postinstall skipifsilent

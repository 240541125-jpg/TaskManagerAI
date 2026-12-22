[Setup]
AppName=Yapay Zeka Destekli Proje ve Görev Takip Sistemi
AppVersion=1.0
AppPublisher=Şevval Bulut
DefaultDirName={userappdata}\TaskManagerAI
DefaultGroupName=TaskManagerAI
OutputDir=C:\TaskManagerAI_Setup
OutputBaseFilename=TaskManagerAI_Setup
Compression=lzma
SolidCompression=yes
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "Masaüstü kısayolu oluştur"; GroupDescription: "Ek görevler:"

[Files]
Source: "C:\TaskManagerAI_Publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\TaskManagerAI"; Filename: "{app}\TaskManagerAI.exe"
Name: "{autodesktop}\TaskManagerAI"; Filename: "{app}\TaskManagerAI.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\TaskManagerAI.exe"; Description: "Uygulamayı şimdi çalıştır"; Flags: nowait postinstall skipifsilent
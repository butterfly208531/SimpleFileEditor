[Setup]
AppName=Simple File Editor
AppVersion=1.0
AppPublisher=ButterflyNoteBook
DefaultDirName={autopf}\SimpleFileEditor
DefaultGroupName=Simple File Editor
OutputDir=C:\Users\IT-LAB\Desktop\ButterflyNoteBook\installer
OutputBaseFilename=SimpleFileEditor_Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\SimpleFileEditor.exe

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"

[Files]
Source: "C:\Users\IT-LAB\Desktop\ButterflyNoteBook\publish\SimpleFileEditor.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\Simple File Editor"; Filename: "{app}\SimpleFileEditor.exe"
Name: "{group}\Uninstall Simple File Editor"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Simple File Editor"; Filename: "{app}\SimpleFileEditor.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\SimpleFileEditor.exe"; Description: "Launch Simple File Editor"; Flags: nowait postinstall skipifsilent

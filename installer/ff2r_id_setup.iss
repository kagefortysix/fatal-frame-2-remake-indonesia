; =============================================================================
; FATAL FRAME II: Crimson Butterfly REMAKE — Mod Bahasa Indonesia
; Inno Setup 6 Installer Script (Auto-Backup + Auto-Restore on Uninstall)
; =============================================================================

#define MyAppName "FATAL FRAME II Remake — Mod Bahasa Indonesia"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "kagefortysix"
#define MyAppURL "https://github.com/kagefortysix/fatal-frame-2-remake-indonesia"

[Setup]
AppId={{A3B4C5D6-8F2E-4C1A-9D0B-7E6F5A4B3C2D}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName=FATAL FRAME II Remake — Mod Bahasa Indonesia v{#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}/releases
DefaultDirName={code:GetDefaultGameDir}
AppendDefaultDirName=no
DirExistsWarning=no
DisableWelcomePage=no
DisableProgramGroupPage=yes
DisableReadyMemo=no
UsePreviousAppDir=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=commandline
OutputDir=..\build
OutputBaseFilename=FF2R-BahasaIndonesia-Installer-v{#MyAppVersion}
SetupIconFile=assets\app.ico
UninstallDisplayIcon={app}\FatalFrameII.exe
UninstallDisplayName=FATAL FRAME II Remake — Mod Bahasa Indonesia
UninstallFilesDir={app}\_ff2r_id_uninstall
WizardStyle=modern dynamic
WizardImageFile=assets\wizard_100.bmp,assets\wizard_150.bmp,assets\wizard_200.bmp
WizardImageFileDynamicDark=assets\wizard_100.bmp,assets\wizard_150.bmp,assets\wizard_200.bmp
WizardSmallImageFile=assets\small_100.bmp,assets\small_150.bmp,assets\small_200.bmp
WizardSmallImageFileDynamicDark=assets\small_100.bmp,assets\small_150.bmp,assets\small_200.bmp
WizardImageStretch=yes
Compression=lzma2/max
SolidCompression=yes
VersionInfoVersion=1.0.0.0
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription=Installer Mod Bahasa Indonesia FATAL FRAME II: Crimson Butterfly REMAKE (v1.04)
VersionInfoProductName={#MyAppName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Messages]
SetupWindowTitle=FATAL FRAME II Remake — Mod Bahasa Indonesia
WelcomeLabel1=FATAL FRAME II Remake%nMod Bahasa Indonesia
WelcomeLabel2=Untuk Game Versi v1.04%n%nInstaller ini akan memasang terjemahan Bahasa Indonesia (5.954 entri teks) ke dalam folder game FATAL FRAME II: Crimson Butterfly REMAKE.%n%nBackup file asli (.bak_orig) dibuat otomatis sebelum pemasangan, dan akan dikembalikan otomatis saat kamu melakukan Uninstall.%n%nKredit: kagefortysix%nGitHub: github.com/kagefortysix/fatal-frame-2-remake-indonesia
ClickNext=Klik Lanjut untuk melanjutkan, atau Batal untuk keluar.
ButtonNext=&Lanjut >
ButtonBack=< &Kembali
ButtonCancel=Batal
WizardSelectDir=Lokasi Folder Game
SelectDirDesc=Pilih folder instalasi FATAL FRAME II: Crimson Butterfly REMAKE.
SelectDirLabel3=Installer akan memasang mod Bahasa Indonesia ke folder berikut.
SelectDirBrowseLabel=Untuk melanjutkan, klik Lanjut. Jika folder game berada di lokasi lain, klik Browse.
WizardReady=Siap Memasang Mod
ReadyLabel1=Klik Pasang Mod untuk mem-backup file asli secara otomatis dan memasang mod, atau klik Kembali untuk mengubah lokasi folder game.
ButtonInstall=Pasang Mod
WizardInstalling=Memasang Mod
InstallingLabel=Harap tunggu, sedang mem-backup file asli dan memasang mod Bahasa Indonesia...
FinishedHeadingLabel=Pemasangan Selesai
FinishedLabelNoIcons=Mod Bahasa Indonesia berhasil dipasang!%n%nFile asli sudah diamankan otomatis ke backup (.bak_orig). Untuk kembali ke Bahasa Inggris asli kapan saja, cukup uninstall melalui Windows Settings > Apps atau jalankan unins000.exe di dalam folder "_ff2r_id_uninstall".%n%nPastikan bahasa teks di dalam game diatur ke English.
ButtonFinish=Selesai
ConfirmUninstall=Apakah kamu yakin ingin menghapus Mod Bahasa Indonesia dan mengembalikan file asli game (Bahasa Inggris)?
UninstalledAll=Mod Bahasa Indonesia berhasil dihapus dan file asli game telah dikembalikan.

[Files]
; uninsneveruninstall ensures Inno Setup never deletes core game archives;
; [Code] restores the original .bak_orig files cleanly during uninstall.
Source: "..\build\archive\archive_06.lnk"; DestDir: "{app}\archive"; Flags: ignoreversion uninsneveruninstall
Source: "..\build\archive\load_inf_06.bin"; DestDir: "{app}\archive"; Flags: ignoreversion uninsneveruninstall

[Code]
const
  DEFAULT_STEAM_DIR = 'C:\Program Files (x86)\Steam\steamapps\common\FatalFrameII';
  EXPECTED_ENTRIES = 220;

function IsValidGameDir(Dir: string): Boolean;
begin
  Result :=
    FileExists(AddBackslash(Dir) + 'FatalFrameII.exe') and
    FileExists(AddBackslash(Dir) + 'archive\archive_06.lnk') and
    FileExists(AddBackslash(Dir) + 'archive\load_inf_06.bin');
end;

function GetDefaultGameDir(Param: string): string;
var
  SteamPath, Candidate: string;
  Drives: array[0..3] of string;
  I: Integer;
begin
  // 1. Check Steam InstallPath from Registry
  if RegQueryStringValue(HKLM32, 'SOFTWARE\Valve\Steam', 'InstallPath', SteamPath) or
     RegQueryStringValue(HKCU, 'Software\Valve\Steam', 'SteamPath', SteamPath) then
  begin
    StringChangeEx(SteamPath, '/', '\', True);
    Candidate := AddBackslash(SteamPath) + 'steamapps\common\FatalFrameII';
    if IsValidGameDir(Candidate) then
    begin
      Result := Candidate;
      Exit;
    end;
  end;

  // 2. Check common drive locations
  Drives[0] := 'C:';
  Drives[1] := 'D:';
  Drives[2] := 'E:';
  Drives[3] := 'F:';
  for I := 0 to 3 do
  begin
    Candidate := Drives[I] + '\SteamLibrary\steamapps\common\FatalFrameII';
    if IsValidGameDir(Candidate) then begin Result := Candidate; Exit; end;

    Candidate := Drives[I] + '\FATAL.FRAME.II-Crimson.Butterfly.REMAKE\FATAL FRAME II Crimson Butterfly REMAKE';
    if IsValidGameDir(Candidate) then begin Result := Candidate; Exit; end;
  end;

  // 3. Fallback default Steam folder
  Result := DEFAULT_STEAM_DIR;
end;

function CheckArchiveV104(LnkPath: string; var EntryCount: Integer): Boolean;
var
  Stream: TFileStream;
  Buf: AnsiString;
begin
  Result := False;
  EntryCount := 0;
  try
    Stream := TFileStream.Create(LnkPath, fmOpenRead or fmShareDenyNone);
    try
      if Stream.Size < 24 then Exit;
      SetLength(Buf, 16);
      Stream.ReadBuffer(Buf, 16);
      // Verify magic "K300" (1-indexed AnsiString in Pascal)
      if (Buf[1] <> 'K') or (Buf[2] <> '3') or (Buf[3] <> '0') or (Buf[4] <> '0') then Exit;
      // Entry count is little-endian uint64 at byte offset 8 (indices 9, 10)
      EntryCount := Ord(Buf[9]) + (Ord(Buf[10]) * 256);
      Result := (EntryCount = EXPECTED_ENTRIES);
    finally
      Stream.Free;
    end;
  except
    Result := False;
  end;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
var
  Dir, LnkPath: string;
  EntryCount: Integer;
begin
  Result := True;
  if CurPageID = wpSelectDir then
  begin
    Dir := WizardDirValue;
    if not IsValidGameDir(Dir) then
    begin
      MsgBox(
        'Folder game tidak valid!' + #13#10 + #13#10 +
        'Pastikan kamu memilih folder utama yang berisi FatalFrameII.exe dan folder archive\.' + #13#10 +
        'Contoh: ' + DEFAULT_STEAM_DIR,
        mbError, MB_OK
      );
      Result := False;
      Exit;
    end;

    LnkPath := AddBackslash(Dir) + 'archive\archive_06.lnk';
    if not CheckArchiveV104(LnkPath, EntryCount) then
    begin
      MsgBox(
        'Versi game tidak cocok!' + #13#10 + #13#10 +
        'Terdeteksi ' + IntToStr(EntryCount) + ' entri pada archive_06.lnk, sedangkan mod ini khusus untuk game versi v1.04 (' + IntToStr(EXPECTED_ENTRIES) + ' entri).' + #13#10 +
        'Harap update game ke versi v1.04 terlebih dahulu.',
        mbError, MB_OK
      );
      Result := False;
      Exit;
    end;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  ArchDir, LnkFile, LiFile, BakLnk, BakLi: string;
begin
  if CurStep = ssInstall then
  begin
    ArchDir := ExpandConstant('{app}\archive\');
    LnkFile := ArchDir + 'archive_06.lnk';
    LiFile  := ArchDir + 'load_inf_06.bin';
    BakLnk  := LnkFile + '.bak_orig';
    BakLi   := LiFile + '.bak_orig';

    // Backup original files safely (never overwrite existing .bak_orig)
    if FileExists(LnkFile) and (not FileExists(BakLnk)) then
      CopyFile(LnkFile, BakLnk, False);

    if FileExists(LiFile) and (not FileExists(BakLi)) then
      CopyFile(LiFile, BakLi, False);
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  ArchDir, LnkFile, LiFile, BakLnk, BakLi: string;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    ArchDir := ExpandConstant('{app}\archive\');
    LnkFile := ArchDir + 'archive_06.lnk';
    LiFile  := ArchDir + 'load_inf_06.bin';
    BakLnk  := LnkFile + '.bak_orig';
    BakLi   := LiFile + '.bak_orig';

    // Restore original files from backup and remove .bak_orig
    if FileExists(BakLnk) then
    begin
      if CopyFile(BakLnk, LnkFile, False) then
        DeleteFile(BakLnk);
    end;

    if FileExists(BakLi) then
    begin
      if CopyFile(BakLi, LiFile, False) then
        DeleteFile(BakLi);
    end;
  end;
end;

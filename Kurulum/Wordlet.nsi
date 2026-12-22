; Wordlet kurulum betiği (NSIS)
Unicode true
!include "MUI2.nsh"
!include "LogicLib.nsh"
!include "x64.nsh"

!define AD "Wordlet"
!define SURUM "1.0.0"
!define KAYIT "Software\Microsoft\Windows\CurrentVersion\Uninstall\${AD}"

Name "${AD}"
OutFile "Wordlet_Kurulum.exe"
InstallDir "$LOCALAPPDATA\Programs\${AD}"
InstallDirRegKey HKCU "Software\${AD}" "Klasor"
RequestExecutionLevel user   ; yönetici izni gerekmez, yalnızca bu kullanıcıya kurulur
SetCompressor /SOLID lzma
BrandingText "${AD} ${SURUM}"

VIProductVersion "1.0.0.0"
VIAddVersionKey "ProductName" "${AD}"
VIAddVersionKey "FileDescription" "Wordlet kurulumu"
VIAddVersionKey "FileVersion" "${SURUM}"
VIAddVersionKey "LegalCopyright" ""

!define MUI_ICON "..\KelimeBot\Kaynaklar\wordlet.ico"
!define MUI_UNICON "..\KelimeBot\Kaynaklar\wordlet.ico"
!define MUI_ABORTWARNING
!define MUI_FINISHPAGE_RUN "$INSTDIR\Wordlet.exe"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Turkish"

; Program açıkken dosyaların üzerine yazılamaz
!macro KAPALI_MI
  dene:
  System::Call 'kernel32::OpenMutex(i 0x100000, i 0, t "KelimeBot.TekKopya") p.r0'
  ${If} $0 P<> 0
    System::Call 'kernel32::CloseHandle(p r0)'
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "Wordlet açık. Ana pencereyi ve masaüstü widget'ını kapatıp Yeniden Dene'ye bas." IDRETRY dene
    Abort
  ${EndIf}
!macroend

Function .onInit
  ${IfNot} ${RunningX64}
    MessageBox MB_OK|MB_ICONSTOP "Wordlet yalnızca 64 bit Windows'ta çalışır."
    Abort
  ${EndIf}
  !insertmacro KAPALI_MI
  ReadRegDWORD $0 HKLM "SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" "Release"
  ${If} $0 < 528040
    MessageBox MB_OK|MB_ICONSTOP "Wordlet için .NET Framework 4.8 gerekiyor. Windows Update ile kurup tekrar dene."
    Abort
  ${EndIf}
FunctionEnd

Function un.onInit
  !insertmacro KAPALI_MI
FunctionEnd

Section "Wordlet (gerekli)" SecProgram
  SectionIn RO
  SetOutPath "$INSTDIR"
  File "..\Wordlet\Wordlet.exe"
  File "..\Wordlet\Wordlet.exe.config"
  File "..\Wordlet\DevExpress.*.dll"
  ; SQLite kitaplıkları
  File "..\Wordlet\Microsoft.Data.Sqlite.dll"
  File "..\Wordlet\SQLitePCLRaw.*.dll"
  File "..\Wordlet\System.*.dll"
  File "..\Wordlet\e_sqlite3.dll"
  WriteUninstaller "$INSTDIR\Kaldir.exe"
  CreateShortcut "$SMPROGRAMS\Wordlet.lnk" "$INSTDIR\Wordlet.exe"
  WriteRegStr HKCU "Software\${AD}" "Klasor" "$INSTDIR"
  WriteRegStr HKCU "${KAYIT}" "DisplayName" "${AD}"
  WriteRegStr HKCU "${KAYIT}" "DisplayVersion" "${SURUM}"
  WriteRegStr HKCU "${KAYIT}" "DisplayIcon" "$INSTDIR\Wordlet.exe"
  WriteRegStr HKCU "${KAYIT}" "UninstallString" '"$INSTDIR\Kaldir.exe"'
  WriteRegDWORD HKCU "${KAYIT}" "NoModify" 1
  WriteRegDWORD HKCU "${KAYIT}" "NoRepair" 1
SectionEnd

Section "Masaüstü kısayolu" SecKisayol
  CreateShortcut "$DESKTOP\Wordlet.lnk" "$INSTDIR\Wordlet.exe"
SectionEnd

; Kullanıcının kelimeleri (%AppData%\KelimeBot) kaldırmada silinmez
Section "Uninstall"
  Delete "$INSTDIR\Wordlet.exe"
  Delete "$INSTDIR\Wordlet.exe.config"
  Delete "$INSTDIR\DevExpress.*.dll"
  Delete "$INSTDIR\Microsoft.Data.Sqlite.dll"
  Delete "$INSTDIR\SQLitePCLRaw.*.dll"
  Delete "$INSTDIR\System.*.dll"
  Delete "$INSTDIR\e_sqlite3.dll"
  Delete "$INSTDIR\Kaldir.exe"
  RMDir "$INSTDIR"
  Delete "$SMPROGRAMS\Wordlet.lnk"
  Delete "$DESKTOP\Wordlet.lnk"
  DeleteRegValue HKCU "Software\Microsoft\Windows\CurrentVersion\Run" "Wordlet"
  DeleteRegKey HKCU "${KAYIT}"
  DeleteRegKey HKCU "Software\${AD}"
SectionEnd

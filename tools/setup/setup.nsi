; The one file that players run. Made by tools/package.ps1: makensis /DSOURCE=<folder> /DOUTPUT=<file> /DVERSION=<date> setup.nsi
; It installs for the current user only, so Windows does not ask for an administrator. Running a newer one updates the game.
Unicode true
!include "MUI2.nsh"
!include "FileFunc.nsh"
Name "EverQuest"
OutFile "${OUTPUT}"
InstallDir "$LOCALAPPDATA\Programs\EverQuest Fan Game"
RequestExecutionLevel user
SetCompressor /SOLID lzma
SetCompressorDictSize 64
ShowInstDetails nevershow
BrandingText "Version ${VERSION}"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\EverQuestFanGame"

!define MUI_ABORTWARNING
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_TITLE "EverQuest is ready"
!define MUI_FINISHPAGE_TEXT "Start it any time from the desktop."
!define MUI_FINISHPAGE_RUN "$INSTDIR\EverQuest.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Play now"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "English"

Var Served
!define DATA "$APPDATA\Godot\app_userdata\Camp Check\server"

Section
  SetOutPath "$INSTDIR"
  ; A running game keeps its files locked.
  StrCpy $Served 0
  ClearErrors
  Delete "$INSTDIR\EverQuest.exe"
  IfErrors 0 free
  IfFileExists "${DATA}\server.json" 0 again
    ; A server on this computer ends by itself when it finds this file, and is started again below.
    FileOpen $0 "${DATA}\stop-for-update" w
    FileClose $0
    StrCpy $1 0
    waiting:
      Sleep 1000
      ClearErrors
      Delete "$INSTDIR\EverQuest.exe"
      IfErrors 0 stopped
      IntOp $1 $1 + 1
      IntCmp $1 25 0 waiting
    Delete "${DATA}\stop-for-update"
    Goto again
    stopped:
    ; The rest of the server closes a moment later.
    Sleep 2000
    ; The server has taken the file away. If it is still there, only a game was running.
    IfFileExists "${DATA}\stop-for-update" 0 +3
      Delete "${DATA}\stop-for-update"
      Goto free
    StrCpy $Served 1
    Goto free
  again:
  ClearErrors
  Delete "$INSTDIR\EverQuest.exe"
  IfErrors 0 free
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "The game or its server is still running. Close it, then press Retry." /SD IDCANCEL IDRETRY again
    Abort
  free:
  ; Files of an older version must not stay among the new ones.
  RMDir /r "$INSTDIR\data_CampCheckGodot_windows_x86_64"
  RMDir /r "$INSTDIR\tools"
  RMDir /r "$INSTDIR\licenses"
  RMDir /r "$INSTDIR\host"
  File /r "${SOURCE}\*.*"
  CreateDirectory "$SMPROGRAMS\EverQuest Fan Game"
  CreateShortcut "$SMPROGRAMS\EverQuest Fan Game\EverQuest.lnk" "$INSTDIR\EverQuest.exe"
  CreateShortcut "$SMPROGRAMS\EverQuest Fan Game\Host a server.lnk" "$INSTDIR\host\Host a server.cmd"
  CreateShortcut "$DESKTOP\EverQuest Fan Game.lnk" "$INSTDIR\EverQuest.exe"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  WriteRegStr HKCU "${KEY}" "DisplayName" "EverQuest Fan Game"
  WriteRegStr HKCU "${KEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\EverQuest.exe"
  WriteRegStr HKCU "${KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegDWORD HKCU "${KEY}" "NoModify" 1
  WriteRegDWORD HKCU "${KEY}" "NoRepair" 1
  ${GetSize} "$INSTDIR" "/S=0K" $0 $1 $2
  WriteRegDWORD HKCU "${KEY}" "EstimatedSize" $0
  StrCmp $Served 1 0 +2
    Exec '"$SYSDIR\cmd.exe" /c ""$INSTDIR\host\Host a server.cmd""'
SectionEnd

Section "Uninstall"
  Delete "$INSTDIR\EverQuest.exe"
  Delete "$INSTDIR\EverQuest.console.exe"
  Delete "$INSTDIR\EverQuest.pck"
  Delete "$INSTDIR\server.txt"
  Delete "$INSTDIR\servers.txt"
  Delete "$INSTDIR\login.json"
  Delete "$INSTDIR\version.txt"
  RMDir /r "$INSTDIR\data_CampCheckGodot_windows_x86_64"
  RMDir /r "$INSTDIR\tools"
  RMDir /r "$INSTDIR\licenses"
  RMDir /r "$INSTDIR\host"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
  Delete "$DESKTOP\EverQuest Fan Game.lnk"
  RMDir /r "$SMPROGRAMS\EverQuest Fan Game"
  Delete "$SMSTARTUP\EverQuest server.lnk"
  DeleteRegKey HKCU "${KEY}"
  ; Characters are never deleted, and neither is what took an hour to prepare.
  MessageBox MB_OK "The game is gone. Your characters and the files prepared from EverQuest are still in these folders, in case you come back:$\n$\n$APPDATA\Godot\app_userdata\Camp Check$\n$APPDATA\CampCheck" /SD IDOK
SectionEnd

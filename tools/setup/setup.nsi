; The one file that players run. Made by tools/package.ps1: makensis /DSOURCE=<folder> /DOUTPUT=<file> /DVERSION=<date> setup.nsi
; It installs for the current user only, so Windows does not ask for an administrator. Running a newer one updates the game.
Unicode true
!include "MUI2.nsh"
!include "FileFunc.nsh"
Name "CampCheck"
OutFile "${OUTPUT}"
InstallDir "$LOCALAPPDATA\Programs\CampCheck"
RequestExecutionLevel user
SetCompressor /SOLID lzma
SetCompressorDictSize 64
ShowInstDetails nevershow
BrandingText "Version ${VERSION}"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\EverQuestFanGame"

!define MUI_ABORTWARNING
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_TITLE "CampCheck is ready"
!define MUI_FINISHPAGE_TEXT "Start it any time from the desktop."
!define MUI_FINISHPAGE_RUN "$INSTDIR\CampCheck.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Play now"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "English"

Var Served
!define DATA "$APPDATA\Godot\app_userdata\Camp Check\server"

; The game was called EverQuest before. A copy from then is updated in its old folder, and its old files and shortcuts go.
!macro TakeOldAway
  Delete "$INSTDIR\EverQuest.console.exe"
  Delete "$INSTDIR\EverQuest.pck"
  Delete "$DESKTOP\EverQuest Fan Game.lnk"
  RMDir /r "$SMPROGRAMS\EverQuest Fan Game"
!macroend

; Takes the program away. The error flag says that it still runs, under either name.
!macro DeleteProgram
  ClearErrors
  Delete "$INSTDIR\EverQuest.exe"
  Delete "$INSTDIR\CampCheck.exe"
!macroend

Function .onInit
  IfFileExists "$LOCALAPPDATA\Programs\EverQuest Fan Game\Uninstall.exe" 0 +2
    StrCpy $INSTDIR "$LOCALAPPDATA\Programs\EverQuest Fan Game"
FunctionEnd

Section
  SetOutPath "$INSTDIR"
  ; A running game keeps its files locked.
  StrCpy $Served 0
  !insertmacro DeleteProgram
  IfErrors 0 free
  IfFileExists "${DATA}\server.json" 0 again
    ; A server on this computer ends by itself when it finds this file, and is started again below.
    FileOpen $0 "${DATA}\stop-for-update" w
    FileClose $0
    StrCpy $1 0
    waiting:
      Sleep 1000
      !insertmacro DeleteProgram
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
  !insertmacro DeleteProgram
  IfErrors 0 free
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "The game or its server is still running. Close it, then press Retry." /SD IDCANCEL IDRETRY again
    Abort
  free:
  !insertmacro TakeOldAway
  ; Files of an older version must not stay among the new ones.
  RMDir /r "$INSTDIR\data_CampCheckGodot_windows_x86_64"
  RMDir /r "$INSTDIR\tools"
  RMDir /r "$INSTDIR\licenses"
  RMDir /r "$INSTDIR\host"
  File /r "${SOURCE}\*.*"
  CreateDirectory "$SMPROGRAMS\CampCheck"
  CreateShortcut "$SMPROGRAMS\CampCheck\CampCheck.lnk" "$INSTDIR\CampCheck.exe"
  CreateShortcut "$SMPROGRAMS\CampCheck\Host a server.lnk" "$INSTDIR\host\Host a server.cmd"
  CreateShortcut "$DESKTOP\CampCheck.lnk" "$INSTDIR\CampCheck.exe"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  WriteRegStr HKCU "${KEY}" "DisplayName" "CampCheck"
  WriteRegStr HKCU "${KEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\CampCheck.exe"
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
  !insertmacro TakeOldAway
  Delete "$INSTDIR\CampCheck.exe"
  Delete "$INSTDIR\CampCheck.console.exe"
  Delete "$INSTDIR\CampCheck.pck"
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
  Delete "$DESKTOP\CampCheck.lnk"
  RMDir /r "$SMPROGRAMS\CampCheck"
  Delete "$SMSTARTUP\CampCheck server.lnk"
  Delete "$SMSTARTUP\EverQuest server.lnk"
  DeleteRegKey HKCU "${KEY}"
  ; Characters are never deleted, and neither is what took an hour to prepare.
  MessageBox MB_OK "The game is gone. Your characters and the files prepared from EverQuest are still in these folders, in case you come back:$\n$\n$APPDATA\Godot\app_userdata\Camp Check$\n$APPDATA\CampCheck" /SD IDOK
SectionEnd

; QuoteViewer NSIS Installer Script
; Requires NSIS 3.x  (https://nsis.sourceforge.io/)
;
; Build steps:
;   1. Run deploy.bat to produce the publish\ folder.
;   2. Compile this script with NSIS (right-click -> Compile NSIS Script).
;   3. QuoteViewerSetup.exe is written to the installer\ folder.

Unicode True

;--------------------------------
; General settings
;--------------------------------

!define APP_NAME        "QuoteViewer"
!define APP_VERSION     "2.0.2"
!define APP_PUBLISHER   "Kevin Sandal"
!define APP_URL         "https://codeberg.org/Paladyn451/QuoteViewer"
!define APP_EXE         "QuoteViewer.exe"
!define APP_GUID        "{B3E3CA57-C745-4F11-89A4-DB4AB218982A}"

; Source folder — relative to this .nsi file (one level up, then publish\)
!define PUBLISH_DIR     "..\publish"

Name              "${APP_NAME} ${APP_VERSION}"
OutFile           "QuoteViewerSetup.exe"
InstallDir        "$PROGRAMFILES64\${APP_NAME}"
InstallDirRegKey  HKLM "Software\${APP_NAME}" "InstallDir"
RequestExecutionLevel admin
BrandingText      "${APP_NAME} ${APP_VERSION} — ${APP_PUBLISHER}"

;--------------------------------
; Interface
;--------------------------------

!include "MUI2.nsh"

!define MUI_ABORTWARNING
!define MUI_ICON   "..\QuoteViewer\Resources\AppIcon\qv.ico"
!define MUI_UNICON "..\QuoteViewer\Resources\AppIcon\qv.ico"

; Pages — install
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_LICENSE "..\LICENSE"
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

; Pages — uninstall
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "English"

;--------------------------------
; Installer sections
;--------------------------------

Section "QuoteViewer (required)" SecMain
    SectionIn RO

    SetOutPath "$INSTDIR"
    File /r "${PUBLISH_DIR}\*"

    ; Write registry keys
    WriteRegStr HKLM "Software\${APP_NAME}" "InstallDir" "$INSTDIR"
    WriteRegStr HKLM "Software\${APP_NAME}" "Version"    "${APP_VERSION}"

    ; Add/Remove Programs entry
    WriteRegStr   HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_GUID}" \
                       "DisplayName"          "${APP_NAME}"
    WriteRegStr   HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_GUID}" \
                       "DisplayVersion"       "${APP_VERSION}"
    WriteRegStr   HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_GUID}" \
                       "Publisher"            "${APP_PUBLISHER}"
    WriteRegStr   HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_GUID}" \
                       "URLInfoAbout"         "${APP_URL}"
    WriteRegStr   HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_GUID}" \
                       "UninstallString"      '"$INSTDIR\Uninstall.exe"'
    WriteRegStr   HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_GUID}" \
                       "DisplayIcon"          '"$INSTDIR\qv.ico"'
    WriteRegDWORD HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_GUID}" \
                       "NoModify"             1
    WriteRegDWORD HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_GUID}" \
                       "NoRepair"             1

    WriteUninstaller "$INSTDIR\Uninstall.exe"
SectionEnd

Section "Start Menu Shortcut" SecStartMenu
    CreateDirectory "$SMPROGRAMS\${APP_NAME}"
    CreateShortcut  "$SMPROGRAMS\${APP_NAME}\${APP_NAME}.lnk" \
                    "$INSTDIR\${APP_EXE}" "" "$INSTDIR\qv.ico"
    CreateShortcut  "$SMPROGRAMS\${APP_NAME}\Uninstall ${APP_NAME}.lnk" \
                    "$INSTDIR\Uninstall.exe"
SectionEnd

Section "Desktop Shortcut" SecDesktop
    CreateShortcut "$DESKTOP\${APP_NAME}.lnk" \
                   "$INSTDIR\${APP_EXE}" "" "$INSTDIR\qv.ico"
SectionEnd

;--------------------------------
; Uninstaller section
;--------------------------------

Section "Uninstall"
    ; Remove installed files
    RMDir /r "$INSTDIR"

    ; Remove shortcuts
    Delete "$SMPROGRAMS\${APP_NAME}\${APP_NAME}.lnk"
    Delete "$SMPROGRAMS\${APP_NAME}\Uninstall ${APP_NAME}.lnk"
    RMDir  "$SMPROGRAMS\${APP_NAME}"
    Delete "$DESKTOP\${APP_NAME}.lnk"

    ; Remove registry keys
    DeleteRegKey HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_GUID}"
    DeleteRegKey HKLM "Software\${APP_NAME}"
SectionEnd

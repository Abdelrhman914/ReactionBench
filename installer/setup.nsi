Unicode true
!include "MUI2.nsh"
Name "Reaction Bench"
OutFile "ReactionBench-Setup.exe"
InstallDir "$LOCALAPPDATA\ReactionBench"
InstallDirRegKey HKCU "Software\ReactionBench" "InstallDir"
RequestExecutionLevel user
SetCompressor /SOLID lzma
Icon "icon.ico"
UninstallIcon "icon.ico"
BrandingText "Reaction Bench - made by Abdelrhman Walid Ali"
VIProductVersion "2.3.2.0"
VIAddVersionKey /LANG=1033 "ProductName" "Reaction Bench"
VIAddVersionKey /LANG=1033 "CompanyName" "Abdelrhman Walid Ali"
VIAddVersionKey /LANG=1033 "FileDescription" "Reaction Bench Setup"
VIAddVersionKey /LANG=1033 "FileVersion" "2.3.2.0"
VIAddVersionKey /LANG=1033 "ProductVersion" "2.3.2"
VIAddVersionKey /LANG=1033 "LegalCopyright" "Made by Abdelrhman Walid Ali"
VIAddVersionKey /LANG=1033 "OriginalFilename" "ReactionBench-Setup.exe"

!define MUI_ICON "icon.ico"
!define MUI_UNICON "icon.ico"
!define MUI_ABORTWARNING
!define MUI_WELCOMEFINISHPAGE_BITMAP "welcome.bmp"
!define MUI_UNWELCOMEFINISHPAGE_BITMAP "welcome.bmp"
!define MUI_HEADERIMAGE
!define MUI_HEADERIMAGE_BITMAP "header.bmp"
!define MUI_HEADERIMAGE_RIGHT
!define MUI_WELCOMEPAGE_TITLE "Reaction Bench"
!define MUI_WELCOMEPAGE_TEXT "Welcome to Reaction Bench, a virtual chemistry lab made by Abdelrhman Walid Ali.$\r$\n$\r$\nThis wizard installs the app on your computer. It takes a few seconds and needs no administrator rights.$\r$\n$\r$\nClick Next to continue."
!define MUI_LICENSEPAGE_CHECKBOX
!define MUI_LICENSEPAGE_TEXT_TOP "Please read the terms."
!define MUI_FINISHPAGE_RUN "$INSTDIR\Reaction Bench.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Open Reaction Bench"
!define MUI_FINISHPAGE_TEXT "Reaction Bench is installed. It opens as a full-screen app window. The three-dot button in the top right corner holds the menu, including the guide on how to use the app.$\r$\n$\r$\nMade by Abdelrhman Walid Ali."
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_LICENSE "license.txt"
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_WELCOME
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "English"

Section "Install"
  SetOutPath "$INSTDIR"
  File "index.html"
  File "icon.ico"
  File "Reaction Bench.exe"
  File "license.txt"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  CreateDirectory "$SMPROGRAMS\Reaction Bench"
  CreateShortCut "$SMPROGRAMS\Reaction Bench\Reaction Bench.lnk" "$INSTDIR\Reaction Bench.exe" "" "$INSTDIR\icon.ico" 0
  CreateShortCut "$DESKTOP\Reaction Bench.lnk" "$INSTDIR\Reaction Bench.exe" "" "$INSTDIR\icon.ico" 0
  WriteRegStr HKCU "Software\ReactionBench" "InstallDir" "$INSTDIR"
  Call RegUn
SectionEnd
Function RegUn
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\ReactionBench" "DisplayName" "Reaction Bench"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\ReactionBench" "DisplayVersion" "2.3.2"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\ReactionBench" "DisplayIcon" "$INSTDIR\icon.ico"
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\ReactionBench" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\ReactionBench" "Publisher" "Abdelrhman Walid Ali"
FunctionEnd
Section "Uninstall"
  Delete "$INSTDIR\index.html"
  Delete "$INSTDIR\icon.ico"
  Delete "$INSTDIR\Reaction Bench.exe"
  Delete "$INSTDIR\license.txt"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir /r "$INSTDIR\profile"
  RMDir "$INSTDIR"
  Delete "$DESKTOP\Reaction Bench.lnk"
  RMDir /r "$SMPROGRAMS\Reaction Bench"
  RMDir /r "$LOCALAPPDATA\ReactionBench\profile"
  DeleteRegKey HKCU "Software\ReactionBench"
  DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\ReactionBench"
SectionEnd

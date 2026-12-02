Unicode true
SilentInstall silent
RequestExecutionLevel user
OutFile "Reaction Bench.exe"
Icon "icon.ico"
VIProductVersion "2.3.1.0"
VIAddVersionKey /LANG=1033 "ProductName" "Reaction Bench"
VIAddVersionKey /LANG=1033 "CompanyName" "Abdelrhman Walid Ali"
VIAddVersionKey /LANG=1033 "FileDescription" "Reaction Bench"
VIAddVersionKey /LANG=1033 "FileVersion" "2.3.1.0"
VIAddVersionKey /LANG=1033 "ProductVersion" "2.3.1"
VIAddVersionKey /LANG=1033 "LegalCopyright" "Made by Abdelrhman Walid Ali"
Section
  ; build file:/// URL with forward slashes
  StrCpy $1 "$EXEDIR\index.html"
  StrCpy $2 ""
  StrCpy $3 0
  loop:
    StrCpy $4 $1 1 $3
    StrCmp $4 "" done
    StrCmp $4 "\" 0 +2
      StrCpy $4 "/"
    StrCpy $2 "$2$4"
    IntOp $3 $3 + 1
    Goto loop
  done:
  StrCpy $5 "file:///$2?app=1"
  CreateDirectory "$LOCALAPPDATA\ReactionBench\profile"
  StrCpy $6 '--app="$5" --user-data-dir="$LOCALAPPDATA\ReactionBench\profile" --start-maximized --no-first-run --no-default-browser-check'
  StrCpy $0 "$PROGRAMFILES32\Microsoft\Edge\Application\msedge.exe"
  IfFileExists $0 run
  StrCpy $0 "$PROGRAMFILES64\Microsoft\Edge\Application\msedge.exe"
  IfFileExists $0 run
  StrCpy $0 "$PROGRAMFILES64\Google\Chrome\Application\chrome.exe"
  IfFileExists $0 run
  StrCpy $0 "$PROGRAMFILES32\Google\Chrome\Application\chrome.exe"
  IfFileExists $0 run
  StrCpy $0 "$LOCALAPPDATA\Google\Chrome\Application\chrome.exe"
  IfFileExists $0 run
  ExecShell "open" "$5"
  Goto end
  run:
  Exec '"$0" $6'
  end:
SectionEnd

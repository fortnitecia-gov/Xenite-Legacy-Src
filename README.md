# Xenite Legacy

This folder contains **Xenite Legacy**, a Windows x64 WPF desktop application (.NET 9.0), along with artifacts extracted during static inspection.

## Contents

| Path | Description |
|---|---|
| Xenite Legacy.exe | Original application binary (PE x64, Windows GUI). |
| Xenite Legacy.dll | Managed .NET payload extracted from the executable overlay. |
| overlay.bin | Overlay data extracted from the executable (contains app metadata such as untimeconfig/deps information). |
| XeniteLegacy_src/ | ILSpy (ilspycmd) decompilation output from the extracted DLL. |
| XeniteLegacy_src2/ | Additional ILSpy output generated during inspection. |

## What the app appears to be

Based on embedded metadata and decompiled type names, the app is a WPF (Xenite_Legacy) UI with views/dialogs including:

- MainWindow
- GameplayOptionsDialog (includes Epic account/login-related UI elements)
- KeyManagerDialog / KeyDialog
- StatChangerView
- ItemChangerView
- TestingView

Embedded dependency metadata indicates use of packages including:
- Newtonsoft.Json (13.0.4)
- Titanium.Web.Proxy (3.2.0)
- Costura.Fody (6.0.0)

## Technical notes

- The executable is a .NET app host with an embedded managed payload (not a native-only program).
- The managed payload is **obfuscated/protected**. ILSpy can recover type/member structure, but many method bodies are not meaningfully decompiled (stubs/empty), so full source recovery is not possible from static decompilation alone.
- Inspection was performed with pefile and ilspycmd (ICSharpCode.Decompiler).

## Status / limitations

- This repository/folder does **not** contain original source code.
- The decompiled output in XeniteLegacy_src/ is for analysis/reference only and is not a complete, buildable source reconstruction.
- Any fixes or feature updates (including compatibility with newer Epic launcher/auth flows) require access to the original source and a supported integration approach from the original developer/owner.

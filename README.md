<div align="center">
 
# ⚡ XENITE LEGACY
### Static Inspection Dossier
 
`PE32+` · `x64` · `.NET 9.0` · `WPF` · 🔒 **obfuscated payload**
 
</div>
 
---
 
> 🧪 A static teardown of **Xenite Legacy**, a Windows desktop app, plus everything pulled out of it along the way.
>
> ⚠️ **Not safe to run.** See [Security](#️-security-notes) before you do anything else.
 
---
 
## 🗂️ What's in the folder
 
| 📄 Path | 🔎 What it is |
|---|---|
| `Xenite Legacy.exe` | The original binary — PE x64, Windows GUI app host |
| `Xenite Legacy.dll` | Managed .NET payload, pulled from the exe's overlay |
| `overlay.bin` | Raw overlay data (runtimeconfig / deps metadata lives here) |
| `XeniteLegacy_src/` | 🧩 ILSpy decompilation output, pass 1 |
| `XeniteLegacy_src2/` | 🧩 ILSpy decompilation output, pass 2 |
 
---
 
## 🖼️ The shape of the app
 
Type names recovered from decompilation (`Xenite_Legacy` namespace) point to a WPF app built around these screens:
 
```
MainWindow
 ├─ GameplayOptionsDialog   (Epic account / login UI lives here)
 ├─ KeyManagerDialog / KeyDialog
 ├─ StatChangerView
 ├─ ItemChangerView
 └─ TestingView
```
 
**📦 Dependencies baked in:**
 
| Package | Version | Role |
|---|---|---|
| 🧵 Newtonsoft.Json | 13.0.4 | JSON (de)serialisation |
| 🌐 Titanium.Web.Proxy | 3.2.0 | In-process HTTP(S) proxy |
| 🔗 Costura.Fody | 6.0.0 | Embeds dependencies into the exe |
 
---
 
## ⚠️ Security notes
 
This isn't a neutral utility — it bundles an HTTP(S) interception proxy next to Epic login UI. Treat it like unknown software, because that's exactly what it is.
 
- 🕵️ A bundled proxy can read (and rewrite) your web traffic, HTTPS included, if it installs a trusted root cert.
- 🎮 Stat/item-changing tools of this kind routinely violate game ToS and risk account bans.
- 🙈 Obfuscation means static analysis can't confirm *everything* it does at runtime.
 
**🧯 If you've already run it:**
 
1. ❌ Quit it, and check Windows proxy settings are back to normal
2. 🔐 Open `certmgr.msc` / `certlm.msc` → **Trusted Root Certification Authorities** → remove anything unfamiliar
3. 🧼 Full malware scan
4. 🔑 Rotate your Epic password, kill other sessions, turn on 2FA
 
---
 
## 🔬 Technical notes
 
- The exe is a **.NET app host** — a native launcher wrapping a managed payload, not a pure native binary.
- The payload is **obfuscated/protected**: ILSpy recovers type and member *structure*, but plenty of method bodies decompile to stubs. Full source recovery isn't possible from static analysis alone.
- Tooling used: `pefile` for PE inspection, `ilspycmd` (ICSharpCode.Decompiler) for the .NET decompile.
 
---
 
## 🚧 Status & limitations
 
- ❌ No original source code lives here — this is reconstruction, not recovery.
- 🧩 `XeniteLegacy_src/` is reference material only; it won't compile back into a working app.
- 🛠️ Any real fix or feature work — including making it talk to newer Epic launcher/auth flows — needs the *actual* source and a legitimate integration path from the original developer.
 
---
 
<div align="center">
 
*Static analysis only · nothing here was executed*
 
</div>
 

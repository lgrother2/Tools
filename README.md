# Kral Tools

Kral Tools is a personal Windows utility hub. The project includes the dashboard and a standalone monitor brightness app named **Monitör Parlaklık**.

## Monitor brightness app
<img width="501" height="559" alt="image" src="https://github.com/user-attachments/assets/826b711d-9148-4405-960b-899b50025699" />

`dist/Monitor-Parlaklik.exe` is the compiled Windows application. It finds connected physical monitors through Windows display APIs, reads the monitor model from the local Windows display registry, and controls brightness over DDC/CI. Moving the slider applies the new level immediately. The dim button restores the last brightness level.

The monitor must support DDC/CI and have it enabled in its on-screen settings menu.

## Build the brightness app

On Windows with the .NET Framework C# compiler installed, run:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ /win32icon:Kral-Parlaklik.ico /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /out:dist\Monitor-Parlaklik.exe BrightnessApp.cs
```

`MakeIcon.ps1` regenerates the icon asset.

## Dashboard

Open `index.html` to preview the tools dashboard in a browser. Run `npm install` followed by `npm start` to launch the Electron desktop shell. The dashboard includes a brightness card, which uses the Electron bridge when available.

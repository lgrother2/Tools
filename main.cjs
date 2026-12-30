const { app, BrowserWindow, ipcMain } = require('electron');
const { execFile } = require('node:child_process');
const path = require('node:path');

function runPowerShell(script, args = []) {
  return new Promise((resolve, reject) => {
    execFile('powershell.exe', ['-NoProfile', '-NonInteractive', '-ExecutionPolicy', 'Bypass', '-Command', script, ...args.map(String)], { windowsHide: true, timeout: 10000 }, (error, stdout, stderr) => {
      if (error) return reject(new Error((stderr || error.message).trim()));
      resolve(stdout.trim());
    });
  });
}

ipcMain.handle('brightness:get', async () => {
  const script = "$m = Get-WmiObject -Namespace root/wmi -Class WmiMonitorBrightness -ErrorAction Stop | Select-Object -First 1; if ($null -eq $m) { throw 'Windows parlaklık denetimini destekleyen ekran bulunamadı.' }; [int]$m.CurrentBrightness";
  const value = Number(await runPowerShell(script));
  if (!Number.isFinite(value)) throw new Error('Ekran parlaklığı okunamadı.');
  return Math.max(0, Math.min(100, value));
});

ipcMain.handle('brightness:set', async (_event, level) => {
  if (!Number.isInteger(level) || level < 0 || level > 100) throw new Error('Parlaklık 0 ile 100 arasında olmalı.');
  const script = "$m = Get-WmiObject -Namespace root/wmi -Class WmiMonitorBrightnessMethods -ErrorAction Stop | Select-Object -First 1; if ($null -eq $m) { throw 'Windows parlaklık denetimini destekleyen ekran bulunamadı.' }; $m.WmiSetBrightness(1, [byte]$args[0]) | Out-Null";
  await runPowerShell(script, [level]);
  return true;
});

function createWindow() {
  const window = new BrowserWindow({
    width: 1280,
    height: 850,
    minWidth: 760,
    minHeight: 600,
    backgroundColor: '#0d0e13',
    title: 'Kral Tools',
    webPreferences: { preload: path.join(__dirname, 'preload.cjs'), contextIsolation: true, nodeIntegration: false }
  });
  window.loadFile(path.join(__dirname, 'index.html'));
}

app.whenReady().then(() => {
  createWindow();
  app.on('activate', () => { if (BrowserWindow.getAllWindows().length === 0) createWindow(); });
});
app.on('window-all-closed', () => { if (process.platform !== 'darwin') app.quit(); });

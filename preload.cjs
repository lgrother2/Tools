const { contextBridge, ipcRenderer } = require('electron');

contextBridge.exposeInMainWorld('kralTools', {
  getBrightness: () => ipcRenderer.invoke('brightness:get'),
  setBrightness: (level) => ipcRenderer.invoke('brightness:set', level)
});

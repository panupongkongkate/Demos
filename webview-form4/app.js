const toHost = document.getElementById('toHost');
const sendToHost = document.getElementById('sendToHost');
const fromHost = document.getElementById('fromHost');

sendToHost.addEventListener('click', () => {
  const text = toHost.value.trim();
  if (!text) {
    return;
  }

  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.postMessage(text);
    toHost.value = '';
  }
});

if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener('message', (event) => {
    const payload = event.data;
    fromHost.textContent = typeof payload === 'string'
      ? payload
      : JSON.stringify(payload, null, 2);
  });
}

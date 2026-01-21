// ฟอร์ม 3: รับข้อความจาก C# แล้วแสดงบนหน้าเว็บ

// กล่องแสดงผลข้อความที่รับมาจาก C#
const fromHost = document.getElementById('fromHost');

// ตรวจว่ากำลังรันอยู่ใน WebView2 หรือไม่
if (window.chrome && window.chrome.webview) {
  // ฟังอีเวนต์เมื่อ C# ส่งข้อความมา
  window.chrome.webview.addEventListener('message', (event) => {
    // ข้อมูลที่ส่งมาจะอยู่ใน event.data
    const payload = event.data;

    // ถ้าเป็น string แสดงตรงๆ
    // ถ้าเป็น object แปลงเป็น JSON เพื่ออ่านง่าย
    fromHost.textContent = typeof payload === 'string'
      ? payload
      : JSON.stringify(payload, null, 2);
  });
} else {
  // ถ้าไม่ได้รันใน WebView2 ให้แจ้งเตือนบนหน้าจอ
  fromHost.textContent = 'WebView2 bridge not available.';
}

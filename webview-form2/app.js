// ฟอร์ม 2: ส่งข้อความจาก HTML ไปยัง C# ผ่าน WebView2

// ช่องกรอกข้อความ
const toHost = document.getElementById('toHost');
// ปุ่มกดเพื่อส่งข้อความ
const sendToHost = document.getElementById('sendToHost');
// แสดงสถานะให้ผู้ใช้รู้ว่าเกิดอะไรขึ้น
const status = document.getElementById('status');

// ฟังก์ชันเล็กๆ สำหรับอัปเดตข้อความสถานะ
function setStatus(text) {
  status.textContent = text;
}

// เมื่อผู้ใช้กดปุ่ม ส่งข้อความไปที่ฝั่ง C#
sendToHost.addEventListener('click', () => {
  // อ่านข้อความจากช่องกรอกและตัดช่องว่างหัว/ท้าย
  const text = toHost.value.trim();

  // ถ้าไม่มีข้อความ ให้แจ้งเตือนผู้ใช้
  if (!text) {
    setStatus('Please type a message first.');
    return;
  }

  // ตรวจว่ากำลังรันใน WebView2 หรือไม่
  if (window.chrome && window.chrome.webview) {
    // ส่งข้อความไปที่ C# แบบ string ธรรมดา
    window.chrome.webview.postMessage(text);

    // อัปเดตสถานะให้รู้ว่าส่งสำเร็จ
    setStatus('Sent to C#. Check MessageBox.');

    // ล้างกล่องข้อความหลังส่งเสร็จ
    toHost.value = '';
  } else {
    // ถ้าไม่ได้อยู่ใน WebView2 ให้แจ้งเตือน
    setStatus('WebView2 bridge not available.');
  }
});

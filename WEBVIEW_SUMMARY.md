# สรุปการเชื่อม HTML <-> C# (WebView2)

## หลักการส่ง/รับข้อความ
- **HTML -> C#** ใช้ `window.chrome.webview.postMessage(...)`
- **C# -> HTML** ใช้ `CoreWebView2.PostWebMessageAsString(...)` หรือ `PostWebMessageAsJson(...)`
- **รับใน HTML** ต้องฟัง event ชื่อ `message` เท่านั้น:
  ```js
  window.chrome.webview.addEventListener('message', (event) => {
    const data = event.data;
  });
  ```
- **รับใน C#** ใช้ `WebMessageReceived` แล้วอ่านด้วย:
  - `args.TryGetWebMessageAsString()` สำหรับข้อความธรรมดา
  - `args.WebMessageAsJson` สำหรับ JSON

## JSON ส่งได้ไหม?
- ส่ง JSON จาก HTML ได้:
  ```js
  window.chrome.webview.postMessage({ type: 'demo', text: 'hello' });
  ```
- ฝั่ง C# จะอ่านเป็น JSON string แล้ว deserialize เอง:
  ```csharp
  webView21.CoreWebView2.WebMessageReceived += (_, args) =>
  {
      var json = args.WebMessageAsJson;
      var payload = JsonSerializer.Deserialize<MyPayload>(json);
  };
  ```

## โครงสร้างโปรเจกต์ตอนนี้
- **Form1**: หน้าต่างเลือกเปิด Form2 หรือ Form3
- **Form2**: HTML -> C# (แสดง MessageBox)
  - HTML: `F:\repos\Demos\webview-form2\index.html`
  - JS: `F:\repos\Demos\webview-form2\app.js`
- **Form3**: มี 2 หน้าต่าง
  - หน้าต่าง C# ใส่ข้อความ แล้วส่งไป HTML
  - หน้าต่าง HTML แสดงข้อความจาก C#
  - HTML: `F:\repos\Demos\webview-form3\index.html`
  - JS: `F:\repos\Demos\webview-form3\app.js`

## หมายเหตุสำคัญ
- Event ใน HTML ต้องเป็น `message` เท่านั้น (เปลี่ยนชื่อไม่ได้)
- ถ้าส่งเป็น JSON จาก C# ให้ใช้ `PostWebMessageAsJson(...)`
- ถ้าส่งเป็น string ธรรมดา ให้ใช้ `PostWebMessageAsString(...)`
- ต้อง `EnsureCoreWebView2Async()` ก่อนส่ง/รับทุกครั้ง
- ฝั่ง C# ควรรอ `NavigationCompleted` ก่อนส่งไป HTML
- ฝั่ง HTML ต้องรันใน WebView2 (`window.chrome.webview` ต้องมี)
- ไฟล์ local ให้แปลงเป็น `new Uri(path).AbsoluteUri` ก่อนนำทาง
- ถ้าข้อมูลเยอะ แนะนำส่ง JSON แล้ว deserialize ให้ชัดเจน

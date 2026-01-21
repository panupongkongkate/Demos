# Demos (WebView2)

โปรเจกต์ตัวอย่าง WinForms + WebView2 สำหรับสาธิตการสื่อสารสองทางระหว่าง C# และ HTML/JavaScript

![Demo screenshot](Capture.PNG)

## ฟีเจอร์หลัก
- HTML ส่งข้อความไป C# ผ่าน WebView2 (MessageBox)
- C# ส่งข้อความไป HTML เพื่อแสดงผลบนหน้าเว็บ
- ตัวอย่างแบบแยกฟอร์ม และแบบสองหน้าต่าง (C# + HTML) ที่รับส่งกันได้

## โครงสร้างเดโม
- **Form1**: หน้าต่างเลือกเปิดเดโม
- **Form2**: HTML -> C# (แสดง MessageBox)
  - `F:\repos\Demos\webview-form2\index.html`
  - `F:\repos\Demos\webview-form2\app.js`
- **Form3**: C# -> HTML (เปิด 2 หน้าต่าง)
  - C# ใส่ข้อความ แล้วส่งไป HTML
  - HTML แสดงข้อความจาก C#
  - `F:\repos\Demos\webview-form3\index.html`
  - `F:\repos\Demos\webview-form3\app.js`
- **Form4**: Two-way (เปิด 2 หน้าต่าง)
  - ทั้งฝั่ง C# และ HTML มี input ส่งข้อความหาอีกฝั่ง
  - `F:\repos\Demos\webview-form4\index.html`
  - `F:\repos\Demos\webview-form4\app.js`

## วิธีใช้งาน
1) เปิดโปรเจกต์และรันด้วย Visual Studio
2) ที่หน้า Form1 เลือกเดโมที่ต้องการ (Form2, Form3, Form4)

## ไฟล์สรุปเพิ่มเติม
- `F:\repos\Demos\WEBVIEW_SUMMARY.md`

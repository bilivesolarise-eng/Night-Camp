Night Camp

Run Night Camp.exe from this folder. This client loads the current game from
https://play.nightcamp.app and requires an internet connection to play.

The client uses the Microsoft Edge WebView2 Runtime installed on Windows. It does
not open Chrome or Edge as a separate browser and does not use another browser's
profile or cache. Keep this folder writable so the client can save its BrowserData,
including the WebView2 profile, cookies, session, and disk cache. The browser cache
is stored under BrowserData\EBWebView\Default\Cache next to the executable.

This client is a WebView2 game launcher. It includes Back, Reload, and Fullscreen controls

# Night Camp

ตัวเปิดเกม Windows แบบ standalone client สำหรับ `https://play.nightcamp.app` เกมยังเชื่อมต่อ
เว็บไซต์และเซิร์ฟเวอร์ทางการเพื่อโหลดแพตช์และเล่นออนไลน์ แต่ไม่เปิด Chrome/Edge และไม่ใช้
โปรไฟล์หรือแคชของ browser อื่น

## Build

ต้องใช้ .NET 8 SDK และ Windows PowerShell และต้องติดตั้ง Microsoft Edge WebView2 Runtime
ไว้ใน Windows:

```powershell
.\build-client.ps1
```

หรือดับเบิลคลิก [build-client.bat](./build-client.bat) เพื่อ publish จาก Windows ได้ทันที
โดยต้องปิด Night Camp ก่อน

ใช้ไอคอนจาก `Icon_Png.png` ที่แปลงเป็น `Icon.ico` ฝังใน EXE และแสดงบน title bar
กับ taskbar

ผลลัพธ์อยู่ใน `Build\NightCamp\` โดยมี `Night Camp.exe` และ `BrowserData`
ไม่มีโฟลเดอร์ Updates, ZIP หรือการดาวน์โหลด/แพ็ก WebView2 Runtime

## พฤติกรรมการทำงาน

- เกมโหลดจาก URL ทางการทุกครั้งที่เปิดหรือกดรีโหลด เพื่อรับแพตช์ล่าสุดและเล่นออนไลน์
- ตัว client ใช้ WebView2 Runtime ที่ติดตั้งอยู่ใน Windows ไม่ได้เปิด Chrome/Edge
  เป็น browser แยก และ runtime จะอัปเดตตามวิธีติดตั้งบนเครื่อง
- Cookies, session และ WebView2 disk cache เก็บใน
  `BrowserData\EBWebView\Default\Cache` ข้าง EXE ไม่ใช้ `%LOCALAPPDATA%` หรือ
  browser profile ของระบบ; โฟลเดอร์ client ต้องเขียนได้
- ใช้ HTTP cache ภายใน WebView2 โดยไม่มีระบบคัดลอก
- เกมเชื่อมต่ออินเทอร์เน็ตและเซิร์ฟเวอร์ทางการ

ปุ่มลัด: `F11` สลับเต็มจอ และ `Esc` ออกจากเต็มจอ

ตัว client มีเฉพาะตัวเปิดเกม WebView2 พร้อมปุ่มย้อนกลับ รีโหลด และเต็มจอ

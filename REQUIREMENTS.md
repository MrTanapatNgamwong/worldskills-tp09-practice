# Requirements — สิ่งที่ต้องมีเพื่อรันงานในรีโปนี้

สรุปทุกอย่างที่ต้องติดตั้งและเตรียม ถ้าจะรันงานทั้งหมดใน repo นี้ตั้งแต่ต้นจนจบ

## 1. ระบบปฏิบัติการ

**Windows 10/11** เท่านั้น เพราะงานผูกกับ Windows Forms (.NET Framework), SQL Server Express
และ Power BI Desktop ซึ่งไม่มีเวอร์ชันบน macOS/Linux

ส่วน `s1-data-analysis/` รันข้ามแพลตฟอร์มได้ ใช้แค่ Python

## 2. เครื่องมือหลัก

| เครื่องมือ | เวอร์ชันที่ใช้ซ้อม | ใช้กับส่วนไหน |
|---|---|---|
| Visual Studio 2022 | Community ขึ้นไป | เปิด `.sln` ทั้งหมด |
| .NET SDK | **8.0** | `s3-api-and-desktop/Session3`, `s3-unit-tests` |
| .NET Framework Developer Pack | **4.7.2** | แอป WinForms `Session3_DesktopApp.exe` |
| SQL Server Express | 2019 ขึ้นไป (instance `.\SQLEXPRESS`) | ฐานข้อมูลของ API |
| SQL Server Management Studio | 19 ขึ้นไป | สร้างฐานข้อมูลและ import ข้อมูล |
| Python | **3.12** | `s1-data-analysis` |
| Power BI Desktop | เวอร์ชันล่าสุด | เปิด `s7-powerbi/*.pbix` |
| Microsoft Visio | 2019 ขึ้นไป | เปิด `s2-api-design/USECASTDIAGRAM.vsdx` |
| Microsoft Word | 2019 ขึ้นไป | เปิด `s2-api-design/api design.docx` |

### Workload ของ Visual Studio ที่ต้องติ๊ก

- ASP.NET and web development
- .NET desktop development
- Data storage and processing
- Python development (ถ้าจะเปิด `.pyproj` ผ่าน Visual Studio)

## 3. แพ็กเกจ

### Python (`s1-data-analysis`)

```bash
pip install pandas numpy matplotlib statsmodels scikit-learn python-dateutil
```

### NuGet (ติดตั้งอัตโนมัติตอน build)

- API — `Microsoft.EntityFrameworkCore` 9.0.1, `Microsoft.EntityFrameworkCore.SqlServer` 9.0.1,
  `Microsoft.EntityFrameworkCore.Tools` 9.0.1, `Swashbuckle.AspNetCore` 6.6.2
- WinForms — `System.Text.Json` 9.0.1 และ dependency ตาม `packages.config` (targetFramework net472)
- Unit tests — `NUnit` 3.14.0, `NUnit3TestAdapter` 4.5.0, `Microsoft.NET.Test.Sdk` 17.8.0,
  `coverlet.collector` 6.0.0

## 4. ข้อมูลและไฟล์จากโจทย์ (ไม่ได้อยู่ในรีโปนี้)

รีโปนี้เก็บเฉพาะงานที่ผมเขียนเอง ไฟล์ด้านล่างเป็นของชุดโจทย์ WSC2024 TP09 ต้องหามาวางเอง
(ผมเก็บสำเนาไว้ใน private repo `worldskills-tp09-task` และ `worldskills-tp09-brand-assets`)

| ไฟล์ | เอาไปวางที่ | ใช้ทำอะไร |
|---|---|---|
| `customers.csv`, `products.csv`, `sales_transactions.csv` | `s1-data-analysis/` | input ของโมดูล 1–2 |
| `Session3_DatabaseSchema.sql` | รันใน SSMS | สร้างตารางของฐานข้อมูล `BelleCroissantLyonnais` |
| `Session7_Database_Schema.sql` + ชุด CSV ของ S7 | รันใน SSMS | ตารางปลายทางของ dashboard |
| Belle Croissant Lyonnais Style Guide + ฟอนต์ + โลโก้ | ใช้อ้างอิงตอนทำกราฟ/หน้าจอ | สี ฟอนต์ และโลโก้ตามแบรนด์ |

## 5. ลำดับการตั้งค่า

1. **ฐานข้อมูล** — ติดตั้ง SQL Server Express ให้ instance ชื่อ `.\SQLEXPRESS` แล้วสร้างฐานข้อมูล
   ชื่อ `BelleCroissantLyonnais` และรันสคริปต์สคีมาจากโจทย์
2. **connection string** — แก้ `s3-api-and-desktop/Session3/Model/BelleCroissantLyonnaisDbContext.cs`
   เมธอด `OnConfiguring` เปลี่ยน `YOUR_USER` / `YOUR_PASSWORD` เป็นบัญชีของเครื่องตัวเอง
   (รูปแบบเต็มดูที่ `Session3/appsettings.Example.json`)
3. **รัน API** — เปิด `s3-api-and-desktop/Session3.sln` แล้ว run โปรเจกต์ `Session3`
   ค่าเริ่มต้นจะขึ้นที่ `https://localhost:7232` และเปิด Swagger UI ให้ทดสอบได้
4. **รันแอปเดสก์ท็อป** — ตั้งโปรเจกต์ `Session3_DesktopApp.exe` เป็น startup แล้วรัน
   ถ้าพอร์ตของ API ไม่ใช่ 7232 ต้องแก้ URL ใน `Form1.cs` ก่อน
5. **unit tests** — เปิด `s3-unit-tests/BakeryInventoryTesting.sln` แล้วรัน Test Explorer
   (ไม่ต้องใช้ฐานข้อมูล รันได้เลย)
6. **data analysis** — วาง CSV ของโจทย์ใน `s1-data-analysis/` แล้วรัน `Session1_2.py` ก่อน
   เพื่อสร้าง `*_cleaned.csv` จากนั้นรันโมดูลอื่นตามลำดับเลข
7. **Power BI** — เปิด `s7-powerbi/BelleCroissantLyonnais_Dashboard.pbix` แล้วแก้ data source
   ให้ชี้มาที่ SQL Server ของเครื่องตัวเอง จากนั้นกด Refresh

## 6. พอร์ตและค่าที่ชนกันได้

| ค่า | ใช้ที่ไหน | แก้ได้ที่ |
|---|---|---|
| `https://localhost:7232` | API และ URL ที่แอป WinForms เรียก | `Session3/Properties/launchSettings.json` และ `Form1.cs` |
| `.\SQLEXPRESS` | instance ฐานข้อมูล | `BelleCroissantLyonnaisDbContext.cs` |
| `BelleCroissantLyonnais` | ชื่อฐานข้อมูล | `BelleCroissantLyonnaisDbContext.cs` |

## 7. ข้อควรรู้

- API ในรีโปนี้ **ไม่มี authentication** (โจทย์ข้อ 3.2.4 กำหนดให้ใช้ Basic Auth แต่ผมซ้อมส่วนนั้น
  แยกไว้และทำไม่เสร็จ) อย่านำไปใช้งานจริงโดยไม่เพิ่มการยืนยันตัวตนก่อน
- connection string ถูกฝังไว้ในโค้ดตามที่ EF Core scaffold สร้างมา ถ้าจะต่อยอดจริงควรย้ายไป
  `appsettings.json` หรือ user secrets
- ผลลัพธ์ใน `s1-data-analysis/outputs/` เป็นของรอบที่ผมรันไว้แล้ว รันใหม่แล้วตัวเลขจะเปลี่ยน
  ตามชุดข้อมูลที่ใช้

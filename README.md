# WorldSkills TP09 — Belle Croissant Lyonnais (งานซ้อม)

งานซ้อมของผมสำหรับโจทย์ **WSC2024 Test Project 09 — IT Software Solutions for Business**
(สาขาเทคโนโลยีสารสนเทศ) ซ้อมช่วงกุมภาพันธ์–มีนาคม 2025

repo นี้เป็น **archive** ของงานที่ทำเสร็จแล้ว ไม่ได้พัฒนาต่อ และเก็บเฉพาะโค้ด/เอกสารที่ผมเขียนเอง
ไม่มีไฟล์โจทย์ marking scheme ชุดข้อมูลต้นฉบับ หรือ asset ของ WorldSkills อยู่ใน repo

---

## โจทย์คืออะไร

**สถานการณ์สมมติ:** *Belle Croissant Lyonnais* ร้านเบเกอรี่/ขนมอบชื่อดังในเมืองลียง ประเทศฝรั่งเศส
สะสมข้อมูลการขาย ลูกค้า และสินค้าไว้จำนวนมาก ต้องการปรับระบบงานให้ทันสมัย ตั้งแต่การวิเคราะห์ข้อมูล
ออกแบบระบบ พัฒนาแอปพลิเคชันให้พนักงานใช้ ไปจนถึงทำ dashboard ให้ผู้บริหาร

ผู้เข้าแข่งขันรับบทเป็นทีมพัฒนาซอฟต์แวร์ที่ร้านจ้างมา และต้องส่งมอบงานเป็น **7 เซสชัน** แต่ละเซสชัน
จับเวลาแยกกันและมีไฟล์ deliverable ที่กำหนดชื่อไว้ชัดเจน

| เซสชัน | โจทย์สั่งให้ทำ |
|---|---|
| **S1 — Data Analysis** | วิเคราะห์ข้อมูลการขาย/ลูกค้า/สินค้า 10 โมดูล: โหลดและสำรวจข้อมูล, ทำความสะอาดข้อมูล, เทรนด์ยอดขายรายเดือน, ผลงานสินค้า, วิเคราะห์ลูกค้า, พยากรณ์ด้วย ARIMA, แบ่งกลุ่มลูกค้า, วิเคราะห์ราคา, คำนวณ CLTV, วิเคราะห์ churn |
| **S2 — Design** | รวบรวมความต้องการจาก Business Model Canvas + User Personas แล้วออกแบบ use case diagram, ERD (3NF), wireframe หน้าจอพนักงาน และ REST API สำหรับจัดการลูกค้า |
| **S3 — Full-stack Dev** | สร้างฐานข้อมูล, เขียน .NET Web API (products / customers / orders) พร้อม validation และ authentication, ทำแอปเดสก์ท็อปให้พนักงานจัดการสินค้าและออเดอร์, เขียน acceptance test และ unit test (nUnit) ของระบบคลังเบเกอรี่ |
| **S4 — User Management** | ออกแบบฐานข้อมูลผู้ใช้ + API จัดการผู้ใช้ และหน้าจอสมัครสมาชิก / เข้าสู่ระบบ / ลืมรหัสผ่าน / โปรไฟล์ |
| **S5 — Promotion & Loyalty** | ฐานข้อมูลโปรโมชันและโปรแกรมสะสมแต้ม พร้อมหน้าจอจัดการโปรโมชันและจัดการลูกค้าสมาชิก |
| **S6 — Custom Orders** | ฐานข้อมูลและ API สำหรับสั่งทำสินค้าแบบกำหนดเอง พร้อมหน้าแคตตาล็อกสินค้าและหน้ารายละเอียด/ปรับแต่งสินค้า |
| **S7 — Business Intelligence** | นำข้อมูล feedback, โซเชียลมีเดีย, ทราฟฟิกเว็บ และโปรแกรมสะสมแต้ม เข้าฐานข้อมูล แล้วทำ dashboard Power BI 4 หน้าพร้อมตัวกรองและการวิเคราะห์ sentiment |

ผมซ้อม **S1, S2, S3 และ S7** ส่วน S4–S6 ไม่ได้ลงมือ

---

## ในรีโปนี้มีอะไร

| โฟลเดอร์ | ทำตามโจทย์ข้อไหน | เนื้อหา |
|---|---|---|
| `s1-data-analysis/` | **S1 ครบทั้ง 10 โมดูล (1.1–1.10)** | สคริปต์ Python 10 ไฟล์ + ผลลัพธ์ที่รันไว้แล้วใน `outputs/` (กราฟ PDF 3 ไฟล์, CSV 6 ไฟล์, รายงานสำรวจข้อมูล) |
| `s2-api-design/` | **S2 ข้อ 2.1 และ 2.4** | use case diagram (Visio) และ REST API design ของ customer ตามชื่อไฟล์ deliverable ที่โจทย์กำหนด — ข้อ 2.2 ERD กับ 2.3 wireframe ไม่ได้ทำ |
| `s3-api-and-desktop/` | **S3 ข้อ 3.2, 3.3, 3.4** | ASP.NET Core Web API (products / customers / orders / orderitems) + แอป WinForms 5 ฟอร์มที่เรียก API ผ่าน `HttpClient` |
| `s3-unit-tests/` | **S3 ข้อ 3.6 ครบ** | คลาส `BakeryItem`, `BakeryInventory` (`AddItem` / `RemoveItems` / `GetTotalValue` / `IsExpired`) พร้อม nUnit 5 เคส |
| `s7-powerbi/` | **S7 ข้อ 7.1–7.2** | dashboard Power BI 4 หน้าตามที่โจทย์กำหนด (Customer Feedback, Social Media, Website Traffic, Loyalty Program) ใช้ line / pie / donut / bar chart, card และ slicer + สคริปต์ SQL นำข้อมูลเข้า warehouse |
| `docs/api-endpoints.txt` | deliverable `Session3_API_Endpoints.txt` | เอกสารอธิบาย endpoint ทั้งหมดของ API พร้อมตัวอย่าง JSON |

### สิ่งที่โจทย์สั่งแต่ไม่ได้อยู่ในรีโปนี้

- **Authentication ของ API (ข้อ 3.2.4)** — โจทย์กำหนดให้ใช้ Basic Authentication ผมซ้อมส่วนนี้แยกเป็น JWT
  ต่างหากและทำไม่เสร็จ จึงไม่ได้เอามารวม API ในรีโปนี้จึงยังเปิดให้เรียกได้โดยไม่ต้องยืนยันตัวตน
- **Acceptance test (ข้อ 3.5)** — ตัวแอป Flask ที่ใช้ทดสอบเป็นไฟล์ที่โจทย์แถมมาให้ ไม่ใช่งานที่ผมเขียน
  จึงไม่นำมาเผยแพร่ซ้ำ
- **S4, S5, S6** — ไม่ได้ลงมือซ้อม

---

## วิธีรัน

รายการเครื่องมือ แพ็กเกจ ฐานข้อมูล และลำดับการตั้งค่าทั้งหมดอยู่ใน [REQUIREMENTS.md](REQUIREMENTS.md)

### s1-data-analysis

```bash
pip install pandas numpy matplotlib statsmodels scikit-learn
python Session1_2.py    # ทำความสะอาดข้อมูลก่อน แล้วจึงรันโมดูลอื่น
```

ต้องวางไฟล์ `customers.csv`, `products.csv`, `sales_transactions.csv` จากชุดข้อมูลของโจทย์ไว้ใน
โฟลเดอร์เดียวกันก่อน โมดูล 2 จะสร้างไฟล์ `*_cleaned.csv` ที่โมดูลอื่นเรียกใช้ต่อ
ผลลัพธ์ตัวอย่างที่ผมรันไว้แล้วดูได้ใน `outputs/`

### s3-api-and-desktop

API ใช้ Entity Framework Core ต่อ SQL Server Express — connection string อยู่ใน
`Session3/Model/BelleCroissantLyonnaisDbContext.cs` (`OnConfiguring`) และถูกแทนที่ด้วย
`YOUR_USER` / `YOUR_PASSWORD` ไว้ ต้องใส่ค่าของเครื่องตัวเองก่อนรัน
(ดูรูปแบบได้ที่ `Session3/appsettings.Example.json`)

endpoint ที่ทำไว้:

```
GET    /api/customers           GET /api/customers/{id}
POST   /api/customers           PUT /api/customers
GET    /api/products            GET /api/products/{id}
POST   /api/products            PUT /api/products      DELETE /api/products/{id}
GET    /api/orders              GET /api/orders/{id}
POST   /api/orders              PUT /api/orders/{id}/complete    PUT /api/orders/{id}/cancel
GET    /api/orderitems/{id}
```

แอป WinForms เรียก API ที่ `https://localhost:7232` — ถ้าพอร์ตไม่ตรงให้แก้ใน `Form1.cs`

### s3-unit-tests

เปิด `BakeryInventoryTesting.sln` แล้วรัน Test Explorer ใน Visual Studio (nUnit)

---

## หมายเหตุ

โค้ดทั้งหมดเขียนภายใต้เวลาจำกัดแบบซ้อมแข่ง เน้นส่งงานให้ทันมากกว่าความเนี้ยบ
และเก็บไว้ตามสภาพจริงตอนซ้อม ไม่ได้ขัดเกลาย้อนหลัง

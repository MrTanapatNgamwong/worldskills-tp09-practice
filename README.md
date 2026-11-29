# WorldSkills TP09 — งานซ้อม IT Software Solutions for Business

งานซ้อมของผมสำหรับโจทย์ **WSC2024 TP09 "Belle Croissant Lyonnais"** (สาขาเทคโนโลยีสารสนเทศ / IT Software
Solutions for Business) ช่วงกุมภาพันธ์–มีนาคม 2025

repo นี้เก็บ **เฉพาะโค้ดและเอกสารที่ผมเขียนเอง** ไม่มีไฟล์โจทย์ marking scheme ชุดข้อมูลต้นฉบับ หรือ
asset ของ WorldSkills อยู่ด้วย ถ้าจะรันต้องเตรียมฐานข้อมูลและไฟล์ข้อมูลจากโจทย์เอง

## โครงสร้าง

| โฟลเดอร์ | เนื้อหา | สถานะ |
|---|---|---|
| `s1-data-analysis/` | วิเคราะห์ข้อมูลด้วย Python 10 โมดูล — ทำความสะอาดข้อมูล, เทรนด์ยอดขาย, ผลงานสินค้า, วิเคราะห์ลูกค้า, พยากรณ์ ARIMA, KMeans segmentation, ราคา, CLTV, churn | เสร็จ |
| `s2-api-design/` | ออกแบบ REST API ของ Customer + use case diagram | เสร็จ |
| `s3-api-and-desktop/` | ASP.NET Core Web API (Customers / Orders / OrderItems / Products) + แอป WinForms 5 ฟอร์มที่เรียก API | เสร็จ |
| `s3-api-auth-wip/` | รอบซ้อมแยกเรื่อง JWT authentication — มี login ออก token ได้จริง แต่ **ยังไม่มี CRUD ครบ** | ทำค้าง |
| `s3-unit-tests/` | NUnit 5 เคส ทดสอบคลาส `BakeryInventory` | เสร็จ |
| `s3-flask-api/` | API ชุดเดียวกันเขียนใหม่ด้วย Flask 11 routes อ่านข้อมูลจากไฟล์ JSON | เสร็จ |
| `s7-powerbi/` | Power BI dashboard + สคริปต์ย้ายข้อมูลเข้า warehouse | เสร็จ |
| `docs/` | เอกสาร endpoint ของ API ที่ทำในเซสชัน 3 | — |

## s1-data-analysis

```bash
pip install pandas numpy matplotlib statsmodels scikit-learn
python Session1_2.py   # ทำความสะอาดข้อมูลก่อน แล้วค่อยรันโมดูลอื่น
```

ต้องวาง `customers.csv`, `products.csv`, `sales_transactions.csv` จากโจทย์ไว้ในโฟลเดอร์เดียวกันก่อนรัน
โมดูล 2 จะสร้างไฟล์ `*_cleaned.csv` ที่โมดูลอื่นใช้ต่อ ผลลัพธ์ตัวอย่างที่รันไว้แล้วอยู่ใน `outputs/`

## s3-api-and-desktop

API ใช้ Entity Framework Core ต่อ SQL Server Express — connection string อยู่ใน
`Session3/Model/BelleCroissantLyonnaisDbContext.cs` (`OnConfiguring`) และถูกแทนที่ด้วย
`YOUR_USER` / `YOUR_PASSWORD` ไว้ ต้องใส่ค่าจริงของเครื่องตัวเองก่อนรัน ดูตัวอย่างได้ที่
`Session3/appsettings.Example.json`

endpoint ที่มี:

```
GET    /api/customers            GET /api/customers/{id}
POST   /api/customers            PUT /api/customers
GET    /api/products             GET /api/products/{id}
POST   /api/products             PUT /api/products       DELETE /api/products/{id}
GET    /api/orders               GET /api/orders/{id}
POST   /api/orders               PUT /api/orders/{id}/complete    PUT /api/orders/{id}/cancel
GET    /api/orderitems/{id}
```

แอป WinForms เรียก API ที่ `https://localhost:7232` ผ่าน `HttpClient`

## s3-api-auth-wip (ยังไม่เสร็จ)

ซ้อมเฉพาะส่วน authentication: ตั้งค่า JwtBearer + Swagger bearer auth ใน `Program.cs`,
`AccesssController.Login()` ออก JWT อายุ 30 นาที บัญชีทดสอบเป็นค่า hardcode ไว้ในคอนโทรลเลอร์
และ `Jwt:Key` ใน `appsettings.json` เป็น placeholder — ต้องใส่ค่าเองก่อนรัน

ส่วน CRUD ในรอบนี้ยังไม่ครบ (มีแค่ `ProductsController` บางส่วน) ตัวที่สมบูรณ์อยู่ใน
`s3-api-and-desktop/`

## หมายเหตุ

โค้ดทั้งหมดเขียนภายใต้เวลาจำกัดแบบซ้อมแข่ง จึงเน้นความเร็วมากกว่าความเนี้ยบ และเก็บไว้ตามสภาพจริง
ตอนซ้อม ไม่ได้ขัดเกลาย้อนหลัง

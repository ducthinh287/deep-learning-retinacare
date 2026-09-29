# 👁️ Hospital Eye Care - Diabetic Retinopathy Detection (AI CDSS)

Hệ thống hỗ trợ chẩn đoán Bệnh võng mạc tiểu đường (Diabetic Retinopathy) tích hợp phần mềm Quản lý phòng khám chuyên khoa Mắt.

---

## 🏛️ Kiến trúc Hệ thống (System Architecture)

- **Frontend (Giao diện):** C# Windows Forms (.NET Framework 4.8), chuẩn DPI-scaling, DataBinding với BindingList.
- **Backend Nghiệp vụ:** Mô hình 3 lớp chuẩn mực (GUI $\rightarrow$ BLL $\rightarrow$ DAL $\rightarrow$ DTO).
- **Backend AI (Microservice):** Python FastAPI + PyTorch nạp mạng **VGG-16** chẩn đoán 5 mức độ bệnh (ICDR standard).
- **Cơ sở dữ liệu:** SQL Server (hỗ trợ fallback dữ liệu mẫu khi chạy offline).
- **Giao thức liên lạc:** REST API (POST /predict truyền tải qua JSON).

---

## 📁 Cấu trúc Thư mục

`	ext
├── vgg16_custom_model_diabetic_retinopathy.zip  # File model VGG-16 (~537MB)
├── HospitalDB.sql                               # Script tạo CSDL SQL Server
├── CHAY_APP.bat                                 # Phím tắt mở nhanh app WinForms
├── ai_service/                                  # Backend AI (Python FastAPI)
│   ├── requirements.txt
│   ├── model_service.py                         # Pipeline tiền xử lý & VGG-16
│   └── main.py                                  # REST API endpoint /predict
└── HospitalApp/                                 # Ứng dụng WinForms C# 3 lớp
    ├── HospitalApp.sln
    ├── Hospital.DTO/                            # Data Transfer Objects
    ├── Hospital.DAL/                            # Data Access Layer (ADO.NET)
    ├── Hospital.BLL/                            # Business Logic Layer
    └── Hospital.GUI/                            # Windows Forms UI
`

---

## 🚀 Hướng dẫn Cài đặt & Chạy ứng dụng

### 1. Khởi động AI Service (Python)
`ash
cd ai_service
pip install -r requirements.txt
python main.py
`
*Dịch vụ AI sẽ chạy tại http://127.0.0.1:8000.*

### 2. Khởi động Ứng dụng WinForms (C#)
- **Cách nhanh:** Click đúp vào file **CHAY_APP.bat**.
- **Cách lập trình viên:** Mở HospitalApp/HospitalApp.sln bằng Visual Studio hoặc Antigravity IDE và bấm F5 / Build.

---

## ⚠️ Lưu ý về Model Weights
File trọng số model gg16_custom_model_diabetic_retinopathy.zip (537MB) được loại trừ trong .gitignore do vượt quá giới hạn 100MB của GitHub. Vui lòng tải trọng số và đặt vào thư mục gốc trước khi khởi chạy.

---

## ⚖️ Tuyên bố Miễn trừ Y tế (Medical Disclaimer)
*Kết quả phân tích từ mô hình AI chỉ phục vụ mục đích học tập, nghiên cứu và hỗ trợ tham khảo (CDSS). Không thay thế kết luận chẩn đoán chuyên môn của bác sĩ nhãn khoa.*

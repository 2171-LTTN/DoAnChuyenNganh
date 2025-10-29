# Hướng Dẫn Sửa Lỗi Xác Thực GitHub

## 🔴 Lỗi Hiện Tại
```
Permission denied to quangnhan1910
The requested URL returned error: 403
```

Git đang sử dụng thông tin đăng nhập cũ `quangnhan1910` thay vì `2171-LTTN`.

## ✅ Giải Pháp

### Cách 1: Sử Dụng Personal Access Token (Khuyến Nghị)

1. **Tạo Personal Access Token:**
   - Vào: https://github.com/settings/tokens
   - Click **Generate new token** → **Generate new token (classic)**
   - Đặt tên: `QNT_Bus_Project`
   - Chọn scope: **repo** (Full control of private repositories)
   - Click **Generate token**
   - **COPY TOKEN NGAY** (chỉ hiện 1 lần!)

2. **Push với Token:**
   ```bash
   cd D:\QNT_Bus\QNT_Bus
   git push -u origin main
   ```
   
   Khi được hỏi:
   - **Username:** `2171-LTTN`
   - **Password:** Dán token vừa copy (không phải mật khẩu GitHub)

### Cách 2: Xóa Credentials Cũ và Đăng Nhập Lại

```bash
# Xóa credentials cũ
cd D:\QNT_Bus\QNT_Bus
git credential reject https://github.com

# Hoặc xóa file credentials (Windows)
# Vào: C:\Users\YourUsername\.git-credentials và xóa dòng liên quan đến GitHub
```

Sau đó push lại:
```bash
git push -u origin main
```

### Cách 3: Sử Dụng GitHub Desktop

1. Cài đặt GitHub Desktop: https://desktop.github.com/
2. Đăng nhập với tài khoản **2171-LTTN**
3. Mở repository trong GitHub Desktop
4. Click **Push origin** để đẩy code lên

### Cách 4: Sử Dụng SSH (Nếu Đã Cấu Hình SSH Key)

```bash
# Thay đổi remote sang SSH
cd D:\QNT_Bus\QNT_Bus
git remote set-url origin git@github.com:2171-LTTN/DoAnChuyenNganh.git

# Push
git push -u origin main
```

## 📌 Kiểm Tra Sau Khi Push

Sau khi push thành công, kiểm tra tại:
- **Repository:** https://github.com/2171-LTTN/DoAnChuyenNganh

Bạn sẽ thấy tất cả code đã được upload lên!

## 🔄 Làm Việc Tiếp Theo

```bash
# Lấy code mới nhất từ GitHub
git pull origin main

# Thêm thay đổi
git add .
git commit -m "Mô tả thay đổi"
git push origin main
```

---

**Lưu ý:** Nếu vẫn gặp lỗi, hãy thử cách 1 (Personal Access Token) - đây là cách an toàn và dễ nhất!


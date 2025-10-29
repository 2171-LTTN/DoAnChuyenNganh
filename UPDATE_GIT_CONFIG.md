# Đã Cập Nhật Thông Tin Git

## ✅ Thông Tin Đã Được Cập Nhật

- **Username:** `2171-LTTN`
- **Email:** `2171-LTTN@users.noreply.github.com`

## 🔄 Bước Tiếp Theo

Bây giờ bạn có thể push code lên GitHub. Có 2 cách:

### Cách 1: Sử Dụng Personal Access Token (Khuyến Nghị)

1. **Tạo Token:**
   - Vào: https://github.com/settings/tokens
   - Generate new token (classic)
   - Chọn scope: **repo**
   - Copy token

2. **Push Code:**
   ```bash
   cd D:\QNT_Bus\QNT_Bus
   git push -u origin main
   ```
   
   Khi được hỏi:
   - Username: `2171-LTTN`
   - Password: Dán token vừa tạo

### Cách 2: Xóa Credentials Cũ (Windows)

Nếu vẫn gặp lỗi, xóa credentials cũ:

1. **Xóa file credentials:**
   - Vào: `C:\Users\YourUsername\.git-credentials`
   - Xóa dòng liên quan đến GitHub

2. **Hoặc qua PowerShell:**
   ```powershell
   # Xóa credentials trong Windows Credential Manager
   cmdkey /list | Select-String "git"
   # Nếu có, xóa bằng:
   cmdkey /delete:git:https://github.com
   ```

3. **Push lại:**
   ```bash
   git push -u origin main
   ```

## ✅ Kiểm Tra Cấu Hình

```bash
# Xem cấu hình hiện tại
git config --global --list
```

## 📌 Lưu Ý

- Thông tin đã được lưu toàn cục (global)
- Tất cả repository mới sẽ dùng thông tin này
- Nếu cần đổi lại, chạy lại các lệnh cấu hình


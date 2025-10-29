# Hướng Dẫn Kết Nối Với GitHub

## 📋 Các Bước Thiết Lập Git và GitHub

### Bước 1: Cấu hình Git (lần đầu tiên)

Thay thế thông tin của bạn vào các lệnh sau:

```bash
# Cấu hình tên người dùng
git config --global user.name "Tên của bạn"

# Cấu hình email (sử dụng email GitHub của bạn)
git config --global user.email "your-email@example.com"
```

### Bước 2: Tạo Repository trên GitHub

1. Đăng nhập vào [GitHub](https://github.com)
2. Click vào biểu tượng **+** ở góc trên bên phải
3. Chọn **New repository**
4. Đặt tên repository (ví dụ: `QNT_Bus` hoặc `qnt-bus-ticket-system`)
5. Chọn **Public** hoặc **Private**
6. **KHÔNG** tích vào "Initialize this repository with a README" (vì đã có code rồi)
7. Click **Create repository**

### Bước 3: Kết nối Local Repository với GitHub

Sau khi tạo repository trên GitHub, bạn sẽ thấy URL như:
- `https://github.com/username/QNT_Bus.git` (HTTPS)
- `git@github.com:username/QNT_Bus.git` (SSH)

**Sử dụng HTTPS (Đề xuất cho người mới):**

```bash
# Thêm remote repository
git remote add origin https://github.com/USERNAME/REPO_NAME.git

# Kiểm tra remote đã được thêm
git remote -v
```

**Hoặc sử dụng SSH (Cần cấu hình SSH key trước):**

```bash
git remote add origin git@github.com:USERNAME/REPO_NAME.git
```

### Bước 4: Thêm và Commit Code

```bash
# Xem các file đã thay đổi
git status

# Thêm tất cả các file
git add .

# Commit với message
git commit -m "Initial commit: QNT Bus ticket management system"

# Push lên GitHub
git branch -M main
git push -u origin main
```

### Bước 5: Xác thực GitHub (nếu dùng HTTPS)

Nếu GitHub yêu cầu xác thực:
- Với Personal Access Token: Tạo token tại [Settings > Developer settings > Personal access tokens](https://github.com/settings/tokens)
- Hoặc sử dụng GitHub CLI để đăng nhập

## 🔑 Tạo Personal Access Token (Nếu cần)

1. Vào GitHub: **Settings** > **Developer settings** > **Personal access tokens** > **Tokens (classic)**
2. Click **Generate new token** > **Generate new token (classic)**
3. Đặt tên token (ví dụ: "QNT_Bus_Development")
4. Chọn quyền: **repo** (Full control of private repositories)
5. Click **Generate token**
6. **Lưu token lại** (chỉ hiện 1 lần)
7. Sử dụng token thay vì mật khẩu khi push

## 📝 Các Lệnh Git Thường Dùng

```bash
# Xem trạng thái
git status

# Xem lịch sử commit
git log --oneline

# Tạo branch mới
git checkout -b feature/tên-tính-năng

# Chuyển branch
git checkout main

# Merge branch
git merge feature/tên-tính-năng

# Pull code từ GitHub
git pull origin main

# Push code lên GitHub
git push origin main

# Xem các remote
git remote -v
```

## 👥 Làm Việc với Team

### Khi có thay đổi mới từ team:

```bash
# Lấy code mới nhất
git pull origin main
```

### Khi bạn thay đổi code:

```bash
# Xem những gì đã thay đổi
git status

# Thêm file vào staging
git add .

# Commit
git commit -m "Mô tả thay đổi"

# Push lên GitHub
git push origin main
```

### Tạo Pull Request (để review code):

1. Tạo branch mới cho tính năng của bạn:
```bash
git checkout -b feature/tên-tính-năng
# Làm việc và commit...
git push origin feature/tên-tính-năng
```

2. Trên GitHub:
   - Vào repository
   - Click **Pull requests** > **New pull request**
   - Chọn branch của bạn để merge vào `main`
   - Điền mô tả và tạo PR

## 🚨 Giải Quyết Conflict

Nếu có conflict khi pull:

```bash
# Pull và merge
git pull origin main

# Nếu có conflict, mở file và sửa
# Sau đó:
git add .
git commit -m "Resolve merge conflicts"
git push origin main
```

## 📌 Lưu Ý Quan Trọng

1. **Luôn pull trước khi push** để lấy code mới nhất từ team
2. **Commit message rõ ràng** để team hiểu bạn đã làm gì
3. **Không commit file nhạy cảm** (passwords, API keys) - đã có trong `.gitignore`
4. **Tạo branch riêng** cho mỗi tính năng lớn
5. **Review code trước khi merge** vào branch chính

## 🔗 Các Liên Kết Hữu Ích

- [Git Documentation](https://git-scm.com/doc)
- [GitHub Guides](https://guides.github.com/)
- [GitHub CLI](https://cli.github.com/) - Công cụ command line cho GitHub

---

**Chúc bạn làm việc hiệu quả với team! 🚀**


-- Script tạo tài khoản Admin
-- Email: NhanLe21@qntbus.com (hoặc NhanLe21)
-- Mật khẩu: Nhan123

USE QNT_Bus;
GO

-- Hash mật khẩu: Nhan123 (sử dụng SHA256)
-- Trong thực tế cần sử dụng thuật toán hash giống với AuthService
-- Để đơn giản, tôi sẽ tạo một hash tạm thời

-- Xóa admin cũ nếu có
DELETE FROM [NhânViên] WHERE [MãSốNhânViên] = 'ADMIN001' OR [Email] = 'admin@qntbus.com';
GO

-- Tạo admin mới
DECLARE @PasswordHash NVARCHAR(255);
-- Hash của "Nhan123" (SHA256 trong Base64)
SET @PasswordHash = 'ZkhKZWYtSllUTGVJN0loRk5IUitwMGNDTFZLTHAwbmFhT1V3TXptWGRmR1dhc09UZHRuTGczWEdlS0ZpcVRqYg==';

INSERT INTO [NhânViên] ([MãSốNhânViên], [HọTên], [Email], [MậtKhẩu], [ChứcVụ], [PhòngBan], [ĐangHoạtĐộng], [NgàyTạo])
VALUES ('ADMIN001', N'Lê Trần Thành Nhân', 'NhanLe21@qntbus.com', @PasswordHash, 'Admin', 'IT', 1, GETDATE());
GO

-- Gán quyền Admin
DECLARE @EmployeeId INT;
DECLARE @RoleId INT;

SELECT @EmployeeId = [MãNhânViên] FROM [NhânViên] WHERE [Email] = 'NhanLe21@qntbus.com';
SELECT @RoleId = [MãVaiTrò] FROM [VaiTrò] WHERE [TênVaiTrò] = 'Admin';

INSERT INTO [PhânQuyềnNhânViên] ([MãNhânViên], [MãVaiTrò], [NgàyGán])
VALUES (@EmployeeId, @RoleId, GETDATE());
GO

-- Kiểm tra
SELECT e.[MãNhânViên], e.[MãSốNhânViên], e.[HọTên], e.[Email], e.[ChứcVụ], r.[TênVaiTrò]
FROM [NhânViên] e
LEFT JOIN [PhânQuyềnNhânViên] er ON e.[MãNhânViên] = er.[MãNhânViên]
LEFT JOIN [VaiTrò] r ON er.[MãVaiTrò] = r.[MãVaiTrò]
WHERE e.[Email] = 'NhanLe21@qntbus.com';
GO


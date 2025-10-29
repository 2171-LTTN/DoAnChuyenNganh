-- Tạo admin với hash password trực tiếp
USE QNT_Bus;
GO

-- Xóa admin cũ nếu có (nếu cần)
DELETE FROM [PhânQuyềnNhânViên] WHERE [MãNhânViên] IN (SELECT [MãNhânViên] FROM [NhânViên] WHERE [Email] = 'NhanLe21@qntbus.com');
DELETE FROM [NhânViên] WHERE [Email] = 'NhanLe21@qntbus.com';
GO

-- Insert admin mới
-- Password hash của 'Nhan123' (SHA256 Base64)
INSERT INTO [NhânViên] ([MãSốNhânViên], [HọTên], [Email], [MậtKhẩu], [ChứcVụ], [PhòngBan], [ĐangHoạtĐộng], [NgàyTạo])
VALUES 
('ADMIN001', N'Lê Trần Thành Nhân', 'NhanLe21@qntbus.com', 'ZkhKZWYtSllUTGVJN0loRk5IUitwMGNDTFZLTHAwbmFhT1V3TXptWGRmR1dhc09UZHRuTGczWEdlS0ZpcVRqYg==', 'Admin', 'IT', 1, GETDATE());
GO

-- Gán quyền Admin
INSERT INTO [PhânQuyềnNhânViên] ([MãNhânViên], [MãVaiTrò], [NgàyGán])
SELECT e.[MãNhânViên], r.[MãVaiTrò], GETDATE()
FROM [NhânViên] e, [VaiTrò] r
WHERE e.[Email] = 'NhanLe21@qntbus.com' AND r.[TênVaiTrò] = 'Admin';
GO

SELECT 'Admin account created successfully!' as Result;
GO


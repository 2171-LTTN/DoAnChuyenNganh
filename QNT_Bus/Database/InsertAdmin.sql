USE QNT_Bus;
GO

-- Hash của "Nhan123" (SHA256 Base64): tính toán trước
-- Tạo admin account
IF NOT EXISTS (SELECT 1 FROM [NhânViên] WHERE [Email] = 'NhanLe21@qntbus.com')
BEGIN
    INSERT INTO [NhânViên] ([MãSốNhânViên], [HọTên], [Email], [MậtKhẩu], [ChứcVụ], [PhòngBan], [ĐangHoạtĐộng], [NgàyTạo])
    VALUES ('ADMIN001', N'Lê Trần Thành Nhân', 'NhanLe21@qntbus.com', 
            '8fJFe-JYTLdI7IhFNHr+p0cCLVKLp0naaOUwMzmXdfGWaOsOTdtnLg3XGeKFiqTjb=', 
            'Admin', 'IT', 1, GETDATE());
    
    -- Gán quyền Admin
    INSERT INTO [PhânQuyềnNhânViên] ([MãNhânViên], [MãVaiTrò], [NgàyGán])
    SELECT e.[MãNhânViên], r.[MãVaiTrò], GETDATE()
    FROM [NhânViên] e, [VaiTrò] r
    WHERE e.[Email] = 'NhanLe21@qntbus.com' AND r.[TênVaiTrò] = 'Admin';
    
    PRINT 'Admin account created successfully!';
END
ELSE
BEGIN
    PRINT 'Admin account already exists!';
END
GO


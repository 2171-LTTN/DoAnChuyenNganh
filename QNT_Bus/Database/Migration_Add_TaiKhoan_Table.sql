-- Migration: Tách bảng TàiKhoản ra riêng
-- Mục đích: Lưu thông tin đăng nhập chung cho cả Khách hàng và Nhân viên

USE QNT_Bus;
GO

-- Bước 1: Tạo bảng TàiKhoản mới
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TàiKhoản]') AND type in (N'U'))
BEGIN
    CREATE TABLE [TàiKhoản] (
        [MãTàiKhoản] INT PRIMARY KEY IDENTITY(1,1),
        [Email] NVARCHAR(100) NOT NULL UNIQUE,
        [MậtKhẩu] NVARCHAR(255) NOT NULL,
        [LoạiTàiKhoản] NVARCHAR(20) NOT NULL, -- Customer, Employee
        [MãChủSởHữu] INT NOT NULL, -- MãKháchHàng hoặc MãNhânViên
        [ĐangHoạtĐộng] BIT DEFAULT 1,
        [XácNhậnEmail] BIT DEFAULT 0,
        [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
        [NgàyCậpNhật] DATETIME2
    );
    PRINT 'Bảng TàiKhoản đã được tạo thành công!';
END
ELSE
BEGIN
    PRINT 'Bảng TàiKhoản đã tồn tại!';
END
GO

-- Bước 2: Di chuyển dữ liệu từ KháchHàng sang TàiKhoản
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[KháchHàng]') AND type in (N'U'))
BEGIN
    INSERT INTO [TàiKhoản] ([Email], [MậtKhẩu], [LoạiTàiKhoản], [MãChủSởHữu], [ĐangHoạtĐộng], [XácNhậnEmail], [NgàyTạo])
    SELECT [Email], [MậtKhẩu], 'Customer', [MãKháchHàng], [ĐangHoạtĐộng], [XácNhậnEmail], [NgàyTạo]
    FROM [KháchHàng]
    WHERE NOT EXISTS (
        SELECT 1 FROM [TàiKhoản] WHERE [TàiKhoản].[Email] = [KháchHàng].[Email]
    );
    PRINT 'Đã di chuyển dữ liệu từ KháchHàng sang TàiKhoản!';
END
GO

-- Bước 3: Di chuyển dữ liệu từ NhânViên sang TàiKhoản
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NhânViên]') AND type in (N'U'))
BEGIN
    INSERT INTO [TàiKhoản] ([Email], [MậtKhẩu], [LoạiTàiKhoản], [MãChủSởHữu], [ĐangHoạtĐộng], [XácNhậnEmail], [NgàyTạo])
    SELECT [Email], [MậtKhẩu], 'Employee', [MãNhânViên], [ĐangHoạtĐộng], 1, [NgàyTạo]
    FROM [NhânViên]
    WHERE NOT EXISTS (
        SELECT 1 FROM [TàiKhoản] WHERE [TàiKhoản].[Email] = [NhânViên].[Email]
    );
    PRINT 'Đã di chuyển dữ liệu từ NhânViên sang TàiKhoản!';
END
GO

-- Bước 4: Thêm cột MãTàiKhoản vào bảng KháchHàng
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[KháchHàng]') AND type in (N'U'))
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[KháchHàng]') AND name = 'MãTàiKhoản')
    BEGIN
        ALTER TABLE [KháchHàng] ADD [MãTàiKhoản] INT;
        PRINT 'Đã thêm cột MãTàiKhoản vào bảng KháchHàng!';
    END
END
GO

-- Bước 5: Cập nhật MãTàiKhoản trong KháchHàng
UPDATE [KháchHàng]
SET [MãTàiKhoản] = t.[MãTàiKhoản]
FROM [KháchHàng] k
INNER JOIN [TàiKhoản] t ON k.[Email] = t.[Email] AND t.[LoạiTàiKhoản] = 'Customer'
WHERE k.[MãTàiKhoản] IS NULL;
GO

-- Bước 6: Thêm cột MãTàiKhoản vào bảng NhânViên
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NhânViên]') AND type in (N'U'))
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[NhânViên]') AND name = 'MãTàiKhoản')
    BEGIN
        ALTER TABLE [NhânViên] ADD [MãTàiKhoản] INT;
        PRINT 'Đã thêm cột MãTàiKhoản vào bảng NhânViên!';
    END
END
GO

-- Bước 7: Cập nhật MãTàiKhoản trong NhânViên
UPDATE [NhânViên]
SET [MãTàiKhoản] = t.[MãTàiKhoản]
FROM [NhânViên] n
INNER JOIN [TàiKhoản] t ON n.[Email] = t.[Email] AND t.[LoạiTàiKhoản] = 'Employee'
WHERE n.[MãTàiKhoản] IS NULL;
GO

-- Bước 8: Thêm Foreign Key constraints
-- KháchHàng -> TàiKhoản
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[KháchHàng]') AND type in (N'U'))
    AND EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TàiKhoản]') AND type in (N'U'))
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_KhachHang_TaiKhoan')
    BEGIN
        ALTER TABLE [KháchHàng]
        ADD CONSTRAINT [FK_KhachHang_TaiKhoan] 
        FOREIGN KEY ([MãTàiKhoản]) REFERENCES [TàiKhoản]([MãTàiKhoản]);
        PRINT 'Đã thêm Foreign Key từ KháchHàng đến TàiKhoản!';
    END
END
GO

-- NhânViên -> TàiKhoản
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NhânViên]') AND type in (N'U'))
    AND EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TàiKhoản]') AND type in (N'U'))
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_NhanVien_TaiKhoan')
    BEGIN
        ALTER TABLE [NhânViên]
        ADD CONSTRAINT [FK_NhanVien_TaiKhoan] 
        FOREIGN KEY ([MãTàiKhoản]) REFERENCES [TàiKhoản]([MãTàiKhoản]);
        PRINT 'Đã thêm Foreign Key từ NhânViên đến TàiKhoản!';
    END
END
GO

-- Bước 9: Tạo index để tối ưu tìm kiếm
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TàiKhoản]') AND type in (N'U'))
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_TaiKhoan_Email')
    BEGIN
        CREATE INDEX [IX_TaiKhoan_Email] ON [TàiKhoản]([Email]);
        PRINT 'Đã tạo index cho Email trong TàiKhoản!';
    END
END
GO

-- Bước 10: Kiểm tra dữ liệu đã được di chuyển
SELECT 
    'KháchHàng' as [Bảng],
    COUNT(*) as [SốLượng],
    COUNT([MãTàiKhoản]) as [CóMãTàiKhoản]
FROM [KháchHàng]
UNION ALL
SELECT 
    'NhânViên' as [Bảng],
    COUNT(*) as [SốLượng],
    COUNT([MãTàiKhoản]) as [CóMãTàiKhoản]
FROM [NhânViên]
UNION ALL
SELECT 
    'TàiKhoản' as [Bảng],
    COUNT(*) as [SốLượng],
    COUNT(*) as [CóMãTàiKhoản]
FROM [TàiKhoản];
GO

PRINT 'Hoàn thành migration! Bạn có thể xóa các cột Email và MậtKhẩu khỏi KháchHàng và NhânViên sau khi kiểm tra.';
GO



IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'QNT_Bus')
BEGIN
    CREATE DATABASE QNT_Bus;
END
GO

USE QNT_Bus;
GO

-- =============================================
-- 1. BẢNG NGƯỜI DÙNG VÀ XÁC THỰC
-- =============================================

-- Bảng Vai trò
CREATE TABLE [VaiTrò] (
    [MãVaiTrò] INT PRIMARY KEY IDENTITY(1,1),
    [TênVaiTrò] NVARCHAR(50) NOT NULL UNIQUE,
    [MôTả] NVARCHAR(200),
    [NgàyTạo] DATETIME2 DEFAULT GETDATE()
);
GO

-- Bảng Khách hàng
CREATE TABLE [KháchHàng] (
    [MãKháchHàng] INT PRIMARY KEY IDENTITY(1,1),
    [Email] NVARCHAR(100) NOT NULL UNIQUE,
    [MậtKhẩu] NVARCHAR(255) NOT NULL,
    [HọTên] NVARCHAR(100) NOT NULL,
    [SốĐiệnThoại] NVARCHAR(20),
    [NgàySinh] DATE,
    [GiớiTính] NVARCHAR(10), -- Nam, Nữ, Khác
    [ĐịaChỉ] NVARCHAR(255),
    [CMND_CCCD] NVARCHAR(20), -- CMND/CCCD
    [ĐangHoạtĐộng] BIT DEFAULT 1,
    [XácNhậnEmail] BIT DEFAULT 0,
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    [NgàyCậpNhật] DATETIME2
);
GO

-- Bảng Nhân viên
CREATE TABLE [NhânViên] (
    [MãNhânViên] INT PRIMARY KEY IDENTITY(1,1),
    [MãKháchHàng] INT UNIQUE, -- Liên kết với Khách hàng nếu nhân viên cũng là khách hàng
    [MãSốNhânViên] NVARCHAR(20) NOT NULL UNIQUE,
    [HọTên] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(100) NOT NULL UNIQUE,
    [MậtKhẩu] NVARCHAR(255) NOT NULL,
    [SốĐiệnThoại] NVARCHAR(20),
    [ChứcVụ] NVARCHAR(50), -- Nhân viên phòng vé, Quản lý điều hành, Admin
    [PhòngBan] NVARCHAR(50),
    [ĐangHoạtĐộng] BIT DEFAULT 1,
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    [NgàyCậpNhật] DATETIME2
);
GO

-- Bảng Phân quyền nhân viên
CREATE TABLE [PhânQuyềnNhânViên] (
    [MãPhânQuyền] INT PRIMARY KEY IDENTITY(1,1),
    [MãNhânViên] INT NOT NULL,
    [MãVaiTrò] INT NOT NULL,
    [NgàyGán] DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY ([MãNhânViên]) REFERENCES [NhânViên]([MãNhânViên]) ON DELETE CASCADE,
    FOREIGN KEY ([MãVaiTrò]) REFERENCES [VaiTrò]([MãVaiTrò]) ON DELETE CASCADE
);
GO

-- Bảng Token làm mới
CREATE TABLE [RefreshToken] (
    [MãToken] INT PRIMARY KEY IDENTITY(1,1),
    [MãKháchHàng] INT,
    [MãNhânViên] INT,
    [Token] NVARCHAR(255) NOT NULL,
    [HếtHạn] DATETIME2 NOT NULL,
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY ([MãKháchHàng]) REFERENCES [KháchHàng]([MãKháchHàng]) ON DELETE CASCADE,
    FOREIGN KEY ([MãNhânViên]) REFERENCES [NhânViên]([MãNhânViên]) ON DELETE CASCADE
);
GO

-- =============================================
-- 2. BẢNG KHÁCH HÀNG VÀ THÀNH VIÊN
-- =============================================

-- Bảng Hạng thành viên
CREATE TABLE [HạngThànhViên] (
    [MãHạng] INT PRIMARY KEY IDENTITY(1,1),
    [TênHạng] NVARCHAR(50) NOT NULL UNIQUE, -- Đồng, Bạc, Vàng, Bạch Kim
    [ĐiểmTốiThiểu] INT NOT NULL DEFAULT 0,
    [PhầnTrămGiảmGiá] DECIMAL(5,2) DEFAULT 0,
    [QuyềnLợi] NVARCHAR(500),
    [NgàyTạo] DATETIME2 DEFAULT GETDATE()
);
GO

-- Bảng Điểm thưởng khách hàng
CREATE TABLE [ĐiểmThưởngKháchHàng] (
    [MãĐiểm] INT PRIMARY KEY IDENTITY(1,1),
    [MãKháchHàng] INT NOT NULL,
    [SốĐiểm] INT NOT NULL DEFAULT 0,
    [MãHạng] INT NOT NULL DEFAULT 1,
    [TổngChiTiêu] DECIMAL(18,2) DEFAULT 0,
    [CậpNhậtLầnCuối] DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY ([MãKháchHàng]) REFERENCES [KháchHàng]([MãKháchHàng]) ON DELETE CASCADE,
    FOREIGN KEY ([MãHạng]) REFERENCES [HạngThànhViên]([MãHạng])
);
GO

-- Bảng Lịch sử điểm
CREATE TABLE [LịchSửĐiểm] (
    [MãLịchSử] INT PRIMARY KEY IDENTITY(1,1),
    [MãKháchHàng] INT NOT NULL,
    [SốĐiểm] INT NOT NULL, -- Số điểm cộng/trừ
    [LoạiGiaoDịch] NVARCHAR(20) NOT NULL, -- TíchLũy, SửDụng, HếtHạn
    [MôTả] NVARCHAR(255),
    [MãĐặtVé] INT,
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY ([MãKháchHàng]) REFERENCES [KháchHàng]([MãKháchHàng]) ON DELETE CASCADE
);
GO

-- =============================================
-- 3. BẢNG ĐỊA ĐIỂM VÀ TUYẾN XE
-- =============================================

-- Bảng Tỉnh/Thành phố
CREATE TABLE [TỉnhThànhPhố] (
    [MãTỉnh] INT PRIMARY KEY IDENTITY(1,1),
    [TênTỉnh] NVARCHAR(100) NOT NULL,
    [MãCodeTỉnh] NVARCHAR(10)
);
GO

-- Bảng Điểm dừng
CREATE TABLE [ĐiểmDừng] (
    [MãĐiểmDừng] INT PRIMARY KEY IDENTITY(1,1),
    [TênĐiểmDừng] NVARCHAR(100) NOT NULL,
    [MãTỉnh] INT NOT NULL,
    [ĐịaChỉ] NVARCHAR(255),
    [SốĐiệnThoại] NVARCHAR(20),
    [ĐangHoạtĐộng] BIT DEFAULT 1,
    FOREIGN KEY ([MãTỉnh]) REFERENCES [TỉnhThànhPhố]([MãTỉnh])
);
GO

-- Bảng Tuyến xe
CREATE TABLE [TuyếnXe] (
    [MãTuyến] INT PRIMARY KEY IDENTITY(1,1),
    [MãCodeTuyến] NVARCHAR(20) NOT NULL UNIQUE,
    [TênTuyến] NVARCHAR(200) NOT NULL,
    [MãĐiểmĐi] INT NOT NULL,
    [MãĐiểmĐến] INT NOT NULL,
    [KhoảngCách] DECIMAL(10,2), -- km
    [ThờiGianDựKiến] INT, -- phút
    [GiáCơBản] DECIMAL(18,2) NOT NULL,
    [ĐangHoạtĐộng] BIT DEFAULT 1,
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    [NgàyCậpNhật] DATETIME2,
    FOREIGN KEY ([MãĐiểmĐi]) REFERENCES [ĐiểmDừng]([MãĐiểmDừng]),
    FOREIGN KEY ([MãĐiểmĐến]) REFERENCES [ĐiểmDừng]([MãĐiểmDừng])
);
GO

-- =============================================
-- 4. BẢNG XE VÀ LOẠI XE
-- =============================================

-- Bảng Loại xe
CREATE TABLE [LoạiXe] (
    [MãLoạiXe] INT PRIMARY KEY IDENTITY(1,1),
    [TênLoạiXe] NVARCHAR(100) NOT NULL, -- Giường nằm, ghế ngồi, VIP
    [SốGhế] INT NOT NULL,
    [BốTríGhế] NVARCHAR(50), -- 2-1, 2-2, etc.
    [TiệnÍch] NVARCHAR(500), -- Wifi, TV, WC, etc.
    [NgàyTạo] DATETIME2 DEFAULT GETDATE()
);
GO

-- Bảng Xe
CREATE TABLE [Xe] (
    [MãXe] INT PRIMARY KEY IDENTITY(1,1),
    [BiểnSốXe] NVARCHAR(20) NOT NULL UNIQUE,
    [MãLoạiXe] INT NOT NULL,
    [BiểnSố] NVARCHAR(20) NOT NULL UNIQUE,
    [HãngSảnXuất] NVARCHAR(100),
    [MẫuXe] NVARCHAR(100),
    [NămSảnXuất] INT,
    [TổngSốGhế] INT NOT NULL,
    [TrạngThái] NVARCHAR(20) DEFAULT 'SẵnSàng', -- SẵnSàng, ĐangSửDụng, BảoTrì, NghỉHưu
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    [NgàyCậpNhật] DATETIME2,
    FOREIGN KEY ([MãLoạiXe]) REFERENCES [LoạiXe]([MãLoạiXe])
);
GO

-- Bảng Sơ đồ ghế
CREATE TABLE [SơĐồGhế] (
    [MãSơĐồGhế] INT PRIMARY KEY IDENTITY(1,1),
    [MãXe] INT NOT NULL,
    [SốGhế] NVARCHAR(10) NOT NULL,
    [HàngGhế] INT NOT NULL,
    [CộtGhế] INT NOT NULL,
    [LoạiGhế] NVARCHAR(20) DEFAULT 'Thường', -- Thường, VIP, CửaSổ, LốiĐi
    [CònTrống] BIT DEFAULT 1,
    FOREIGN KEY ([MãXe]) REFERENCES [Xe]([MãXe]) ON DELETE CASCADE,
    UNIQUE([MãXe], [SốGhế])
);
GO

-- Bảng Bảo trì xe
CREATE TABLE [BảoTrìXe] (
    [MãBảoTrì] INT PRIMARY KEY IDENTITY(1,1),
    [MãXe] INT NOT NULL,
    [LoạiBảoTrì] NVARCHAR(50), -- ĐịnhKỳ, SửaChữa, KiểmTra
    [NgàyBắtĐầu] DATETIME2 NOT NULL,
    [NgàyKếtThúc] DATETIME2,
    [MôTả] NVARCHAR(500),
    [ChiPhí] DECIMAL(18,2),
    [TrạngThái] NVARCHAR(20) DEFAULT 'ĐãLênLịch', -- ĐãLênLịch, ĐangThựcHiện, HoànThành
    [NgườiTạo] INT,
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY ([MãXe]) REFERENCES [Xe]([MãXe]),
    FOREIGN KEY ([NgườiTạo]) REFERENCES [NhânViên]([MãNhânViên])
);
GO

-- =============================================
-- 5. BẢNG TÀI XẾ VÀ NHÂN SỰ
-- =============================================

-- Bảng Tài xế
CREATE TABLE [TàiXế] (
    [MãTàiXế] INT PRIMARY KEY IDENTITY(1,1),
    [MãSốTàiXế] NVARCHAR(20) NOT NULL UNIQUE,
    [HọTên] NVARCHAR(100) NOT NULL,
    [SốĐiệnThoại] NVARCHAR(20),
    [SốBằngLái] NVARCHAR(20) NOT NULL,
    [NgàyHếtHạnBằng] DATE,
    [ĐangHoạtĐộng] BIT DEFAULT 1,
    [NgàyTạo] DATETIME2 DEFAULT GETDATE()
);
GO

-- Bảng Phụ xe
CREATE TABLE [PhụXe] (
    [MãPhụXe] INT PRIMARY KEY IDENTITY(1,1),
    [MãSốPhụXe] NVARCHAR(20) NOT NULL UNIQUE,
    [HọTên] NVARCHAR(100) NOT NULL,
    [SốĐiệnThoại] NVARCHAR(20),
    [ĐangHoạtĐộng] BIT DEFAULT 1,
    [NgàyTạo] DATETIME2 DEFAULT GETDATE()
);
GO

-- =============================================
-- 6. BẢNG CHUYẾN XE
-- =============================================

-- Bảng Chuyến xe
CREATE TABLE [ChuyếnXe] (
    [MãChuyến] INT PRIMARY KEY IDENTITY(1,1),
    [MãCodeChuyến] NVARCHAR(50) NOT NULL UNIQUE,
    [MãTuyến] INT NOT NULL,
    [MãXe] INT NOT NULL,
    [MãTàiXế] INT NOT NULL,
    [MãPhụXe] INT,
    [GiờKhởiHành] TIME NOT NULL,
    [GiờĐến] TIME,
    [GiáCơBản] DECIMAL(18,2) NOT NULL,
    [TrạngThái] NVARCHAR(20) DEFAULT 'ĐãLênLịch', -- ĐãLênLịch, ĐangChạy, HoànThành, HủyBỏ
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    [NgàyCậpNhật] DATETIME2,
    FOREIGN KEY ([MãTuyến]) REFERENCES [TuyếnXe]([MãTuyến]),
    FOREIGN KEY ([MãXe]) REFERENCES [Xe]([MãXe]),
    FOREIGN KEY ([MãTàiXế]) REFERENCES [TàiXế]([MãTàiXế]),
    FOREIGN KEY ([MãPhụXe]) REFERENCES [PhụXe]([MãPhụXe])
);
GO

-- Bảng Lịch chạy theo ngày
CREATE TABLE [LịchChạy] (
    [MãLịchChạy] INT PRIMARY KEY IDENTITY(1,1),
    [MãChuyến] INT NOT NULL,
    [NgàyChạy] DATE NOT NULL,
    [SốGhếTrống] INT NOT NULL,
    [SốGhếĐãBán] INT DEFAULT 0,
    [TrạngThái] NVARCHAR(20) DEFAULT 'CònTrống', -- CònTrống, HếtChỗ, HủyBỏ
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY ([MãChuyến]) REFERENCES [ChuyếnXe]([MãChuyến]) ON DELETE CASCADE,
    UNIQUE([MãChuyến], [NgàyChạy])
);
GO

-- =============================================
-- 7. BẢNG KHUYẾN MÃI
-- =============================================

-- Bảng Khuyến mãi
CREATE TABLE [KhuyếnMãi] (
    [MãKhuyếnMãi] INT PRIMARY KEY IDENTITY(1,1),
    [MãCodeKhuyếnMãi] NVARCHAR(50) NOT NULL UNIQUE,
    [TiêuĐề] NVARCHAR(200) NOT NULL,
    [MôTả] NVARCHAR(500),
    [LoạiKhuyếnMãi] NVARCHAR(20) NOT NULL, -- PhầnTrăm, SốTiềnCốĐịnh
    [GiáTrịGiảm] DECIMAL(18,2) NOT NULL,
    [SốTiềnMuaTốiThiểu] DECIMAL(18,2) DEFAULT 0,
    [SốTiềnGiảmTốiĐa] DECIMAL(18,2),
    [NgàyBắtĐầu] DATETIME2 NOT NULL,
    [NgàyKếtThúc] DATETIME2 NOT NULL,
    [GiớiHạnSửDụng] INT,
    [SốLầnĐãSửDụng] INT DEFAULT 0,
    [ĐangHoạtĐộng] BIT DEFAULT 1,
    [NgườiTạo] INT,
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY ([NgườiTạo]) REFERENCES [NhânViên]([MãNhânViên])
);
GO

-- Bảng Lịch sử sử dụng khuyến mãi
CREATE TABLE [LịchSửKhuyếnMãi] (
    [MãSửDụng] INT PRIMARY KEY IDENTITY(1,1),
    [MãKhuyếnMãi] INT NOT NULL,
    [MãKháchHàng] INT,
    [MãĐặtVé] INT NOT NULL,
    [SốTiềnGiảm] DECIMAL(18,2) NOT NULL,
    [NgàySửDụng] DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY ([MãKhuyếnMãi]) REFERENCES [KhuyếnMãi]([MãKhuyếnMãi]),
    FOREIGN KEY ([MãKháchHàng]) REFERENCES [KháchHàng]([MãKháchHàng]),
    FOREIGN KEY ([MãĐặtVé]) REFERENCES [ĐặtVé]([MãĐặtVé])
);
GO

-- =============================================
-- 8. BẢNG ĐẶT VÉ VÀ THANH TOÁN
-- =============================================

-- Bảng Đặt vé
CREATE TABLE [ĐặtVé] (
    [MãĐặtVé] INT PRIMARY KEY IDENTITY(1,1),
    [MãCodeĐặtVé] NVARCHAR(50) NOT NULL UNIQUE,
    [MãKháchHàng] INT,
    [MãLịchChạy] INT NOT NULL,
    [MãChuyến] INT NOT NULL,
    [MãKhuyếnMãi] INT,
    [TổngTiền] DECIMAL(18,2) NOT NULL,
    [SốTiềnGiảm] DECIMAL(18,2) DEFAULT 0,
    [SốTiềnCuốiCùng] DECIMAL(18,2) NOT NULL,
    [TrạngTháiĐặtVé] NVARCHAR(20) DEFAULT 'ChờXửLý', -- ChờXửLý, ĐãXácNhận, ĐãThanhToán, ĐãHủy, HoànThành
    [TrạngTháiThanhToán] NVARCHAR(20) DEFAULT 'ChưaThanhToán', -- ChưaThanhToán, ĐãThanhToán, ĐãHoànTiền
    [PhươngThứcThanhToán] NVARCHAR(20), -- TiềnMặt, ChuyểnKhoản, MoMo, VNPay
    [GiữGhếĐến] DATETIME2, -- Thời gian giữ ghế tạm thời
    [NgàyĐặtVé] DATETIME2 DEFAULT GETDATE(),
    [NgàyXácNhận] DATETIME2,
    [NgàyHủy] DATETIME2,
    [NgườiHủy] INT,
    [LýDoHủy] NVARCHAR(500),
    [GhiChú] NVARCHAR(500),
    FOREIGN KEY ([MãKháchHàng]) REFERENCES [KháchHàng]([MãKháchHàng]),
    FOREIGN KEY ([MãLịchChạy]) REFERENCES [LịchChạy]([MãLịchChạy]),
    FOREIGN KEY ([MãChuyến]) REFERENCES [ChuyếnXe]([MãChuyến]),
    FOREIGN KEY ([MãKhuyếnMãi]) REFERENCES [KhuyếnMãi]([MãKhuyếnMãi]),
    FOREIGN KEY ([NgườiHủy]) REFERENCES [NhânViên]([MãNhânViên])
);
GO

-- Bảng Chi tiết vé
CREATE TABLE [ChiTiếtVé] (
    [MãChiTiếtVé] INT PRIMARY KEY IDENTITY(1,1),
    [MãĐặtVé] INT NOT NULL,
    [MãGhế] INT NOT NULL,
    [SốGhế] NVARCHAR(10) NOT NULL,
    [TênHànhKhách] NVARCHAR(100) NOT NULL,
    [SốĐiệnThoạiHànhKhách] NVARCHAR(20),
    [CMND_CCCDHànhKhách] NVARCHAR(20),
    [GiáVé] DECIMAL(18,2) NOT NULL,
    [MãQR] NVARCHAR(255),
    [ĐườngDẫnHìnhQR] NVARCHAR(500),
    [TrạngTháiCheckIn] BIT DEFAULT 0,
    [ThờiGianCheckIn] DATETIME2,
    [NgườiCheckIn] INT,
    FOREIGN KEY ([MãĐặtVé]) REFERENCES [ĐặtVé]([MãĐặtVé]) ON DELETE CASCADE,
    FOREIGN KEY ([MãGhế]) REFERENCES [SơĐồGhế]([MãSơĐồGhế]),
    FOREIGN KEY ([NgườiCheckIn]) REFERENCES [NhânViên]([MãNhânViên])
);
GO

-- Bảng Giao dịch thanh toán
CREATE TABLE [GiaoDịchThanhToán] (
    [MãGiaoDịch] INT PRIMARY KEY IDENTITY(1,1),
    [MãCodeGiaoDịch] NVARCHAR(50) NOT NULL UNIQUE,
    [MãĐặtVé] INT NOT NULL,
    [MãKháchHàng] INT,
    [SốTiền] DECIMAL(18,2) NOT NULL,
    [PhươngThứcThanhToán] NVARCHAR(20) NOT NULL,
    [TrạngTháiThanhToán] NVARCHAR(20) DEFAULT 'ChờXửLý', -- ChờXửLý, ThànhCông, ThấtBại, ĐãHoànTiền
    [NhàCungCấpThanhToán] NVARCHAR(50), -- MoMo, VNPay
    [MãGiaoDịchNhàCungCấp] NVARCHAR(100),
    [MãPhảnHồiNhàCungCấp] NVARCHAR(50),
    [NgàyThanhToán] DATETIME2,
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    [NgườiXửLý] INT,
    [GhiChú] NVARCHAR(500),
    FOREIGN KEY ([MãĐặtVé]) REFERENCES [ĐặtVé]([MãĐặtVé]),
    FOREIGN KEY ([MãKháchHàng]) REFERENCES [KháchHàng]([MãKháchHàng]),
    FOREIGN KEY ([NgườiXửLý]) REFERENCES [NhânViên]([MãNhânViên])
);
GO

-- Bảng Hóa đơn
CREATE TABLE [HóaĐơn] (
    [MãHóaĐơn] INT PRIMARY KEY IDENTITY(1,1),
    [MãCodeHóaĐơn] NVARCHAR(50) NOT NULL UNIQUE,
    [MãĐặtVé] INT NOT NULL,
    [MãGiaoDịch] INT,
    [MãKháchHàng] INT NOT NULL,
    [SốTiền] DECIMAL(18,2) NOT NULL,
    [ThuếVAT] DECIMAL(18,2) DEFAULT 0,
    [TổngTiền] DECIMAL(18,2) NOT NULL,
    [NgàyPhátHành] DATETIME2 DEFAULT GETDATE(),
    [NgườiPhátHành] INT,
    FOREIGN KEY ([MãĐặtVé]) REFERENCES [ĐặtVé]([MãĐặtVé]),
    FOREIGN KEY ([MãGiaoDịch]) REFERENCES [GiaoDịchThanhToán]([MãGiaoDịch]),
    FOREIGN KEY ([MãKháchHàng]) REFERENCES [KháchHàng]([MãKháchHàng]),
    FOREIGN KEY ([NgườiPhátHành]) REFERENCES [NhânViên]([MãNhânViên])
);
GO

-- =============================================
-- 9. BẢNG ĐÁNH GIÁ VÀ PHẢN HỒI
-- =============================================

-- Bảng Đánh giá chuyến xe
CREATE TABLE [ĐánhGiáChuyếnXe] (
    [MãĐánhGiá] INT PRIMARY KEY IDENTITY(1,1),
    [MãĐặtVé] INT NOT NULL,
    [MãKháchHàng] INT NOT NULL,
    [MãChuyến] INT NOT NULL,
    [ĐiểmSố] INT NOT NULL CHECK (ĐiểmSố BETWEEN 1 AND 5),
    [TiêuĐề] NVARCHAR(200),
    [BìnhLuận] NVARCHAR(1000),
    [NgàyĐánhGiá] DATETIME2 DEFAULT GETDATE(),
    [ĐãDuyệt] BIT DEFAULT 0,
    FOREIGN KEY ([MãĐặtVé]) REFERENCES [ĐặtVé]([MãĐặtVé]),
    FOREIGN KEY ([MãKháchHàng]) REFERENCES [KháchHàng]([MãKháchHàng]),
    FOREIGN KEY ([MãChuyến]) REFERENCES [ChuyếnXe]([MãChuyến])
);
GO

-- Bảng Khiếu nại/Yêu cầu hỗ trợ
CREATE TABLE [YêuCầuHỗTrợ] (
    [MãYêuCầu] INT PRIMARY KEY IDENTITY(1,1),
    [MãCodeYêuCầu] NVARCHAR(50) NOT NULL UNIQUE,
    [MãKháchHàng] INT,
    [MãĐặtVé] INT,
    [TiêuĐề] NVARCHAR(200) NOT NULL,
    [MôTả] NVARCHAR(1000) NOT NULL,
    [LoạiYêuCầu] NVARCHAR(50), -- KhiếuNại, CâuHỏi, HoànTiền, Khác
    [TrạngThái] NVARCHAR(20) DEFAULT 'Mở', -- Mở, ĐangXửLý, ĐãGiảiQuyết, Đóng
    [MứcĐộƯuTiên] NVARCHAR(20) DEFAULT 'TrungBình', -- Thấp, TrungBình, Cao, KhẩnCấp
    [NgườiĐượcGiao] INT,
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    [NgàyGiảiQuyết] DATETIME2,
    [GiảiPháp] NVARCHAR(1000),
    FOREIGN KEY ([MãKháchHàng]) REFERENCES [KháchHàng]([MãKháchHàng]),
    FOREIGN KEY ([MãĐặtVé]) REFERENCES [ĐặtVé]([MãĐặtVé]),
    FOREIGN KEY ([NgườiĐượcGiao]) REFERENCES [NhânViên]([MãNhânViên])
);
GO

-- =============================================
-- 10. BẢNG THÔNG BÁO
-- =============================================

-- Bảng Thông báo
CREATE TABLE [ThôngBáo] (
    [MãThôngBáo] INT PRIMARY KEY IDENTITY(1,1),
    [MãKháchHàng] INT,
    [MãNhânViên] INT,
    [TiêuĐề] NVARCHAR(200) NOT NULL,
    [NộiDung] NVARCHAR(1000) NOT NULL,
    [LoạiThôngBáo] NVARCHAR(50), -- ĐặtVé, ThanhToán, KhuyếnMãi, HệThống
    [ĐãĐọc] BIT DEFAULT 0,
    [MãLiênQuan] INT, -- ID của booking, transaction, etc.
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY ([MãKháchHàng]) REFERENCES [KháchHàng]([MãKháchHàng]) ON DELETE CASCADE,
    FOREIGN KEY ([MãNhânViên]) REFERENCES [NhânViên]([MãNhânViên]) ON DELETE CASCADE
);
GO

-- =============================================
-- 11. BẢNG CẤU HÌNH HỆ THỐNG
-- =============================================

-- Bảng Cấu hình hệ thống
CREATE TABLE [CấuHìnhHệThống] (
    [MãCấuHình] INT PRIMARY KEY IDENTITY(1,1),
    [KhóaCấuHình] NVARCHAR(100) NOT NULL UNIQUE,
    [GiáTrịCấuHình] NVARCHAR(500),
    [MôTả] NVARCHAR(500),
    [NgườiCậpNhật] INT,
    [NgàyCậpNhật] DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY ([NgườiCậpNhật]) REFERENCES [NhânViên]([MãNhânViên])
);
GO

-- Bảng Lịch sử hoạt động
CREATE TABLE [LịchSửHoạtĐộng] (
    [MãLịchSử] INT PRIMARY KEY IDENTITY(1,1),
    [MãKháchHàng] INT,
    [MãNhânViên] INT,
    [HànhĐộng] NVARCHAR(100) NOT NULL,
    [LoạiThựcThể] NVARCHAR(50),
    [MãThựcThể] INT,
    [MôTả] NVARCHAR(500),
    [ĐịaChỉIP] NVARCHAR(50),
    [NgàyTạo] DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY ([MãKháchHàng]) REFERENCES [KháchHàng]([MãKháchHàng]),
    FOREIGN KEY ([MãNhânViên]) REFERENCES [NhânViên]([MãNhânViên])
);
GO

-- =============================================
-- INSERT DỮ LIỆU KHỞI TẠO
-- =============================================

-- Thêm Vai trò
INSERT INTO [VaiTrò] ([TênVaiTrò], [MôTả]) VALUES
('Customer', N'Khách hàng'),
('TicketStaff', N'Nhân viên phòng vé'),
('OperationsManager', N'Quản lý điều hành'),
('Admin', N'Quản trị viên hệ thống');
GO

-- Thêm Hạng thành viên
INSERT INTO [HạngThànhViên] ([TênHạng], [ĐiểmTốiThiểu], [PhầnTrămGiảmGiá], [QuyềnLợi]) VALUES
('Đồng', 0, 0, N'Không có ưu đãi'),
('Bạc', 100, 2, N'Giảm 2% trên mỗi vé'),
('Vàng', 500, 5, N'Giảm 5% trên mỗi vé'),
('Bạch Kim', 1000, 10, N'Giảm 10% trên mỗi vé, ưu tiên đặt ghế');
GO

-- Thêm Tỉnh/Thành phố mẫu
INSERT INTO [TỉnhThànhPhố] ([TênTỉnh], [MãCodeTỉnh]) VALUES
(N'Hà Nội', 'HN'),
(N'TP. Hồ Chí Minh', 'HCM'),
(N'Đà Nẵng', 'DN'),
(N'Hải Phòng', 'HP'),
(N'Cần Thơ', 'CT');
GO

-- Thêm Điểm dừng mẫu
INSERT INTO [ĐiểmDừng] ([TênĐiểmDừng], [MãTỉnh], [ĐịaChỉ]) VALUES
(N'Bến xe Mỹ Đình', 1, N'Mỹ Đình, Nam Từ Liêm, Hà Nội'),
(N'Bến xe Giáp Bát', 1, N'Giáp Bát, Hoàng Mai, Hà Nội'),
(N'Bến xe Miền Đông', 2, N'292 Đinh Bộ Lĩnh, Bình Thạnh, TP.HCM'),
(N'Bến xe An Sương', 2, N'QL22, Hóc Môn, TP.HCM'),
(N'Bến xe Đà Nẵng', 3, N'Tôn Đức Thắng, Hải Châu, Đà Nẵng');
GO

-- Thêm Loại xe
INSERT INTO [LoạiXe] ([TênLoạiXe], [SốGhế], [BốTríGhế], [TiệnÍch]) VALUES
(N'Ghế ngồi thường', 45, '2-2', N'Wifi, TV, Nước uống'),
(N'Giường nằm', 32, '2-1', N'Wifi, TV, Chăn gối, Nước uống'),
(N'VIP', 20, '1-1', N'Wifi tốc độ cao, TV màn hình lớn, Chăn gối cao cấp, Điều hòa riêng');
GO

-- Thêm Cấu hình hệ thống
INSERT INTO [CấuHìnhHệThống] ([KhóaCấuHình], [GiáTrịCấuHình], [MôTả]) VALUES
('SeatHoldTimeMinutes', '15', N'Thời gian giữ ghế tạm thời (phút)'),
('VATPercent', '10', N'Phần trăm thuế VAT'),
('BookingFee', '5000', N'Phí đặt vé (VNĐ)'),
('PointsPer10000VND', '1', N'Số điểm tích lũy cho mỗi 10,000 VNĐ'),
('MaxSeatsPerBooking', '10', N'Số ghế tối đa mỗi lần đặt');
GO

-- Thêm Admin mặc định (mật khẩu: Admin123! - cần hash thực tế)
INSERT INTO [NhânViên] ([MãSốNhânViên], [HọTên], [Email], [MậtKhẩu], [ChứcVụ], [PhòngBan]) VALUES
('ADMIN001', N'Quản trị viên hệ thống', 'admin@qntbus.com', 'AQAAAAIAAYagAAAAEH...', 'Admin', 'IT');
GO

-- Gán quyền Admin
INSERT INTO [PhânQuyềnNhânViên] ([MãNhânViên], [MãVaiTrò])
SELECT e.[MãNhânViên], r.[MãVaiTrò]
FROM [NhânViên] e, [VaiTrò] r
WHERE e.[MãSốNhânViên] = 'ADMIN001' AND r.[TênVaiTrò] = 'Admin';
GO

-- =============================================
-- TẠO INDEX ĐỂ TỐI ƯU HIỆU SUẤT
-- =============================================

CREATE INDEX IX_KhachHang_Email ON [KháchHàng]([Email]);
CREATE INDEX IX_KhachHang_SoDienThoai ON [KháchHàng]([SốĐiệnThoại]);
CREATE INDEX IX_DatVe_MaKhachHang ON [ĐặtVé]([MãKháchHàng]);
CREATE INDEX IX_DatVe_MaDatVe ON [ĐặtVé]([MãĐặtVé]);
CREATE INDEX IX_DatVe_MaLichChay ON [ĐặtVé]([MãLịchChạy]);
CREATE INDEX IX_DatVe_TrangThaiDatVe ON [ĐặtVé]([TrạngTháiĐặtVé]);
CREATE INDEX IX_LichChay_MaChuyen_Ngay ON [LịchChạy]([MãChuyến], [NgàyChạy]);
CREATE INDEX IX_LichChay_NgayChay ON [LịchChạy]([NgàyChạy]);
CREATE INDEX IX_ChiTietVe_MaDatVe ON [ChiTiếtVé]([MãĐặtVé]);
CREATE INDEX IX_ChiTietVe_MaQR ON [ChiTiếtVé]([MãQR]);
CREATE INDEX IX_GiaoDichThanhToan_MaDatVe ON [GiaoDịchThanhToán]([MãĐặtVé]);
CREATE INDEX IX_GiaoDichThanhToan_MaGiaoDichNhaCungCap ON [GiaoDịchThanhToán]([MãGiaoDịchNhàCungCấp]);
CREATE INDEX IX_ThongBao_MaKhachHang ON [ThôngBáo]([MãKháchHàng], [ĐãĐọc]);
CREATE INDEX IX_LichSuHoatDong_MaNhanVien ON [LịchSửHoạtĐộng]([MãNhânViên], [NgàyTạo]);
GO

-- =============================================
-- XONG
-- =============================================
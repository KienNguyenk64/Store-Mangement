Create database NGUYENTRUNGKIEN_A03
use NGUYENTRUNGKIEN_A03

create table DANGNHAP (TENDN  CHAR(50) NOT NULL, MATKHAU NVARCHAR(50) not NULL)

create table HANGHOA  (MAHANG CHAR(10) NOT NULL PRIMARY KEY, TENHANG VARCHAR(30), 
GIANHAP FLOAT,  DONVITINH VARCHAR(10), NOISX VARCHAR(20), 
GIAXUAT FLOAT, GHICHU VARCHAR(30))

create table KHACHANG (MAKHACH CHAR(10) NOT NULL PRIMARY KEY, TENKHACH VARCHAR(30), DIACHI VARCHAR(30),  DIENTHOAI VARCHAR(20), EMAIL VARCHAR(20) )

create table NHACUNGCAP (MANCC CHAR(10) NOT NULL PRIMARY KEY, TENNCC VARCHAR(30), DIACHINCC VARCHAR(30), SODTNCC VARCHAR(30), GHICHU VARCHAR(100))

create table PHIEUNHAP (SOPHIEU_N CHAR(10) NOT NULL PRIMARY KEY, MANCC CHAR(10) REFERENCES NHACUNGCAP (MANCC),  MAHANG CHAR(10) REFERENCES HANGHOA (MAHANG),  SL_NHAP INT, NGAYNHAP DATE, TIEN_NHAP FLOAT)

create table PHIEUXUAT (SOPHIEU_X CHAR(10) NOT NULL PRIMARY KEY, MAHANG CHAR(10) REFERENCES HANGHOA (MAHANG),  MAKHACH CHAR(10) REFERENCES KHACHANG (MAKHACH), SL_XUAT INT, NGAYXUAT DATE, TIEN_XUAT FLOAT)

INSERT INTO DANGNHAP VALUES  
('admin', '123456'),
('user01', 'pass01'),
('user02', 'pass02'),
('user03', 'pass03'),
('user04', 'pass04'),
('user05', 'pass05'),
('user06', 'pass06'),
('user07', 'pass07'),
('user08', 'pass08'),
('user09', 'pass09');

INSERT INTO HANGHOA VALUES
('HH001', 'Gạo ST25', 18000, 'Kg', 'Sóc Trăng', 24000, 'Gạo thơm'),
('HH002', 'Đường kính', 12000, 'Kg', 'Biên Hòa', 17000, 'Đường tinh luyện'),
('HH003', 'Sữa tươi', 22000, 'Hộp', 'Vinamilk', 30000, 'Sữa hộp'),
('HH004', 'Mì gói', 3500, 'Gói', 'Acecook', 5000, 'Mì ăn liền'),
('HH005', 'Nước mắm', 30000, 'Chai', 'Phú Quốc', 45000, 'Đặc sản'),
('HH006', 'Bánh quy', 15000, 'Hộp', 'Hải Hà', 22000, 'Bánh ngọt'),
('HH007', 'Coca Cola', 8000, 'Lon', 'TP.HCM', 12000, 'Nước ngọt'),
('HH008', 'Pepsi', 8000, 'Lon', 'TP.HCM', 12000, 'Nước ngọt'),
('HH009', 'Dầu ăn', 25000, 'Chai', 'Tường An', 35000, 'Loại 1'),
('HH010', 'Muối ăn', 6000, 'Kg', 'Bình Thuận', 9000, 'Muối tinh');

INSERT INTO KHACHANG VALUES
('KH001', 'Nguyễn Văn A', 'Hà Nội', '0901110001', 'a@gmail.com'),
('KH002', 'Trần Thị B', 'Hải Phòng', '0901110002', 'b@gmail.com'),
('KH003', 'Lê Văn C', 'Nam Định', '0901110003', 'c@gmail.com'),
('KH004', 'Phạm Thị D', 'Ninh Bình', '0901110004', 'd@gmail.com'),
('KH005', 'Nguyễn Văn E', 'Thanh Hóa', '0901110005', 'e@gmail.com'),
('KH006', 'Trần Thị F', 'Nghệ An', '0901110006', 'f@gmail.com'),
('KH007', 'Lê Văn G', 'Đà Nẵng', '0901110007', 'g@gmail.com'),
('KH008', 'Phạm H', 'Quảng Nam', '0901110008', 'h@gmail.com'),
('KH009', 'Nguyễn I', 'TP.HCM', '0901110009', 'i@gmail.com'),
('KH010', 'Trần J', 'Cần Thơ', '0901110010', 'j@gmail.com');

INSERT INTO NHACUNGCAP VALUES
('NCC01', 'Cty Gạo ABC', 'Sóc Trăng', '029900001', 'Gạo chất lượng'),
('NCC02', 'Cty Đường X', 'Biên Hòa', '025100002', 'Đường tinh luyện'),
('NCC03', 'Vinamilk', 'TP.HCM', '028100003', 'Sữa các loại'),
('NCC04', 'Acecook', 'TP.HCM', '028100004', 'Mì ăn liền'),
('NCC05', 'Phú Quốc Fishsauce', 'Phú Quốc', '029700005', 'Nước mắm'),
('NCC06', 'Hải Hà', 'Hà Nội', '024100006', 'Bánh kẹo'),
('NCC07', 'Coca Cola VN', 'TP.HCM', '028100007', 'Nước giải khát'),
('NCC08', 'Pepsi VN', 'TP.HCM', '028100008', 'Nước giải khát'),
('NCC09', 'Tường An', 'TP.HCM', '028100009', 'Dầu ăn'),
('NCC10', 'Muối BT', 'Bình Thuận', '025200010', 'Muối tinh');

INSERT INTO PHIEUNHAP VALUES
('PN001', 'NCC01', 'HH001', 100, '2024-01-10', 1800000),
('PN002', 'NCC02', 'HH002', 80, '2024-01-12', 960000),
('PN003', 'NCC03', 'HH003', 120, '2024-02-01', 2640000),
('PN004', 'NCC04', 'HH004', 300, '2024-02-05', 1050000),
('PN005', 'NCC05', 'HH005', 60, '2024-02-20', 1800000),
('PN006', 'NCC06', 'HH006', 90, '2024-03-03', 1350000),
('PN007', 'NCC07', 'HH007', 200, '2024-03-10', 1600000),
('PN008', 'NCC08', 'HH008', 180, '2024-03-15', 1440000),
('PN009', 'NCC09', 'HH009', 70, '2024-04-01', 1750000),
('PN010', 'NCC10', 'HH010', 100, '2024-04-05', 600000);

INSERT INTO PHIEUXUAT VALUES
('PX001', 'HH001', 'KH001', 20, '2024-05-01', 480000),
('PX002', 'HH003', 'KH003', 10, '2024-05-02', 300000),
('PX003', 'HH004', 'KH004', 50, '2024-05-03', 250000),
('PX004', 'HH005', 'KH005', 5, '2024-05-04', 225000),
('PX005', 'HH007', 'KH006', 30, '2024-05-05', 360000),
('PX006', 'HH008', 'KH008', 25, '2024-05-06', 300000),
('PX007', 'HH009', 'KH009', 15, '2024-05-07', 525000),
('PX008', 'HH010', 'KH002', 40, '2024-05-08', 360000),
('PX009', 'HH002', 'KH010', 18, '2024-05-09', 306000),
('PX010', 'HH006', 'KH007', 22, '2024-05-10', 484000);




select * from DANGNHAP
select * from HANGHOA
select * from KHACHANG
select * from NHACUNGCAP
select * from PHIEUNHAP
select * from PHIEUXUAT
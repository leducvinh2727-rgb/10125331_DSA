# 10125331_DSA
Lê Đức Vinh_10125331_124251

## Bài đã làm

| Bài | Nội dung |
|-----|----------|
| TH1 | Nhập danh sách sinh viên (mã, họ tên, 3 điểm), tính điểm trung bình và sắp xếp giảm dần theo điểm TB (Selection Sort) |
| TH2 | Nhập danh sách sinh viên và sắp xếp tăng dần theo họ tên (Selection Sort) |
| TH3 | Nhập mảng số nguyên, sắp xếp bằng Bubble Sort, Insertion Sort hoặc Selection Sort tùy chọn |
| TH4 | Quản lý danh sách sinh viên bằng menu: nhập, hiển thị, sắp xếp theo Tên, MaSV, DiemTB (Bubble Sort) |
| TH5 | Tìm kiếm giá trị X trong mảng bằng Linear Search và Binary Search |
| TH6 | Quản lý sinh viên và xây dựng cây nhị phân tìm kiếm (BST) theo MaSV: tìm kiếm, duyệt LNR, lọc sinh viên DiemTB > 7 |
| TK1 | Quản lý danh bạ: tìm tuần tự theo SĐT/tên, sắp xếp theo tên, tìm nhị phân theo tên, thêm và xóa người dùng |
| TK2 | Cây BST sinh viên (MaSV, Ten, DiemTB): thêm, tìm, xóa, duyệt LNR, kiểm tra tính chất BST |

## Lệnh chạy

```bash
dotnet run th1
dotnet run th2
dotnet run th3
dotnet run th4
dotnet run th5
dotnet run th6
dotnet run tk1
dotnet run tk2
```

Có thể dùng `bai1`, `bai2`, `baith3`, `baith4`, `baith5`, `baith6`, `baitk1`, `baitk2` thay cho tên ngắn. Không phân biệt chữ hoa/thường. Nếu không truyền tham số, chương trình sẽ đọc tên bài từ bàn phím. Nếu nhập tên bài không tồn tại, chương trình in `Không có bài này`.

## Kết quả chạy

### Bài 1

```
Nhap so sinh vien: 3
Sinh vien thu 1:
Ma sinh vien: SV11
Ho ten: Dung
Diem mon 1: 6
Diem mon 2: 7
Diem mon 3: 8
Sinh vien thu 2:
Ma sinh vien: SV12
Ho ten: Hoa
Diem mon 1: 9
Diem mon 2: 8
Diem mon 3: 10
Sinh vien thu 3:
Ma sinh vien: SV13
Ho ten: Khanh
Diem mon 1: 5
Diem mon 2: 5
Diem mon 3: 8
Danh sach ban dau:
Ma        Ho ten                   Mon 1   Mon 2   Mon 3   TB
SV11      Dung                     6       7       8       7.00
SV12      Hoa                      9       8       10      9.00
SV13      Khanh                    5       5       8       6.00
Danh sach theo diem trung binh tu cao xuong thap:
Ma        Ho ten                   Mon 1   Mon 2   Mon 3   TB
SV12      Hoa                      9       8       10      9.00
SV11      Dung                     6       7       8       7.00
SV13      Khanh                    5       5       8       6.00
```

### Bài 2

```
Nhap so sinh vien: 3
(nhập SV11 - Minh - 7, 7, 7; SV12 - Phuc - 8, 9, 10; SV13 - Giang - 6, 6, 6)
Danh sach ban dau:
Ma        Ho ten                   Mon 1   Mon 2   Mon 3   TB
SV11      Minh                     7       7       7       7.00
SV12      Phuc                     8       9       10      9.00
SV13      Giang                    6       6       6       6.00
Danh sach theo ho ten:
Ma        Ho ten                   Mon 1   Mon 2   Mon 3   TB
SV13      Giang                    6       6       6       6.00
SV11      Minh                     7       7       7       7.00
SV12      Phuc                     8       9       10      9.00
```

### Bài TH3

```
Nhap so phan tu: 6
arr[0] = 14
arr[1] = 8
arr[2] = 23
arr[3] = 4
arr[4] = 17
arr[5] = 2
Mang ban dau: 14 8 23 4 17 2
1. Bubble Sort
2. Insertion Sort
3. Selection Sort
Chon giai thuat: 1
Mang sau khi sap xep: 2 4 8 14 17 23
```

Nếu nhập lựa chọn khác 1, 2, 3 thì in `Lua chon khong hop le` và kết thúc.

### Bài TH4

```
1. Nhap danh sach sinh vien
2. Hien thi danh sach
3. Sap xep theo Ten (alphabet)
4. Sap xep theo MaSV (tang dan)
5. Sap xep theo DiemTB (giam dan)
0. Thoat
Chon: 1
Nhap so sinh vien: 3
Sinh vien thu 1:
Ma sinh vien: SV12
Ten: Minh
Ngay sinh: 02/04/2006
Que quan: Hung Yen
Lop: CNTT3
DiemTB: 7.8
Sinh vien thu 2:
Ma sinh vien: SV13
Ten: Giang
Ngay sinh: 15/07/2006
Que quan: Thai Binh
Lop: CNTT3
DiemTB: 8.9
Sinh vien thu 3:
Ma sinh vien: SV11
Ten: Phuc
Ngay sinh: 28/11/2006
Que quan: Hai Duong
Lop: CNTT4
DiemTB: 6.4
Chon: 3
MaSV      Ten                 Ngay sinh   Que quan       Lop       DiemTB
SV13      Giang               15/07/2006  Thai Binh      CNTT3     8.90
SV12      Minh                02/04/2006  Hung Yen       CNTT3     7.80
SV11      Phuc                28/11/2006  Hai Duong      CNTT4     6.40
Chon: 4
MaSV      Ten                 Ngay sinh   Que quan       Lop       DiemTB
SV11      Phuc                28/11/2006  Hai Duong      CNTT4     6.40
SV12      Minh                02/04/2006  Hung Yen       CNTT3     7.80
SV13      Giang               15/07/2006  Thai Binh      CNTT3     8.90
Chon: 5
MaSV      Ten                 Ngay sinh   Que quan       Lop       DiemTB
SV13      Giang               15/07/2006  Thai Binh      CNTT3     8.90
SV12      Minh                02/04/2006  Hung Yen       CNTT3     7.80
SV11      Phuc                28/11/2006  Hai Duong      CNTT4     6.40
Chon: 0
```

Nếu danh sách chưa có dữ liệu thì in `Danh sach rong`.

### Bài TH5

```
Nhap so phan tu: 6
arr[0] = 2
arr[1] = 6
arr[2] = 10
arr[3] = 14
arr[4] = 18
arr[5] = 22
Nhap gia tri X can tim: 18
Linear Search: tim thay o vi tri 4 (tinh tu 0)
Binary Search: tim thay o vi tri 4 (tinh tu 0)
```

```
Nhap so phan tu: 6
arr[0] = 2
arr[1] = 6
arr[2] = 10
arr[3] = 14
arr[4] = 18
arr[5] = 22
Nhap gia tri X can tim: 11
Linear Search: khong ton tai
Binary Search: khong ton tai
```

Binary Search chỉ cho kết quả đúng khi mảng đã được sắp xếp tăng dần.

### Bài TH6

```
1. Nhap danh sach sinh vien
2. Hien thi danh sach
3. In sinh vien co DiemTB > 7
4. Xay dung cay BST theo MaSV
5. Tim sinh vien theo MaSV trong cay
6. Duyet cay (LNR)
0. Thoat
Chon: 1
(nhập 3 sinh viên như Bài TH4: SV12 - Minh - 7.8, SV13 - Giang - 8.9, SV11 - Phuc - 6.4)
Chon: 3
MaSV      Ten                 Ngay sinh   Que quan       Lop       DiemTB
SV12      Minh                02/04/2006  Hung Yen       CNTT3     7.80
SV13      Giang               15/07/2006  Thai Binh      CNTT3     8.90
Chon: 4
Da xay dung cay BST
Chon: 5
Nhap MaSV can tim: SV13
MaSV      Ten                 Ngay sinh   Que quan       Lop       DiemTB
SV13      Giang               15/07/2006  Thai Binh      CNTT3     8.90
Chon: 5
Nhap MaSV can tim: SV20
Khong tim thay sinh vien SV20
Chon: 6
SV11      Phuc                28/11/2006  Hai Duong      CNTT4     6.40
SV12      Minh                02/04/2006  Hung Yen       CNTT3     7.80
SV13      Giang               15/07/2006  Thai Binh      CNTT3     8.90
Chon: 0
```

Nếu chưa xây dựng cây thì chức năng 5 in `Cay rong, hay xay dung cay truoc`. Nếu có MaSV trùng thì chỉ giữ nút đầu tiên khi chèn vào cây.

### Bài TK1

```
1. Nhap danh sach nguoi dung
2. Hien thi danh sach
3. Tim tuan tu theo so dien thoai
4. Tim tuan tu theo ten
5. Sap xep theo ten
6. Tim nhi phan theo ten
7. Them nguoi dung
8. Xoa nguoi dung (theo so dien thoai)
0. Thoat
Chon: 1
Nhap so nguoi dung: 3
Nguoi dung thu 1:
Ten: Tuan
So dien thoai: 0911111111
Nguoi dung thu 2:
Ten: Bao
So dien thoai: 0912222222
Nguoi dung thu 3:
Ten: Nam
So dien thoai: 0913333333
Chon: 3
Nhap so dien thoai can tim: 0913333333
Tim thay o vi tri 2 (tinh tu 0)
Nam                      0913333333
Chon: 5
Ten                      So dien thoai
Bao                      0912222222
Nam                      0913333333
Tuan                     0911111111
Chon: 6
Nhap ten can tim: Tuan
Tim thay o vi tri 2 (tinh tu 0)
Tuan                     0911111111
Chon: 7
Ten: Linh
So dien thoai: 0914444444
Vi tri chen (0..3): 1
Da them nguoi dung
Chon: 8
Nhap so dien thoai can xoa: 0911111111
Da xoa nguoi dung
Chon: 2
Ten                      So dien thoai
Bao                      0912222222
Linh                     0914444444
Nam                      0913333333
Chon: 0
```

Tìm nhị phân theo tên chỉ đúng khi danh sách đã được sắp xếp theo tên (chức năng 5).

### Bài TK2

```
1. Them sinh vien
2. Tim sinh vien theo MaSV
3. Xoa sinh vien theo MaSV
4. Hien thi danh sach (MaSV tang dan)
5. Kiem tra tinh chat cay BST
0. Thoat
Chon: 1
Ma sinh vien: SV12
Ten sinh vien: Minh
Diem trung binh: 7.8
Da them sinh vien
Chon: 1
Ma sinh vien: SV11
Ten sinh vien: Phuc
Diem trung binh: 6.4
Da them sinh vien
Chon: 1
Ma sinh vien: SV13
Ten sinh vien: Giang
Diem trung binh: 8.9
Da them sinh vien
Chon: 1
Ma sinh vien: SV11
Ten sinh vien: Khanh
Diem trung binh: 9
Ma sinh vien SV11 da ton tai
Chon: 4
MaSV      Ten                      DiemTB
SV11      Phuc                     6.40
SV12      Minh                     7.80
SV13      Giang                    8.90
Chon: 2
Nhap MaSV can tim: SV13
MaSV      Ten                      DiemTB
SV13      Giang                    8.90
Chon: 3
Nhap MaSV can xoa: SV12
Da xoa sinh vien SV12
Chon: 4
MaSV      Ten                      DiemTB
SV11      Phuc                     6.40
SV13      Giang                    8.90
Chon: 5
Cay thoa tinh chat BST
Chon: 0
```

Khi xóa nút có hai con, chương trình thay bằng nút nhỏ nhất của cây con phải (nút kế vị). Mã sinh viên trùng sẽ không được thêm vào cây.
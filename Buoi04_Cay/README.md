# 10125331_DSA
Lê Đức Vinh_10125331_124251

## Bài đã làm

| Bài | Nội dung |
|-----|----------|
| 1 | Đếm số nút trên cây nhị phân |
| 2 | Tính tổng giá trị các nút trên cây nhị phân |
| 3 | Hiển thị giá trị các nút trên cây nhị phân |
| 4 | Hiển thị giá trị các nút có giá trị chẵn trên cây nhị phân |
| 5 | Đếm số nút có giá trị chẵn trên cây nhị phân |
| 6 | Đếm số con của một nút trên cây nhị phân |
| 7 | Hiển thị giá trị các nút trên cây con trái của cây nhị phân |
| 8 | Duyệt cây nhị phân theo các thứ tự NLR, LNR, LRN |

## Lệnh chạy

```bash
dotnet run 1
dotnet run 2
dotnet run 3
dotnet run 4
dotnet run 5
dotnet run 6
dotnet run 7
dotnet run 8
```

Có thể dùng `bai1` đến `bai8` thay cho `1` đến `8`. Nếu không truyền tham số, chương trình sẽ đọc tên bài từ bàn phím.

## Kết quả chạy
### Bài 1

```
Nhap so nut: 6
Nut thu 1: 10
Nut thu 2: 5
Nut thu 3: 15
Nut thu 4: 2
Nut thu 5: 8
Nut thu 6: 12
Cay (NLR): 10 5 2 8 15 12
So nut: 6
```

### Bài 2

```
Nhap so nut: 6
Nut thu 1: 10
Nut thu 2: 5
Nut thu 3: 15
Nut thu 4: 2
Nut thu 5: 8
Nut thu 6: 12
Cay (NLR): 10 5 2 8 15 12
Tong cac nut: 52
```

### Bài 3

```
Nhap so nut: 6
Nut thu 1: 10
Nut thu 2: 5
Nut thu 3: 15
Nut thu 4: 2
Nut thu 5: 8
Nut thu 6: 12
Cac nut: 10 5 2 8 15 12
```

### Bài 4

```
Nhap so nut: 6
Nut thu 1: 10
Nut thu 2: 5
Nut thu 3: 15
Nut thu 4: 2
Nut thu 5: 8
Nut thu 6: 12
Cay (NLR): 10 5 2 8 15 12
Cac nut chan: 10 2 8 12
```

### Bài 5

```
Nhap so nut: 6
Nut thu 1: 10
Nut thu 2: 5
Nut thu 3: 15
Nut thu 4: 2
Nut thu 5: 8
Nut thu 6: 12
Cay (NLR): 10 5 2 8 15 12
So nut chan: 4
```

### Bài 6

```
Nhap so nut: 6
Nut thu 1: 10
Nut thu 2: 5
Nut thu 3: 15
Nut thu 4: 2
Nut thu 5: 8
Nut thu 6: 12
Cay (NLR): 10 5 2 8 15 12
Nhap nut can dem con: 15
Nut 15 co 1 con
Tong so con chau: 1
```

```
Nhap so nut: 6
Nut thu 1: 10
Nut thu 2: 5
Nut thu 3: 15
Nut thu 4: 2
Nut thu 5: 8
Nut thu 6: 12
Cay (NLR): 10 5 2 8 15 12
Nhap nut can dem con: 20
Khong co nut 20
```

Ngoài số con trực tiếp, chương trình còn in tổng số con cháu của nút đó. Nếu giá trị nhập không có trên cây thì in `Khong co nut`.

### Bài 7

```
Nhap so nut: 6
Nut thu 1: 10
Nut thu 2: 5
Nut thu 3: 15
Nut thu 4: 2
Nut thu 5: 8
Nut thu 6: 12
Cay (NLR): 10 5 2 8 15 12
Cay con trai: 5 2 8
```

### Bài 8

```
Nhap so nut: 6
Nut thu 1: 10
Nut thu 2: 5
Nut thu 3: 15
Nut thu 4: 2
Nut thu 5: 8
Nut thu 6: 12
NLR: 10 5 2 8 15 12
LNR: 2 5 8 10 12 15
LRN: 2 8 5 12 15 10
```
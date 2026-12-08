using System;

namespace Chuong7;

struct SV
{
    public string ma;
    public string hoten;
    public double d1;
    public double d2;
    public double d3;
    public double tb;
}

struct SinhVien
{
    public string MaSV;
    public string Ten;
    public string NgaySinh;
    public string QueQuan;
    public string Lop;
    public double DiemTB;
}

class Node
{
    public SinhVien sv;
    public Node left;
    public Node right;
}

struct NguoiDung
{
    public string Ten;
    public string SDT;
}

struct SVCay
{
    public string MaSV;
    public string Ten;
    public double DiemTB;
}

class NodeSV
{
    public SVCay sv;
    public NodeSV left;
    public NodeSV right;
}

class Program
{
    static void Main(string[] args)
    {
        string ten = args.Length > 0 ? args[0] : Console.ReadLine();
        switch (ten.ToLower())
        {
            case "1": case "bai1": Bai1(); break;
            case "2": case "bai2": Bai2(); break;
            case "th3": case "baith3": BaiTH3(); break;
            case "th4": case "baith4": BaiTH4(); break;
            case "th5": case "baith5": BaiTH5(); break;
            case "th6": case "baith6": BaiTH6(); break;
            case "tk1": case "baitk1": Baitk1(); break;
            case "tk2": case "baitk2": Baitk2(); break;
            default: Console.WriteLine("Không có bài này"); break;
        }
    }

    static string Hoi(string loinhac)
    {
        Console.Write(loinhac);
        return Console.ReadLine();
    }

    static int HoiSo(string loinhac)
    {
        return int.Parse(Hoi(loinhac));
    }

    static double HoiDiem(string loinhac)
    {
        return double.Parse(Hoi(loinhac));
    }

    static void HoanDoi<T>(ref T a, ref T b)
    {
        (a, b) = (b, a);
    }

    static SV[] NhapSV()
    {
        SV[] ds = new SV[HoiSo("Nhap so sinh vien: ")];
        for (int i = 0; i < ds.Length; i++)
        {
            Console.WriteLine("Sinh vien thu " + (i + 1) + ":");
            ds[i].ma = Hoi("Ma sinh vien: ");
            ds[i].hoten = Hoi("Ho ten: ");
            ds[i].d1 = HoiDiem("Diem mon 1: ");
            ds[i].d2 = HoiDiem("Diem mon 2: ");
            ds[i].d3 = HoiDiem("Diem mon 3: ");
            ds[i].tb = (ds[i].d1 + ds[i].d2 + ds[i].d3) / 3;
        }
        return ds;
    }

    static void InSV(SV[] ds)
    {
        Console.WriteLine($"{"Ma",-10}{"Ho ten",-25}{"Mon 1",-8}{"Mon 2",-8}{"Mon 3",-8}{"TB",-8}");
        foreach (SV s in ds)
            Console.WriteLine($"{s.ma,-10}{s.hoten,-25}{s.d1,-8}{s.d2,-8}{s.d3,-8}{s.tb,-8:F2}");
    }

    static void SapXepTB(SV[] ds)
    {
        for (int i = 0; i < ds.Length - 1; i++)
        {
            int max = i;
            for (int j = i + 1; j < ds.Length; j++)
                if (ds[j].tb > ds[max].tb)
                    max = j;
            HoanDoi(ref ds[i], ref ds[max]);
        }
    }

    static void Bai1()
    {
        SV[] ds = NhapSV();
        Console.WriteLine("Danh sach ban dau:");
        InSV(ds);
        SapXepTB(ds);
        Console.WriteLine("Danh sach theo diem trung binh tu cao xuong thap:");
        InSV(ds);
    }

    static void SapXepHoTen(SV[] ds)
    {
        for (int i = 0; i < ds.Length - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < ds.Length; j++)
                if (ds[j].hoten.CompareTo(ds[min].hoten) < 0)
                    min = j;
            HoanDoi(ref ds[i], ref ds[min]);
        }
    }

    static void Bai2()
    {
        SV[] ds = NhapSV();
        Console.WriteLine("Danh sach ban dau:");
        InSV(ds);
        SapXepHoTen(ds);
        Console.WriteLine("Danh sach theo ho ten:");
        InSV(ds);
    }

    static int[] NhapMang()
    {
        int[] arr = new int[HoiSo("Nhap so phan tu: ")];
        for (int i = 0; i < arr.Length; i++)
            arr[i] = HoiSo("arr[" + i + "] = ");
        return arr;
    }

    static void InMang(int[] arr)
    {
        foreach (int x in arr)
            Console.Write(x + " ");
        Console.WriteLine();
    }

    static void BubbleSort(int[] a)
    {
        for (int i = 0; i < a.Length - 1; i++)
            for (int j = 0; j < a.Length - 1 - i; j++)
                if (a[j] > a[j + 1])
                    HoanDoi(ref a[j], ref a[j + 1]);
    }

    static void InsertionSort(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
        {
            int key = a[i];
            int j;
            for (j = i - 1; j >= 0 && a[j] > key; j--)
                a[j + 1] = a[j];
            a[j + 1] = key;
        }
    }

    static void SelectionSort(int[] a)
    {
        for (int i = 0; i < a.Length - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < a.Length; j++)
                if (a[j] < a[min])
                    min = j;
            HoanDoi(ref a[i], ref a[min]);
        }
    }

    static void BaiTH3()
    {
        int[] arr = NhapMang();
        Console.Write("Mang ban dau: ");
        InMang(arr);
        Console.WriteLine("1. Bubble Sort");
        Console.WriteLine("2. Insertion Sort");
        Console.WriteLine("3. Selection Sort");
        switch (HoiSo("Chon giai thuat: "))
        {
            case 1: BubbleSort(arr); break;
            case 2: InsertionSort(arr); break;
            case 3: SelectionSort(arr); break;
            default: Console.WriteLine("Lua chon khong hop le"); return;
        }
        Console.Write("Mang sau khi sap xep: ");
        InMang(arr);
    }

    static SinhVien[] NhapDS()
    {
        SinhVien[] ds = new SinhVien[HoiSo("Nhap so sinh vien: ")];
        for (int i = 0; i < ds.Length; i++)
        {
            Console.WriteLine("Sinh vien thu " + (i + 1) + ":");
            ds[i].MaSV = Hoi("Ma sinh vien: ");
            ds[i].Ten = Hoi("Ten: ");
            ds[i].NgaySinh = Hoi("Ngay sinh: ");
            ds[i].QueQuan = Hoi("Que quan: ");
            ds[i].Lop = Hoi("Lop: ");
            ds[i].DiemTB = HoiDiem("DiemTB: ");
        }
        return ds;
    }

    static void InTieuDe()
    {
        Console.WriteLine($"{"MaSV",-10}{"Ten",-20}{"Ngay sinh",-12}{"Que quan",-15}{"Lop",-10}{"DiemTB",-8}");
    }

    static void InSinhVien(SinhVien s)
    {
        Console.WriteLine($"{s.MaSV,-10}{s.Ten,-20}{s.NgaySinh,-12}{s.QueQuan,-15}{s.Lop,-10}{s.DiemTB,-8:F2}");
    }

    static void InDS(SinhVien[] ds)
    {
        if (ds.Length == 0)
        {
            Console.WriteLine("Danh sach rong");
            return;
        }
        InTieuDe();
        foreach (SinhVien s in ds)
            InSinhVien(s);
    }

    static void NoiBot(SinhVien[] ds, Comparison<SinhVien> sosanh)
    {
        for (int i = 0; i < ds.Length - 1; i++)
            for (int j = 0; j < ds.Length - 1 - i; j++)
                if (sosanh(ds[j], ds[j + 1]) > 0)
                    HoanDoi(ref ds[j], ref ds[j + 1]);
    }

    static void BaiTH4()
    {
        SinhVien[] ds = new SinhVien[0];
        while (true)
        {
            Console.WriteLine("1. Nhap danh sach sinh vien");
            Console.WriteLine("2. Hien thi danh sach");
            Console.WriteLine("3. Sap xep theo Ten (alphabet)");
            Console.WriteLine("4. Sap xep theo MaSV (tang dan)");
            Console.WriteLine("5. Sap xep theo DiemTB (giam dan)");
            Console.WriteLine("0. Thoat");
            switch (HoiSo("Chon: "))
            {
                case 1: ds = NhapDS(); break;
                case 2: InDS(ds); break;
                case 3:
                    NoiBot(ds, (a, b) => a.Ten.CompareTo(b.Ten));
                    InDS(ds);
                    break;
                case 4:
                    NoiBot(ds, (a, b) => a.MaSV.CompareTo(b.MaSV));
                    InDS(ds);
                    break;
                case 5:
                    NoiBot(ds, (a, b) => b.DiemTB.CompareTo(a.DiemTB));
                    InDS(ds);
                    break;
                case 0: return;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }
        }
    }

    static int TimTuyenTinh(int[] a, int x)
    {
        for (int i = 0; i < a.Length; i++)
            if (a[i] == x)
                return i;
        return -1;
    }

    static int TimNhiPhan(int[] a, int x)
    {
        int l = 0, r = a.Length - 1;
        while (l <= r)
        {
            int m = (l + r) / 2;
            if (a[m] == x)
                return m;
            if (a[m] < x)
                l = m + 1;
            else
                r = m - 1;
        }
        return -1;
    }

    static void BaoKetQua(string tenTim, int vt)
    {
        Console.WriteLine(vt == -1
          ? tenTim + ": khong ton tai"
          : tenTim + ": tim thay o vi tri " + vt + " (tinh tu 0)");
    }

    static void BaiTH5()
    {
        int[] a = NhapMang();
        int x = HoiSo("Nhap gia tri X can tim: ");
        BaoKetQua("Linear Search", TimTuyenTinh(a, x));
        BaoKetQua("Binary Search", TimNhiPhan(a, x));
    }

    static void Chen(ref Node T, SinhVien sv)
    {
        if (T == null)
        {
            T = new Node { sv = sv };
            return;
        }
        int c = sv.MaSV.CompareTo(T.sv.MaSV);
        if (c < 0)
            Chen(ref T.left, sv);
        else if (c > 0)
            Chen(ref T.right, sv);
    }

    static Node TimSV(Node T, string ma)
    {
        Node p = T;
        while (p != null && p.sv.MaSV != ma)
            p = ma.CompareTo(p.sv.MaSV) < 0 ? p.left : p.right;
        return p;
    }

    static void DuyetLNR(Node T)
    {
        if (T == null)
            return;
        DuyetLNR(T.left);
        InSinhVien(T.sv);
        DuyetLNR(T.right);
    }

    static void BaiTH6()
    {
        SinhVien[] ds = new SinhVien[0];
        Node T = null;
        while (true)
        {
            Console.WriteLine("1. Nhap danh sach sinh vien");
            Console.WriteLine("2. Hien thi danh sach");
            Console.WriteLine("3. In sinh vien co DiemTB > 7");
            Console.WriteLine("4. Xay dung cay BST theo MaSV");
            Console.WriteLine("5. Tim sinh vien theo MaSV trong cay");
            Console.WriteLine("6. Duyet cay (LNR)");
            Console.WriteLine("0. Thoat");
            switch (HoiSo("Chon: "))
            {
                case 1: ds = NhapDS(); break;
                case 2: InDS(ds); break;
                case 3:
                    int dem = 0;
                    foreach (SinhVien s in ds)
                    {
                        if (s.DiemTB > 7)
                        {
                            if (dem == 0)
                                InTieuDe();
                            InSinhVien(s);
                            dem++;
                        }
                    }
                    if (dem == 0)
                        Console.WriteLine("Khong co sinh vien nao co DiemTB > 7");
                    break;
                case 4:
                    T = null;
                    foreach (SinhVien s in ds)
                        Chen(ref T, s);
                    Console.WriteLine("Da xay dung cay BST");
                    break;
                case 5:
                    if (T == null)
                    {
                        Console.WriteLine("Cay rong, hay xay dung cay truoc");
                        break;
                    }
                    string ma = Hoi("Nhap MaSV can tim: ");
                    Node p = TimSV(T, ma);
                    if (p == null)
                        Console.WriteLine("Khong tim thay sinh vien " + ma);
                    else
                    {
                        InTieuDe();
                        InSinhVien(p.sv);
                    }
                    break;
                case 6:
                    if (T == null)
                        Console.WriteLine("Cay rong");
                    else
                        DuyetLNR(T);
                    break;
                case 0: return;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }
        }
    }

    static NguoiDung[] NhapDanhBa()
    {
        NguoiDung[] ds = new NguoiDung[HoiSo("Nhap so nguoi dung: ")];
        for (int i = 0; i < ds.Length; i++)
        {
            Console.WriteLine("Nguoi dung thu " + (i + 1) + ":");
            ds[i].Ten = Hoi("Ten: ");
            ds[i].SDT = Hoi("So dien thoai: ");
        }
        return ds;
    }

    static void InNguoiDung(NguoiDung u)
    {
        Console.WriteLine($"{u.Ten,-25}{u.SDT,-15}");
    }

    static void InDanhBa(NguoiDung[] ds)
    {
        if (ds.Length == 0)
        {
            Console.WriteLine("Danh ba rong");
            return;
        }
        Console.WriteLine($"{"Ten",-25}{"So dien thoai",-15}");
        foreach (NguoiDung u in ds)
            InNguoiDung(u);
    }

    static int TimTuanTuSDT(NguoiDung[] ds, string sdt)
    {
        return Array.FindIndex(ds, u => u.SDT == sdt);
    }

    static int TimTuanTuTen(NguoiDung[] ds, string ten)
    {
        return Array.FindIndex(ds, u => u.Ten == ten);
    }

    static void SapXepTenDB(NguoiDung[] ds)
    {
        for (int i = 0; i < ds.Length - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < ds.Length; j++)
                if (ds[j].Ten.CompareTo(ds[min].Ten) < 0)
                    min = j;
            HoanDoi(ref ds[i], ref ds[min]);
        }
    }

    static int TimNhiPhanTen(NguoiDung[] ds, string ten)
    {
        int l = 0, r = ds.Length - 1;
        while (l <= r)
        {
            int m = (l + r) / 2;
            int c = ten.CompareTo(ds[m].Ten);
            if (c == 0)
                return m;
            if (c > 0)
                l = m + 1;
            else
                r = m - 1;
        }
        return -1;
    }

    static void ChenNguoiDung(ref NguoiDung[] ds, NguoiDung u, int vt)
    {
        NguoiDung[] moi = new NguoiDung[ds.Length + 1];
        Array.Copy(ds, 0, moi, 0, vt);
        moi[vt] = u;
        Array.Copy(ds, vt, moi, vt + 1, ds.Length - vt);
        ds = moi;
    }

    static void XoaNguoiDung(ref NguoiDung[] ds, int vt)
    {
        NguoiDung[] moi = new NguoiDung[ds.Length - 1];
        Array.Copy(ds, 0, moi, 0, vt);
        Array.Copy(ds, vt + 1, moi, vt, ds.Length - vt - 1);
        ds = moi;
    }

    static void BaoViTri(NguoiDung[] ds, int vt, string khongThay)
    {
        if (vt == -1)
        {
            Console.WriteLine(khongThay);
            return;
        }
        Console.WriteLine("Tim thay o vi tri " + vt + " (tinh tu 0)");
        InNguoiDung(ds[vt]);
    }

    static void Baitk1()
    {
        NguoiDung[] ds = new NguoiDung[0];
        while (true)
        {
            Console.WriteLine("1. Nhap danh sach nguoi dung");
            Console.WriteLine("2. Hien thi danh sach");
            Console.WriteLine("3. Tim tuan tu theo so dien thoai");
            Console.WriteLine("4. Tim tuan tu theo ten");
            Console.WriteLine("5. Sap xep theo ten");
            Console.WriteLine("6. Tim nhi phan theo ten");
            Console.WriteLine("7. Them nguoi dung");
            Console.WriteLine("8. Xoa nguoi dung (theo so dien thoai)");
            Console.WriteLine("0. Thoat");
            switch (HoiSo("Chon: "))
            {
                case 1: ds = NhapDanhBa(); break;
                case 2: InDanhBa(ds); break;
                case 3:
                    string sdtTim = Hoi("Nhap so dien thoai can tim: ");
                    BaoViTri(ds, TimTuanTuSDT(ds, sdtTim), "Khong tim thay so " + sdtTim);
                    break;
                case 4:
                    string tenTim = Hoi("Nhap ten can tim: ");
                    BaoViTri(ds, TimTuanTuTen(ds, tenTim), "Khong tim thay " + tenTim);
                    break;
                case 5:
                    SapXepTenDB(ds);
                    InDanhBa(ds);
                    break;
                case 6:
                    string tenNP = Hoi("Nhap ten can tim: ");
                    BaoViTri(ds, TimNhiPhanTen(ds, tenNP), "Khong tim thay " + tenNP);
                    break;
                case 7:
                    NguoiDung nd = new NguoiDung();
                    nd.Ten = Hoi("Ten: ");
                    nd.SDT = Hoi("So dien thoai: ");
                    int vtChen = HoiSo("Vi tri chen (0.." + ds.Length + "): ");
                    if (vtChen < 0 || vtChen > ds.Length)
                        Console.WriteLine("Vi tri khong hop le");
                    else
                    {
                        ChenNguoiDung(ref ds, nd, vtChen);
                        Console.WriteLine("Da them nguoi dung");
                    }
                    break;
                case 8:
                    string sdtXoa = Hoi("Nhap so dien thoai can xoa: ");
                    int vtXoa = TimTuanTuSDT(ds, sdtXoa);
                    if (vtXoa == -1)
                        Console.WriteLine("Khong tim thay so " + sdtXoa);
                    else
                    {
                        XoaNguoiDung(ref ds, vtXoa);
                        Console.WriteLine("Da xoa nguoi dung");
                    }
                    break;
                case 0: return;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }
        }
    }

    static void InTieuDeCay()
    {
        Console.WriteLine($"{"MaSV",-10}{"Ten",-25}{"DiemTB",-8}");
    }

    static void InSVCay(SVCay s)
    {
        Console.WriteLine($"{s.MaSV,-10}{s.Ten,-25}{s.DiemTB,-8:F2}");
    }

    static bool ChenSV(ref NodeSV T, SVCay sv)
    {
        if (T == null)
        {
            T = new NodeSV { sv = sv };
            return true;
        }
        int c = sv.MaSV.CompareTo(T.sv.MaSV);
        if (c < 0)
            return ChenSV(ref T.left, sv);
        if (c > 0)
            return ChenSV(ref T.right, sv);
        return false;
    }

    static NodeSV TimSVCay(NodeSV T, string ma)
    {
        NodeSV p = T;
        while (p != null && p.sv.MaSV != ma)
            p = ma.CompareTo(p.sv.MaSV) < 0 ? p.left : p.right;
        return p;
    }

    static bool XoaSV(ref NodeSV T, string ma)
    {
        if (T == null)
            return false;
        int c = ma.CompareTo(T.sv.MaSV);
        if (c < 0)
            return XoaSV(ref T.left, ma);
        if (c > 0)
            return XoaSV(ref T.right, ma);

        if (T.left == null)
            T = T.right;
        else if (T.right == null)
            T = T.left;
        else
        {
            NodeSV p = T.right;
            while (p.left != null)
                p = p.left;
            T.sv = p.sv;
            XoaSV(ref T.right, p.sv.MaSV);
        }
        return true;
    }

    static void DuyetLNRSV(NodeSV T)
    {
        if (T == null)
            return;
        DuyetLNRSV(T.left);
        InSVCay(T.sv);
        DuyetLNRSV(T.right);
    }

    static bool LaBST(NodeSV T)
    {
        if (T == null)
            return true;
        if (T.left != null && T.left.sv.MaSV.CompareTo(T.sv.MaSV) >= 0)
            return false;
        if (T.right != null && T.right.sv.MaSV.CompareTo(T.sv.MaSV) <= 0)
            return false;
        return LaBST(T.left) && LaBST(T.right);
    }

    static void Baitk2()
    {
        NodeSV T = null;
        while (true)
        {
            Console.WriteLine("1. Them sinh vien");
            Console.WriteLine("2. Tim sinh vien theo MaSV");
            Console.WriteLine("3. Xoa sinh vien theo MaSV");
            Console.WriteLine("4. Hien thi danh sach (MaSV tang dan)");
            Console.WriteLine("5. Kiem tra tinh chat cay BST");
            Console.WriteLine("0. Thoat");
            switch (HoiSo("Chon: "))
            {
                case 1:
                    SVCay s = new SVCay();
                    s.MaSV = Hoi("Ma sinh vien: ");
                    s.Ten = Hoi("Ten sinh vien: ");
                    s.DiemTB = HoiDiem("Diem trung binh: ");
                    Console.WriteLine(ChenSV(ref T, s)
                      ? "Da them sinh vien"
                      : "Ma sinh vien " + s.MaSV + " da ton tai");
                    break;
                case 2:
                    if (T == null)
                    {
                        Console.WriteLine("Cay rong");
                        break;
                    }
                    string maTim = Hoi("Nhap MaSV can tim: ");
                    NodeSV pTim = TimSVCay(T, maTim);
                    if (pTim == null)
                        Console.WriteLine("Khong tim thay sinh vien " + maTim);
                    else
                    {
                        InTieuDeCay();
                        InSVCay(pTim.sv);
                    }
                    break;
                case 3:
                    if (T == null)
                    {
                        Console.WriteLine("Cay rong");
                        break;
                    }
                    string maXoa = Hoi("Nhap MaSV can xoa: ");
                    Console.WriteLine(XoaSV(ref T, maXoa)
                      ? "Da xoa sinh vien " + maXoa
                      : "Khong tim thay sinh vien " + maXoa);
                    break;
                case 4:
                    if (T == null)
                        Console.WriteLine("Cay rong");
                    else
                    {
                        InTieuDeCay();
                        DuyetLNRSV(T);
                    }
                    break;
                case 5:
                    Console.WriteLine(LaBST(T) ? "Cay thoa tinh chat BST" : "Cay KHONG con la BST");
                    break;
                case 0: return;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }
        }
    }
}
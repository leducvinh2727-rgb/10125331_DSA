using System;
using System.Collections.Generic;

class Khung
{
    public string ten = "";
    public string thamso = "";
    public string diachi = "";
}

class GoiTin
{
    public string noidung = "";
    public int dotre = 0;
    public bool loi = false;
}

class KhachHang
{
    public string ten = "";
    public string gioden = "";
    public string dichvu = "";
}

class Program
{
    static Stack<string> backStack = new Stack<string>();
    static Stack<string> forwardStack = new Stack<string>();
    static string currentPage = "";

    static void Main(string[] args)
    {
        string ten = args.Length > 0 ? args[0] : Console.ReadLine();

        switch (ten.ToLower())
        {
            case "1": case "bai1": Bai1(); break;
            case "2": case "bai2": Bai2(); break;
            case "3": case "bai3": Bai3(); break;
            case "4": case "bai4": Bai4(); break;
            case "5": case "bai5": Bai5(); break;
            case "6": case "bai6": Bai6(); break;
            case "th4": case "baith4": BaiTH4(); break;
            case "th5": case "baith5": BaiTH5(); break;
            case "th6": case "baith6": BaiTH6(); break;
            case "th7": case "baith7": BaiTH7(); break;
            case "th8": case "baith8": BaiTH8(); break;
            case "th9": case "baith9": BaiTH9(); break;
            case "th10": case "baith10": BaiTH10(); break;
            case "th11": case "baith11": BaiTH11(); break;
            default: Console.WriteLine("Không có bài này"); break;
        }
    }

    static int ChonMenu(params string[] muc)
    {
        foreach (string m in muc)
            Console.WriteLine(m);
        Console.Write("Chon: ");
        return int.Parse(Console.ReadLine());
    }

    static string Nhap(string loinhac)
    {
        Console.Write(loinhac);
        return Console.ReadLine();
    }

    static void Bai1()
    {
        string s = Nhap("Nhap bieu thuc: ");
        Console.WriteLine(KtNgoac(s)
          ? "Cac dau ngoac duoc mo va dong dung cach"
          : "Cac dau ngoac khong hop le");
    }

    static void Bai2() { BaiTH4(); }

    static void Bai4() { BaiTH6(); }

    static void Goi(Stack<Khung> st, string ten, string tham)
    {
        Khung f = new Khung();
        f.ten = ten;
        f.thamso = tham;
        f.diachi = st.Count > 0 ? "tro ve " + st.Peek().ten : "he dieu hanh";
        st.Push(f);
        Console.WriteLine("Goi ham " + ten + "(" + tham + ")");
    }

    static void TraVe(Stack<Khung> st)
    {
        if (st.Count == 0)
        {
            Console.WriteLine("Call stack rong, khong co ham nao de tra ve");
            return;
        }
        Khung f = st.Pop();
        Console.WriteLine("Ham " + f.ten + "(" + f.thamso + ") ket thuc, " + f.diachi);
    }

    static void InStack(Stack<Khung> st)
    {
        if (st.Count == 0)
        {
            Console.WriteLine("Call stack rong");
            return;
        }
        Console.WriteLine("Call stack (tu dinh xuong day):");
        foreach (Khung f in st)
            Console.WriteLine("| " + f.ten + "(" + f.thamso + ") - " + f.diachi);
    }

    static void GiaiThua(Stack<Khung> st, int n)
    {
        int k = n;
        while (k >= 1)
        {
            Goi(st, "GiaiThua", k.ToString());
            k--;
        }
        InStack(st);

        long kq = 1;
        for (k = 1; k <= n; k++)
        {
            Khung f = st.Pop();
            kq *= k;
            Console.WriteLine(f.ten + "(" + f.thamso + ") tra ve " + kq);
        }
    }

    static void Bai3()
    {
        Stack<Khung> st = new Stack<Khung>();
        Goi(st, "Main", "");
        while (true)
        {
            switch (ChonMenu("1. Goi ham", "2. Tra ve tu ham", "3. Hien thi call stack",
                             "4. Mo phong de quy GiaiThua(n)", "0. Thoat"))
            {
                case 1:
                    string ten = Nhap("Ten ham: ");
                    string tham = Nhap("Tham so: ");
                    Goi(st, ten, tham);
                    break;
                case 2: TraVe(st); break;
                case 3: InStack(st); break;
                case 4:
                    int n = int.Parse(Nhap("Nhap n (1..20): "));
                    if (n < 1 || n > 20)
                        Console.WriteLine("n khong hop le");
                    else
                        GiaiThua(st, n);
                    break;
                case 0: return;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }
        }
    }

    static void GuiGoiTin(Queue<GoiTin> q)
    {
        GoiTin g = new GoiTin();
        g.noidung = Nhap("Nhap noi dung goi tin: ");
        g.dotre = int.Parse(Nhap("Nhap do tre (ms): "));
        g.loi = Nhap("Goi tin co bi loi khong? (c/k): ") == "c";
        q.Enqueue(g);
    }

    static void NhanGoiTin(Queue<GoiTin> q)
    {
        if (q.Count == 0)
        {
            Console.WriteLine("Khong co goi tin de nhan!");
            return;
        }
        GoiTin g = q.Dequeue();
        Console.WriteLine(g.loi
          ? "Goi tin " + g.noidung + " bi loi duong truyen, bo qua"
          : "Da nhan " + g.noidung + " (do tre " + g.dotre + " ms)");
    }

    static void InGoiTin(Queue<GoiTin> q)
    {
        if (q.Count == 0)
        {
            Console.WriteLine("Hang doi rong");
            return;
        }
        int stt = 1;
        foreach (GoiTin g in q)
        {
            string tt = g.loi ? "loi" : "binh thuong";
            Console.WriteLine(stt++ + ". " + g.noidung + " - do tre " + g.dotre + " ms - " + tt);
        }
    }

    static void Bai5()
    {
        Queue<GoiTin> q = new Queue<GoiTin>();
        while (true)
        {
            switch (ChonMenu("1. Gui goi tin", "2. Nhan goi tin",
                             "3. Hien thi cac goi tin trong hang doi", "0. Thoat"))
            {
                case 1: GuiGoiTin(q); break;
                case 2: NhanGoiTin(q); break;
                case 3: InGoiTin(q); break;
                case 0: return;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }
        }
    }

    static void ThemKhach(Queue<KhachHang> q)
    {
        KhachHang k = new KhachHang();
        k.ten = Nhap("Nhap ten khach hang: ");
        k.dichvu = Nhap("Nhap loai dich vu: ");
        k.gioden = DateTime.Now.ToString("HH:mm:ss");
        q.Enqueue(k);
        Console.WriteLine("Khach " + k.ten + " den luc " + k.gioden);
    }

    static void PhucVuKhach(Queue<KhachHang> q)
    {
        if (q.Count == 0)
        {
            Console.WriteLine("Khong co khach hang nao trong hang doi!");
            return;
        }
        KhachHang k = q.Dequeue();
        Console.WriteLine("Dang phuc vu: " + k.ten + " - " + k.dichvu + " (den luc " + k.gioden + ")");
    }

    static void InKhach(Queue<KhachHang> q)
    {
        Console.WriteLine("Co " + q.Count + " khach dang cho");
        int stt = 1;
        foreach (KhachHang k in q)
            Console.WriteLine(stt++ + ". " + k.ten + " - " + k.dichvu + " - den luc " + k.gioden);
    }

    static void Bai6()
    {
        Queue<KhachHang> q = new Queue<KhachHang>();
        while (true)
        {
            switch (ChonMenu("1. Them khach hang", "2. Phuc vu khach hang",
                             "3. Hien thi trang thai hang doi", "0. Thoat"))
            {
                case 1: ThemKhach(q); break;
                case 2: PhucVuKhach(q); break;
                case 3: InKhach(q); break;
                case 0: return;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }
        }
    }

    static void Visit(string url)
    {
        if (currentPage != "")
            backStack.Push(currentPage);
        currentPage = url;
        forwardStack.Clear();
        Console.WriteLine("Dang truy cap: " + currentPage);
    }

    static void Back()
    {
        if (backStack.Count == 0)
        {
            Console.WriteLine("Khong the quay lai");
            return;
        }
        forwardStack.Push(currentPage);
        currentPage = backStack.Pop();
        Console.WriteLine("Quay lai: " + currentPage);
    }

    static void Forward()
    {
        if (forwardStack.Count == 0)
        {
            Console.WriteLine("Khong the tien len");
            return;
        }
        backStack.Push(currentPage);
        currentPage = forwardStack.Pop();
        Console.WriteLine("Tien len: " + currentPage);
    }

    static void ShowCurrentPage()
    {
        Console.WriteLine(currentPage == ""
          ? "Chua truy cap trang nao"
          : "Trang hien tai: " + currentPage);
    }

    static void BaiTH4()
    {
        backStack.Clear();
        forwardStack.Clear();
        currentPage = "";
        while (true)
        {
            switch (ChonMenu("1. Truy cap trang moi", "2. Quay lai", "3. Tien len",
                             "4. Hien thi trang hien tai", "0. Thoat"))
            {
                case 1: Visit(Nhap("Nhap URL: ")); break;
                case 2: Back(); break;
                case 3: Forward(); break;
                case 4: ShowCurrentPage(); break;
                case 0: return;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }
        }
    }

    static void BaiTH5()
    {
        string s = Nhap("Nhap chuoi ngoac: ");
        bool dung = true;
        foreach (char c in s)
            if (c != '(' && c != ')')
                dung = false;
        Console.WriteLine(dung && KtNgoac(s) ? "Xau dung" : "Xau sai");
    }

    static void InHangDoi(Queue<string> q, string tb)
    {
        if (q.Count == 0)
        {
            Console.WriteLine(tb);
            return;
        }
        int stt = 1;
        foreach (string x in q)
            Console.WriteLine(stt++ + ". " + x);
    }

    static void LayRa(Queue<string> q, string nhan, string rong)
    {
        Console.WriteLine(q.Count > 0 ? nhan + q.Dequeue() : rong);
    }

    static void BaiTH6()
    {
        Queue<string> q = new Queue<string>();
        while (true)
        {
            switch (ChonMenu("1. Them yeu cau in", "2. Xu ly yeu cau in",
                             "3. Hien thi danh sach hang doi", "0. Thoat"))
            {
                case 1: q.Enqueue(Nhap("Nhap ten tai lieu: ")); break;
                case 2: LayRa(q, "Dang in: ", "Khong co yeu cau in nao!"); break;
                case 3: InHangDoi(q, "Hang doi rong"); break;
                case 0: return;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }
        }
    }

    static void BaiTH7()
    {
        Queue<string> q = new Queue<string>();
        while (true)
        {
            switch (ChonMenu("1. Gui du lieu", "2. Nhan du lieu",
                             "3. Hien thi du lieu trong hang doi", "0. Thoat"))
            {
                case 1: q.Enqueue(Nhap("Nhap goi du lieu: ")); break;
                case 2: LayRa(q, "Da nhan: ", "Khong co du lieu de nhan!"); break;
                case 3: InHangDoi(q, "Hang doi rong"); break;
                case 0: return;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }
        }
    }

    static void BaiTH8()
    {
        Queue<string> q = new Queue<string>();
        while (true)
        {
            switch (ChonMenu("1. Them khach hang", "2. Phuc vu khach hang",
                             "3. Hien thi danh sach khach hang cho", "0. Thoat"))
            {
                case 1: q.Enqueue(Nhap("Nhap ten hoac so thu tu khach hang: ")); break;
                case 2: LayRa(q, "Dang phuc vu: ", "Khong co khach hang nao trong hang doi!"); break;
                case 3: InHangDoi(q, "Khong co khach hang nao dang cho"); break;
                case 0: return;
                default: Console.WriteLine("Lua chon khong hop le"); break;
            }
        }
    }

    static bool IsOperand(string s)
    {
        if (s == "")
            return false;
        foreach (char c in s)
            if ((c < '0' || c > '9') && c != '.')
                return false;
        return true;
    }

    static float TinhHT(string postfix)
    {
        Stack<float> stack = new Stack<float>();
        string[] tokens = postfix.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (string s in tokens)
        {
            if (IsOperand(s))
            {
                stack.Push(float.Parse(s));
                continue;
            }
            float phai = stack.Pop();
            float trai = stack.Pop();
            switch (s)
            {
                case "+": stack.Push(trai + phai); break;
                case "-": stack.Push(trai - phai); break;
                case "*": stack.Push(trai * phai); break;
                default: stack.Push(trai / phai); break;
            }
        }
        return stack.Pop();
    }

    static void BaiTH9()
    {
        string s = Nhap("Nhap bieu thuc hau to (cach nhau boi dau cach): ");
        Console.WriteLine("Gia tri bieu thuc: " + TinhHT(s));
    }

    static bool Khop(char mo, char dong)
    {
        return "([{".IndexOf(mo) == ")]}".IndexOf(dong);
    }

    static bool KtNgoac(string s)
    {
        Stack<char> st = new Stack<char>();
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if ("([{".IndexOf(c) >= 0)
                st.Push(c);
            else if (")]}".IndexOf(c) >= 0)
            {
                if (st.Count == 0 || !Khop(st.Pop(), c))
                    return false;
            }
        }
        return st.Count == 0;
    }

    static int Kieu(char c)
    {
        if ("+-*/".IndexOf(c) >= 0) return 2;
        if ("([{".IndexOf(c) >= 0) return 3;
        if (")]}".IndexOf(c) >= 0) return 4;
        return 1;
    }

    static List<string> Tach(string s)
    {
        List<string> kq = new List<string>();
        int i = 0;
        while (i < s.Length)
        {
            if (s[i] == ' ')
                i++;
            else if (Kieu(s[i]) != 1)
                kq.Add(s[i++].ToString());
            else
            {
                int j = i;
                while (j < s.Length && s[j] != ' ' && Kieu(s[j]) == 1)
                    j++;
                kq.Add(s.Substring(i, j - i));
                i = j;
            }
        }
        return kq;
    }

    static bool CauTruc(List<string> tk)
    {
        int truoc = 0;
        foreach (string t in tk)
        {
            int nay = Kieu(t[0]);
            bool sauGiaTri = truoc == 1 || truoc == 4;
            if ((nay == 1 || nay == 3) && sauGiaTri)
                return false;
            if ((nay == 2 || nay == 4) && !sauGiaTri)
                return false;
            truoc = nay;
        }
        return truoc == 1 || truoc == 4;
    }

    static void BaiTH10()
    {
        string s = Nhap("Nhap bieu thuc trung to: ");
        Console.WriteLine(KtNgoac(s) && CauTruc(Tach(s))
          ? "Bieu thuc hop le"
          : "Bieu thuc khong hop le");
    }

    static bool HopLe(string s)
    {
        foreach (char c in s)
            if ("0123456789+-*/() ".IndexOf(c) < 0)
                return false;
        return KtNgoac(s) && CauTruc(Tach(s));
    }

    static int Pri(string s)
    {
        switch (s)
        {
            case "+":
            case "-": return 1;
            case "*":
            case "/": return 2;
            default: return 0;
        }
    }

    static string HauTo(string E)
    {
        Stack<string> st = new Stack<string>();
        List<string> ra = new List<string>();
        foreach (string s in Tach(E))
        {
            if (s == "(")
                st.Push(s);
            else if (s == ")")
            {
                while (st.Peek() != "(")
                    ra.Add(st.Pop());
                st.Pop();
            }
            else if (IsOperand(s))
                ra.Add(s);
            else
            {
                while (st.Count > 0 && Pri(st.Peek()) >= Pri(s))
                    ra.Add(st.Pop());
                st.Push(s);
            }
        }
        while (st.Count > 0)
            ra.Add(st.Pop());
        return string.Join(" ", ra);
    }

    static void BaiTH11()
    {
        string s = Nhap("Nhap bieu thuc trung to: ");
        if (!HopLe(s))
        {
            Console.WriteLine("Bieu thuc khong hop le");
            return;
        }
        string hauto = HauTo(s);
        Console.WriteLine("Bieu thuc hau to: " + hauto);
        Console.WriteLine("Gia tri bieu thuc: " + TinhHT(hauto));
    }
}

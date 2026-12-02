using System;

namespace Chuong6;

class Node
{
    public int info;
    public Node left;
    public Node right;
}

class Program
{
    static void Main(string[] args)
    {
        string choice;
        if (args.Length > 0)
            choice = args[0];
        else
            choice = Console.ReadLine() ?? "";

        switch (choice.Trim().ToLower())
        {
            case "1":
            case "bai1":
                Bai1();
                break;
            case "2":
            case "bai2":
                Bai2();
                break;
            case "3":
            case "bai3":
                Bai3();
                break;
            case "4":
            case "bai4":
                Bai4();
                break;
            case "5":
            case "bai5":
                Bai5();
                break;
            case "6":
            case "bai6":
                Bai6();
                break;
            case "7":
            case "bai7":
                Bai7();
                break;
            case "8":
            case "bai8":
                Bai8();
                break;
            default:
                Console.WriteLine("Không có bài này");
                break;
        }
    }

    static void Them(ref Node root, int val)
    {
        if (root == null)
        {
            root = new Node { info = val, left = null, right = null };
        }
        else if (val < root.info)
            Them(ref root.left, val);
        else if (val > root.info)
            Them(ref root.right, val);
    }

    static Node TaoCay()
    {
        Console.Write("Nhap so nut: ");
        int n = int.Parse((Console.ReadLine() ?? "0").Trim());
        Node root = null;
        for (int idx = 0; idx < n; idx++)
        {
            Console.Write("Nut thu " + (idx + 1) + ": ");
            int val = int.Parse((Console.ReadLine() ?? "0").Trim());
            Them(ref root, val);
        }
        return root;
    }

    static void NLR(Node root)
    {
        if (root != null)
        {
            Console.Write(root.info + " ");
            NLR(root.left);
            NLR(root.right);
        }
    }

    static void LNR(Node root)
    {
        if (root != null)
        {
            LNR(root.left);
            Console.Write(root.info + " ");
            LNR(root.right);
        }
    }

    static void LRN(Node root)
    {
        if (root != null)
        {
            LRN(root.left);
            LRN(root.right);
            Console.Write(root.info + " ");
        }
    }

    static int DemNut(Node root)
    {
        return root == null ? 0 : 1 + DemNut(root.left) + DemNut(root.right);
    }

    static void Bai1()
    {
        Node root = TaoCay();
        Console.Write("Cay (NLR): ");
        NLR(root);
        Console.WriteLine();
        Console.WriteLine("So nut: " + DemNut(root));
    }

    static int TongNut(Node root)
    {
        return root == null ? 0 : root.info + TongNut(root.left) + TongNut(root.right);
    }

    static void Bai2()
    {
        Node root = TaoCay();
        Console.Write("Cay (NLR): ");
        NLR(root);
        Console.WriteLine();
        Console.WriteLine("Tong cac nut: " + TongNut(root));
    }

    static void Bai3()
    {
        Node root = TaoCay();
        Console.Write("Cac nut: ");
        NLR(root);
        Console.WriteLine();
    }

    static void HienChan(Node root)
    {
        if (root != null)
        {
            if (root.info % 2 == 0)
                Console.Write(root.info + " ");
            HienChan(root.left);
            HienChan(root.right);
        }
    }

    static void Bai4()
    {
        Node root = TaoCay();
        Console.Write("Cay (NLR): ");
        NLR(root);
        Console.WriteLine();
        Console.Write("Cac nut chan: ");
        HienChan(root);
        Console.WriteLine();
    }

    static int DemChan(Node root)
    {
        if (root == null)
            return 0;
        int currentEven = root.info % 2 == 0 ? 1 : 0;
        return currentEven + DemChan(root.left) + DemChan(root.right);
    }

    static void Bai5()
    {
        Node root = TaoCay();
        Console.Write("Cay (NLR): ");
        NLR(root);
        Console.WriteLine();
        Console.WriteLine("So nut chan: " + DemChan(root));
    }

    static void Bai6()
    {
        Node root = TaoCay();
        Console.Write("Cay (NLR): ");
        NLR(root);
        Console.WriteLine();
        Console.Write("Nhap nut can dem con: ");
        int target = int.Parse((Console.ReadLine() ?? "0").Trim());

        Node cur = root;
        while (cur != null && cur.info != target)
        {
            cur = target < cur.info ? cur.left : cur.right;
        }

        if (cur == null)
            Console.WriteLine("Khong co nut " + target);
        else
        {
            int childCount = (cur.left != null ? 1 : 0) + (cur.right != null ? 1 : 0);
            Console.WriteLine("Nut " + target + " co " + childCount + " con");
            Console.WriteLine("Tong so con chau: " + (DemNut(cur) - 1));
        }
    }

    static void Bai7()
    {
        Node root = TaoCay();
        Console.Write("Cay (NLR): ");
        NLR(root);
        Console.WriteLine();
        if (root == null || root.left == null)
            Console.WriteLine("Khong co cay con trai");
        else
        {
            Console.Write("Cay con trai: ");
            NLR(root.left);
            Console.WriteLine();
        }
    }

    static void Bai8()
    {
        Node root = TaoCay();
        Console.Write("NLR: ");
        NLR(root);
        Console.WriteLine();
        Console.Write("LNR: ");
        LNR(root);
        Console.WriteLine();
        Console.Write("LRN: ");
        LRN(root);
        Console.WriteLine();
    }
}
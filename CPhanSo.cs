using System;

namespace MenuProject
{
    public class CPhanSo : IComparable<CPhanSo>
    {
        public int TuSo { get; private set; }
        public int MauSo { get; private set; }

        public CPhanSo(int tu, int mau)
        {
            if (mau == 0)
            {
                mau = 1;
            }

            this.TuSo = tu;
            this.MauSo = mau;
            this.RutGon(); 
        }

        public void RutGon()
        {
            if (MauSo < 0)
            {
                TuSo = -TuSo;
                MauSo = -MauSo;
            }

  
            int ucln = UCLN(Math.Abs(TuSo), Math.Abs(MauSo));


            TuSo = TuSo / ucln;
            MauSo = MauSo / ucln;
        }

        public int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public static CPhanSo operator +(CPhanSo a, CPhanSo b)
        {
            int tuMoi = a.TuSo * b.MauSo + b.TuSo * a.MauSo;
            int mauMoi = a.MauSo * b.MauSo;
            return new CPhanSo(tuMoi, mauMoi);
        }

        public static CPhanSo operator -(CPhanSo a, CPhanSo b)
        {
            int tuMoi = a.TuSo * b.MauSo - b.TuSo * a.MauSo;
            int mauMoi = a.MauSo * b.MauSo;
            return new CPhanSo(tuMoi, mauMoi);
        }

        public static CPhanSo operator *(CPhanSo a, CPhanSo b)
        {
            int tuMoi = a.TuSo * b.TuSo;
            int mauMoi = a.MauSo * b.MauSo;
            return new CPhanSo(tuMoi, mauMoi);
        }

        public static CPhanSo operator /(CPhanSo a, CPhanSo b)
        {
            int tuMoi = a.TuSo * b.MauSo;
            int mauMoi = a.MauSo * b.TuSo;
            return new CPhanSo(tuMoi, mauMoi);
        }
        public static bool operator >(CPhanSo a, CPhanSo b)
        {
            return a.CompareTo(b) > 0;
        }

        public static bool operator <(CPhanSo a, CPhanSo b)
        {
            return a.CompareTo(b) < 0;
        }

        public static bool operator >=(CPhanSo a, CPhanSo b)
        {
            return a.CompareTo(b) >= 0;
        }

        public static bool operator <=(CPhanSo a, CPhanSo b)
        {
            return a.CompareTo(b) <= 0;
        }


        public int CompareTo(CPhanSo other)
        {
            long tu1 = (long)this.TuSo * other.MauSo;
            long tu2 = (long)other.TuSo * this.MauSo;

            return tu1.CompareTo(tu2);
        }

        public override string ToString()
        {
            if (MauSo == 1)
            {
                return $"{TuSo}"; 
            }
            return $"{TuSo}/{MauSo}"; 
        }

    }
}

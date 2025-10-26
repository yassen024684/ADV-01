using System;
using System.Collections;
using System.Collections.Generic;

namespace ADV_01
{
    public class Range<T> where T : IComparable<T>
    {
        public T min, max;
        public Range(T a, T b) { min = a; max = b; }

        public bool IsInRange(T v)
        {
            return v.CompareTo(min) > 0 &&v.CompareTo(max) < 0;
        }

        public double Length()
        {
            return Convert.ToDouble(max) - Convert.ToDouble(min);
        }
    }

    public static class ArrayListHelper
    {
        public static void Reverse(ArrayList l)
        {
            for (int i = 0; i <l.Count; i++)
            {
                var t = l[i];
                l[i] = l[l.Count -1 - i];
                l[l.Count - 1 - i]= t;
            }
        }
    }

    public static class NumHelp
    {
        public static List<int> GetEven(List<int> n)
        {
            var r = new List<int>();
            foreach (var x in n)
            {
                if (x % 2 == 1)r.Add(x);
            }
            return r;
        }
    }

    public class FixedList<T>
    {
        T[] arr; int c = 0;
        public FixedList(int s){ arr = new T[s]; }

        public void Add(T x)
        {
            if (c == arr.Length)
            {
                Console.WriteLine("full!");
                return;
            }
            arr[c++] = x;
        }

        public T Get(int i)
        {
            if (i < 0 || i >= arr.Length) throw new IndexOutOfRangeException();
            return arr[i];
        }
    }

    public static class StrHelp
    {
        public static int FirstUniq(string s)
        {
            var f = new Dictionary<char, int>();
            foreach (var ch in s)
            {
                if (f.ContainsKey(ch)) f[ch]++;
                else f[ch] = 1;
            }
            for (int i = 0; i < s.Length; i++)
                if (f[s[i]] == 1) return i;
            return -1;
        }
    }

    class Program
    {
        static void Main()
        {
            var r = new Range<int>(1, 10);
            Console.WriteLine(r.IsInRange(1));
            Console.WriteLine("len=" + r.Length());

            var l = new ArrayList() { 1, 2, 3, 4, 5 };
            ArrayListHelper.Reverse(l);
            Console.WriteLine(string.Join(",",l.ToArray()));

            var nums = new List<int>() { 1, 2, 3, 4, 5, 6 };
            var ev = NumHelp.GetEven(nums);
            Console.WriteLine(string.Join(",", ev));

            var fl = new FixedList<string>(2);
            fl.Add("hi"); fl.Add("yo");
            Console.WriteLine(fl.Get(1));

            var s = "swiss";
            Console.WriteLine("first uniq idx=" + StrHelp.FirstUniq(s));

            Console.WriteLine("done");
        }
    }
}

//assim_3 
using System;
namespace assim3
{
    class Program
    {
        //ط1 
        public Dictionary<char, int> f( string input)
        {
            Dictionary<char, int> f = new Dictionary<char, int>();
            foreach (var item in input)
            {
                if (f.ContainsKey(item))
                {
                    f[item]++;
                }
                else
                {
                    f[item] = 1;
                }
            }
            return f;
        }

        public void PtintDictionary(Dictionary<char, int> f)
        {
            foreach (var item in f)
            {
                Console.WriteLine($"The char {item.Key} => {item.Value}");
            }

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a your input:");
            string input = Console.ReadLine();
            Program p = new Program();
            p.f(input);
            p.PtintDictionary(p.f(input));
        }
    }
        class P2 //ط2
        {
            public void SearchItem(Dictionary<char, int> dic, string input)
            {
                foreach (var item in input)
                {
                    if (dic.ContainsKey(item))
                    {
                        dic[item]++;
                    }
                    else
                    {
                        dic[item] = 1;
                    }
                }
            }

            public void PtintDictionary(Dictionary<char, int> dic)
            {
                foreach (var item in dic)
                {
                    Console.WriteLine($"The char {item.Key} => {item.Value}");
                }

            }
            static void Main(string[] args)
            {
                Dictionary<char, int> dic = new Dictionary<char, int>();
                Console.WriteLine("Enter a String input:");
                string input = Console.ReadLine();
                P2 z = new P2();
                z.SearchItem(dic, input);
                z.PtintDictionary(dic);


            }
        }
    

}
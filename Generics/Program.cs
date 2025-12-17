using System;

namespace Generics
{
    class Example<T>
    {
        T box;

        public Example(T box)
        {
            this.box = box;
        }

        public T getBox()
        {
            return this.box;
        }
    }
        internal class Program
        {
            static void Main(string[] args)
            {
                Example<int> e = new Example<int>(20);
                Example<string> e1 = new Example<string>("Hello Generics");
                Example<char> e2 = new Example<char>('V');

                Console.WriteLine(e.getBox());
                Console.WriteLine(e1.getBox());
                Console.WriteLine(e2.getBox());
                Console.ReadLine();
            }
        }
    }

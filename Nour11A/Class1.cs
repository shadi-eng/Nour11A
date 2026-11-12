using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nour11A
{
    internal class Class1
    {
        static void Main(string[] args)
        {
            Node<int> n6=null;
          
            //تتم اضافة حلقة جديدة قي البداية
            for(int i=10;i>=0; i-=2)
            {
                n6 = new Node<int>(i, n6);
            }
            //لذلط نحصل على 
            //0->2->4->6->8->10->null

            Console.WriteLine(n6.GetValue());
            Console.WriteLine(n6);


            Node<int> n66= null;

            //تتم اضافة حلقة جديدة قي البداية
            for (int i = 0; i <=10; i += 2)
            {
                n66 = new Node<int>(i, n66);
            }
            //لذلط نحصل على 
            //10->8->6->4->2->0->null

            Console.WriteLine(n66.GetValue());
            Console.WriteLine(n66);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nour11A
{
    internal class Class1
    {
        static void MainTest(string[] args)
        {
            //Node<int> n6=null;

            ////تتم اضافة حلقة جديدة قي البداية
            //for(int i=10;i>=0; i-=2)
            //{
            //    n6 = new Node<int>(i, n6);
            //}
            ////لذلط نحصل على 
            ////0->2->4->6->8->10->null

            //Console.WriteLine(n6.GetValue());
            //Console.WriteLine(n6);


            //Node<int> n66= null;

            ////تتم اضافة حلقة جديدة قي البداية
            //for (int i = 0; i <=10; i += 2)
            //{
            //    n66 = new Node<int>(i, n66);
            //}
            ////لذلط نحصل على 
            ////10->8->6->4->2->0->null

            //Console.WriteLine(n66.GetValue());
            //Console.WriteLine(n66);


            // 1 4 -6 9
            int[] arr = new int[4];
            arr[0] = 1;
            arr[1] = 4;
            arr[2] = -6;
            arr[3] = 9;

            int[] arr2 = { 1, 4, -6, 9 };
            Node<int> n1= ArrayToNode(arr2);
            //in code section we should save a ref to the original node(first node)
            Node<int> pos = n1;
            int sum = 0;
            while(pos!=null)
            {
                sum += pos.GetValue();
                pos = pos.GetNext();
            }
            Console.WriteLine(sum);
            Console.WriteLine("********");

            int sum2 = SumNode(n1);
            Console.WriteLine(sum2);
        }


        //العمليات الخارجية التي تتلقى مؤشر من نوعية Node
        //لا حاجة لاستخدام مؤشر اضافي للمحافظة على السلسة
        //function that calc aND  return the sum of some Node
        public static int SumNode(Node<int> n1)
        {
            int sum = 0;
            while (n1 != null)
            {
                sum += n1.GetValue();
                n1 = n1.GetNext();
            }
            return sum;
        }

        //The next method will be used to create Chain quiqly from Array
        //عملية التي تتلقى مصفوفة اعداد صحيحىة وتعيد سلسلة اعداد من نفس القيم
        public static Node<int> ArrayToNode(int[] arr)
        {
            Node<int> n1 = null;
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                n1 = new Node<int>(arr[i], n1);
            }
            return n1;
        }
    }
}

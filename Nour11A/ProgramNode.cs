using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nour11A
{
    internal class ProgramNode
    {
        static void Main444(string[] args)
        {
            Node<int> n6 = null;
            for (int i = 10; 10 >= 0; i -= 2)
            {
                n6 = new Node<int>(i);
            }
            Console.WriteLine(n6.GetValue());
        

        //    Node<int> n1 = new Node<int>(10);
        //    Node<int> n2 = new Node<int>(10, null);
        //    //above are the same result

        //    //n1--> (10)->(20)
        //    //Node<int> n3 = new Node<int>(10, 20);//הידור
        //    Node<int> n44 = new Node<int>(20);
        //    Node<int> n4 = new Node<int>(10, n44);
        //    n44.SetNext(n4);//سلسلة دائرية
        //    //او بطريقة مختصرة
        //    Node<int> n5 = new Node<int>(10, new Node<int>(20));
        ///n6-->(10)->(8)->(6)->(4)->(2)-(0)->null
    }
    }
}

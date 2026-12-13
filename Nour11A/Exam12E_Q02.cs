using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nour11A
{
    internal class Exam12E_Q02
    {
        static void Main(string[] args)
        {
            //Shelf shelf1 = new Shelf("Math");
            //shelf1.SetAmount(shelf1.GetAmount()+1);
            //shelf1.GetAmount() += 1; //Error because GetAmount() returns a value, not a reference
        
            Library lb1 = new Library();
            lb1.Add("Math");
            lb1.Add("Math");
            lb1.Add("Math");
          
            lb1.Add("CS");
            lb1.Add("Math");
            lb1.Add("CS");
            lb1.Add("Arabic");

            lb1.Add("Math");
            lb1.Add("Math");
            lb1.Add("Math");

            lb1.Add("Math");
            lb1.Add("Math");
            lb1.Add("Math");
            lb1.Add("Math");
        }
    }

    class Library
    { 
        private Node<Shelf> n1;
        //private Node<Shelf> Last;

        public Library()
        {
            this.n1 = null;
        }

        public void Add(string name)
        {
            if (n1 == null) //اول كتاب واول رف
            {
                //Shelf s1 = new Shelf(name);
                //s1.SetAmount(1);
                //n1 = new Node<Shelf>(s1);
                //Or we can do it shorter
                n1 = new Node<Shelf>(new Shelf(name));
                n1.GetValue().SetAmount(1);
                return; //stop the method after adding the first shelf
            }
            //معالجة ادخال كتاب جديد ليس الاول
            Node<Shelf> pos = n1;
            while (pos != null)
            {
                Console.WriteLine(DateTime.Now.ToLongTimeString());
                Shelf s1= pos.GetValue();
                if(s1.GetName() == name && s1.GetAmount() < 10)
                {
                    s1.SetAmount(s1.GetAmount() + 1);
                    return; //stop the method after adding the book to the existing shelf
                }
                //if (pos.GetValue().GetName() == name
                //    && pos.GetValue().GetAmount()<10)
                //{
                //    pos.GetValue().SetAmount(pos.GetValue().GetAmount() + 1);
                //    return; //stop the method after adding the book to the existing shelf
                //}
                pos = pos.GetNext();
            }

            //يجب اضافة رف جديد للكتاب to the end
            pos = n1;
            while (pos.HasNext())
                pos = pos.GetNext();

            Shelf s2 = new Shelf(name);
            s2.SetAmount(1);
            pos.SetNext(new Node<Shelf>(s2));

        }


        public void AddProMax(string name)
        {
            if (n1 == null) //اول كتاب واول رف
            {
                n1 = new Node<Shelf>(new Shelf(name));
                n1.GetValue().SetAmount(1);
                return; //stop the method after adding the first shelf
            }

            Node<Shelf> pos = GetLastShelfByName(name);
            if (pos != null)//يوجد رف بنفس الاسم
            {
                if (pos.GetValue().GetAmount() < 10)
                {
                    pos.GetValue().SetAmount(pos.GetValue().GetAmount() + 1);
                    return; //stop the method after adding the book to the existing shelf
                }
                else 
                { 
                    Node<Shelf> pos2 = pos.GetNext();
                    Shelf s2 = new Shelf(name);
                    s2.SetAmount(1);
                    pos.SetNext(new Node<Shelf>(s2,pos2));

                }
                return; //stop the method after adding the book to the existing shelf
            }

            //يجب اضافة رف جديد للكتاب to the end
            pos = n1;
            while (pos.HasNext())
                pos = pos.GetNext();
            Shelf s3 = new Shelf(name);
            s3.SetAmount(1);
            pos.SetNext(new Node<Shelf>(s3));

        }

        //function that returns the last shelf with the given name
        //if no shelf with the given name is found, return null
        public Node<Shelf> GetLastShelfByName(string name)
        {
            Node<Shelf> pos = n1;
            Node<Shelf> lastFound = null;
            while (pos != null)
            {
                if (pos.GetValue().GetName() == name)
                    lastFound = pos;
                pos = pos.GetNext();
            }
            return lastFound;
        }
    }


    class Shelf
    {
        private string name;
        private int amount;

        public Shelf(string name)
        {
            this.name = name;
            this.amount = 0;
            //this zaed
            //كل الامر this.amount=0 زائد
            //لان الصفة تحصل على القيمة الافتراضية للنوع int وهي 0
            //في الامتحان يفضل كتابتها بشكل صريح
        }

        public string GetName()
        {
            return name;
        }
        public int GetAmount()
        {
            return amount;
        }

        public void SetAmount(int amount)
        {
            this.amount = amount;
        }
        public void SetName(string name)
        {
            {
                this.name = name;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace home_work_and_tergul_to_the_exam
{
    internal class Program
    {
        static void task1()
        {
            Console.WriteLine("pick any number u want");
            int num = int.Parse(Console.ReadLine());
            if (num > 0)
            {
                if (num % 2 == 0)
                {
                    Console.WriteLine("the number is positive and even");
                }
                else
                {
                    Console.WriteLine("the number is positive and odd");
                }
            }

            else if (num < 0)
            {
                Console.WriteLine("the number is negative");
            }
            else
            {
                Console.WriteLine("the num is zero");
            }


        }
        static void task2()
        {
            double price_per_kwh = 0;
            double tax;
            Console.WriteLine("what is your electrical usage?");
            double usage = double.Parse(Console.ReadLine());
            if (usage > 0 && usage <= 300)
            {
                price_per_kwh = 0.5;
            }
            else if (usage > 300 && usage <= 600)
            {
                price_per_kwh = 0.7;
            }
            else
            {
                price_per_kwh = 1;
            }
            Console.WriteLine("are u a buisness?");
            bool buisness = bool.Parse(Console.ReadLine());
            if (buisness == true)
            {
                tax = 1.15;
            }
            else
            {
                tax = 1.05;
            }
            Console.WriteLine("your elct bill will be: " + ((price_per_kwh * usage) * tax));
        }
        static void task3()
        {
            double priceForRide;
            Console.WriteLine("are u using a city transport?");
            bool ride = bool.Parse(Console.ReadLine());
            if (ride == true)
            {
                priceForRide = 6;
            }
            else
            {
                priceForRide = 12;
            }
            Console.WriteLine("are u a student, gimlei or normal? (pick 1 and write it)");
            string typ = Console.ReadLine();
            if (typ == "student")
            {
                priceForRide = priceForRide - priceForRide * 0.2;
            }
            else if (typ == "gimlei")
            {
                priceForRide = priceForRide - priceForRide * 0.2;
            }
            else if (typ == "normal")
            {
                priceForRide = priceForRide - priceForRide * 0.2;
            }
            Console.WriteLine("the price for ur ride is: " + priceForRide);
        }
        static void task4()
        {
            double basicPrice = 0;
            Console.WriteLine("what is ur age?");
            double age = double.Parse(Console.ReadLine());
            if (age <= 18)
            {
                basicPrice = 120;
                Console.WriteLine("are u learning in school?");
                bool school = bool.Parse(Console.ReadLine());
                if (school == true)
                {
                    basicPrice = basicPrice - basicPrice * 0.2;
                }
            }
            else if (age >= 19 && age < 60)
            {
                basicPrice = 180;
                Console.WriteLine("are u a VIP?");
                bool vip = bool.Parse(Console.ReadLine());
                if (vip == true)
                {
                    basicPrice = basicPrice + basicPrice * 0.3;
                }

            }
            else
            {
                basicPrice = 150;
                Console.WriteLine("are u gimlai chal?");
                bool gimlai = bool.Parse(Console.ReadLine());
                if (gimlai == true)
                {
                    basicPrice = basicPrice - basicPrice * 0.15;
                }
            }
            Console.WriteLine("the total price is: " + basicPrice);
        }
        static void task5()
        {
            double price = 0;
            Console.WriteLine("what is ur room? sweet or normal room (choose 1 and write it)");
            string room = Console.ReadLine();
            Console.WriteLine("are u coming in the weekend?");
            bool arive = bool.Parse(Console.ReadLine());
            Console.WriteLine("are u haver moadon?");
            bool moadon = bool.Parse(Console.ReadLine());
            if (room == "sweet")
            {
                price = 700;
                if (arive == true)
                {
                    price = price + price * 0.1;
                }
                if (moadon == true)
                {
                    price = price - price * 0.15;
                }
            }
            Console.WriteLine("price for 1 night is: " + price);
        }
        static void task6()
        {
            double price = 0;
            Console.WriteLine("what is ur age?");
            double age = double.Parse(Console.ReadLine());
            if (age <= 12)
            {
                price = 50;
                Console.WriteLine("are u coming on sturday?");
                bool day = bool.Parse(Console.ReadLine());
                if (day == true)
                {
                    price = price + 10;
                }
            }
            else if (age >= 13 && age <= 17)
            {
                price = 70;
                Console.WriteLine("are u member in the moadon?");
                bool member = bool.Parse(Console.ReadLine());
                if (member == true)
                {
                    price = price - price * 0.2;
                }
            }
            else
            {
                price = 100;
                Console.WriteLine("are u a VIP?");
                bool vip = bool.Parse(Console.ReadLine());
                if (vip == true)
                {
                    price = price + price * 0.3;
                }
            }
            Console.WriteLine("the price is: " + price);
        }
        static void task8()
        {
            Console.WriteLine("enter a number");
            int num = int.Parse(Console.ReadLine());
            if (num % 2 == 0)
            {
                if (num % 4 == 0)
                {
                    Console.WriteLine("the number is even and diveable by 4");
                }
                else
                {
                    Console.WriteLine("זוגי אבל לא מתחלק ב4");
                }
            }
            else
            {
                Console.WriteLine("the number is odd");
            }
        }
        static void task9()
        {
            Console.WriteLine("enter ur shem meshtamesh");
            string shem = Console.ReadLine();
            if (shem == "admin")
            {
                Console.WriteLine("enter ur password");
                int password = int.Parse(Console.ReadLine());
                if(password == 1234)
                {
                    Console.WriteLine("gisha ushra");
                }
                else
                {
                    Console.WriteLine("סיסמה שגויה");
                }
            }
            else
            {
                Console.WriteLine("משתמש לא קיים");
            }
        }
        static void task10()
        {
            Console.WriteLine("what is the temp of the water?");
            int temp = int.Parse(Console.ReadLine());
            if (temp > 0)
            {
                if (temp < 100)
                {
                    Console.WriteLine("the water is liquid");
                }
                else
                {
                    Console.WriteLine("רתיחה");
                }
            }
            else
            {
                Console.WriteLine("קרח");
            }
        }
      
        static void task11()
        {
            Console.WriteLine("enter a tav");
            char tav = char.Parse(Console.ReadLine());
            if (tav == 65 || tav == 69 || tav == 73 || tav == 79 || tav == 85 || tav == 97 || tav == 101 || tav == 105 || tav == 108 || tav == 111 || tav == 117)
            {
                
                if(tav == 65 || tav == 69 || tav == 73 || tav == 79 || tav == 85)
                {
                    Console.WriteLine("the tav is ot nikud gdola");
                }
                else
                {
                    Console.WriteLine("the tav is ot nikud ktana");
                }
            }
            else
            {
                Console.WriteLine("the tav is normal ot");
            }
        }
        static void task12()
        {
            Console.WriteLine("enter any tav");
            char tav = char.Parse(Console.ReadLine());
            if (tav == 'a' || tav == 'e' || tav == 'i' || tav == 'o' || tav == 'u' || tav == 'A' || tav == 'E' || tav == 'O' || tav == 'I' || tav == 'U')
            {
                if (tav == 'A' || tav == 'E' || tav == 'O' || tav == 'U' || tav == 'I')
                {
                    Console.WriteLine("ot nikud gdola");
                }
                else
                {
                    Console.WriteLine("ot nikud ktana");
                }
            }
            else
            {
                Console.WriteLine("ot rgila");
            }
        }
        static void task13()
        {
            Console.WriteLine("what is the hour?");
            int hour = int.Parse(Console.ReadLine());
            if (hour < 12)
            {
                if(hour < 6)
                {
                    Console.WriteLine("lyla");
                }
                else
                {
                    Console.WriteLine("boker");
                }
            }
            else if (hour >= 12)
            {
                if(hour < 18)
                {
                    Console.WriteLine("צהריים או יום");
                }
                else
                {
                    Console.WriteLine("ערב");
                }
            }
        }
        static void Main(string[] args)
        {
            //task1();
            //task2();
            //task3();
            //task4();
            //task5();
            //task6();
            //task8();
            //task9();
            //task10();
            //task11();
            //task12(); //עשיתי את משימה 11 פעמיים, פעם אחת עם מספרים ופעם שנייה עם אותיות
            //task13();
        }
    }
} 
    

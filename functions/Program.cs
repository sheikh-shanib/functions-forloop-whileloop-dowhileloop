using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace functions
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Console.WriteLine("  presss 1 for for loop questions");
            Console.WriteLine("  presss 2 for while loop questions");
            Console.WriteLine("  presss 3 for do while loop questions");
            int choice = int.Parse(Console.ReadLine());
            if (choice == 1 )
                {
                Console.WriteLine("  presss 1 for Odd Even");
                Console.WriteLine("  presss 2 for Fibonachi");
                Console.WriteLine("  presss 3 for Table");
                Console.WriteLine("  presss 4 for Sumation");
                Console.WriteLine("  presss 5 for Factorial");
                Console.WriteLine("  presss 6 for Prime or not prime");
                Console.WriteLine("  presss 7 for Range of prime and composit numbers");
                int option = int.Parse(Console.ReadLine());
                if (option == 1 )
                {
                    Console.WriteLine("enter the number ");
                    int i = int.Parse(Console.ReadLine());
                    Console.WriteLine("enter the ending number");
                    int b = int.Parse(Console.ReadLine());
                    oddeven(i, b);
                }
                else if (option == 2)
                {
                    Console.WriteLine("enter the number");
                    int w = int.Parse(Console.ReadLine());
                    fibonachi(w);
                }
                else if (option == 3)
                {
                    Console.WriteLine(" enter the number");
                    int num = int.Parse(Console.ReadLine());
                    table(num);
                }
                else if (option == 4)
                {
                    Console.WriteLine("enter the number");
                    int m = int.Parse(Console.ReadLine());
                    sammaition(m);
                }
                else if (option == 5)
                {
                    Console.WriteLine("enter the number");
                    int m = int.Parse(Console.ReadLine());
                    factorial(m);
                }
                else if (option == 6)
                {
                    Console.WriteLine("enter the number");
                    int mnumber = int.Parse(Console.ReadLine());
                    prime_or_not_prime(mnumber);
                }
                else if (option == 7)
                {
                    Console.WriteLine(" enter minimum number");
                    int i = int.Parse(Console.ReadLine());
                    Console.WriteLine(" enter maximum number");
                    int max = int.Parse(Console.ReadLine());
                    range_of_prime_and_composit_number(i, max);
                }
            }
            else  if (choice == 2)
            {
                {
                    Console.WriteLine("  presss 1 for Odd Even");
                    Console.WriteLine("  presss 2 for Fibonachi");
                    Console.WriteLine("  presss 3 for Table");
                    Console.WriteLine("  presss 4 for Sumation");
                    Console.WriteLine("  presss 5 for Factorial");
                    Console.WriteLine("  presss 6 for Prime or not prime");
                    Console.WriteLine("  presss 7 for Range of prime and composit numbers");
                    int option = int.Parse(Console.ReadLine());
                    if (option == 1)
                    {
                        Console.WriteLine("enter the number ");
                        int min = int.Parse(Console.ReadLine());
                        Console.WriteLine("enter the maximum number");
                        int max = int.Parse(Console.ReadLine());
                        whileloop_oddeven(min,max);
                    }
                    else if (option == 2)
                    {
                        Console.WriteLine("enter the number");
                        int w = int.Parse(Console.ReadLine());
                       whileloop_fibonachi(w);
                    }
                    else if (option == 3)
                    {
                        Console.WriteLine(" enter the number");
                        int num = int.Parse(Console.ReadLine());
                        whileloop_table(num);
                    }
                    else if (option == 4)
                    {
                        Console.WriteLine("enter the number");
                        int num = int.Parse(Console.ReadLine());
                        whileloop_sammaition(num);
                    }
                    else if (option == 5)
                    {
                        Console.WriteLine("enter the number");
                        int m = int.Parse(Console.ReadLine());
                       whileloop_factorial(m);
                    }
                    else if (option == 6)
                    {
                        Console.WriteLine("enter the number");
                        int m = int.Parse(Console.ReadLine());
                       whileloop_prime_or_not_prime(m);
                    }
                    else if (option == 7)
                    {
                        Console.WriteLine(" enter minimum number");
                        int num = int.Parse(Console.ReadLine());
                        Console.WriteLine(" enter maximum number");
                        int max = int.Parse(Console.ReadLine());
                       whileloop_range_of_prime_and_composit_number(num, max);
                    }
                }
                     
            }
            else if (choice == 3)
            {
                Console.WriteLine("  presss 1 for Odd Even");
                Console.WriteLine("  presss 2 for Fibonachi");
                Console.WriteLine("  presss 3 for Table");
                Console.WriteLine("  presss 4 for Sumation");
                Console.WriteLine("  presss 5 for Factorial");
                Console.WriteLine("  presss 6 for Prime or not prime");
                Console.WriteLine("  presss 7 for Range of prime and composit numbers");
                int option = int.Parse(Console.ReadLine());
                if (option == 1)
                {
                    Console.WriteLine("enter the number ");
                    int num = int.Parse(Console.ReadLine());
                    Console.WriteLine("enter the maximum number");
                    int max = int.Parse(Console.ReadLine());
                    dowhile_evenodd(num, max);
                }
                else if (option == 2)
                {
                    Console.WriteLine("enter the number");
                    int w = int.Parse(Console.ReadLine());
                    dowhile_fibonachi(w);
                }
                else if (option == 3)
                {
                    Console.WriteLine(" enter the number");
                    int num = int.Parse(Console.ReadLine());
                    dowhile_table(num);
                }
                else if (option == 4)
                {
                    Console.WriteLine("enter the number");
                    int num = int.Parse(Console.ReadLine());
                    dowhile_sammaition(num);
                }
                else if (option == 5)
                {
                    Console.WriteLine("enter the number");
                    int m = int.Parse(Console.ReadLine());
                    dowhile_factorial(m);
                }
                else if (option == 6)
                {
                    Console.WriteLine("enter the number");
                    int m = int.Parse(Console.ReadLine());
                   dowhile_prime_or_not_prime(m);
                }
                else if (option == 7)
                {
                    Console.WriteLine(" enter minimum number");
                    int num = int.Parse(Console.ReadLine());
                    Console.WriteLine(" enter maximum number");
                    int max = int.Parse(Console.ReadLine());
                   dowhile_range_of_prime_and_composit_numbers(num, max);
                }
            }

        }
       
        
        
        // for loop questions?
        static public void oddeven(int a, int b)
        {
            for (int i = a; i <= b; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i + "= it is a even ");
                }
                else
                {
                    Console.WriteLine(i + "= it is a odd");
                }
            }
               //  Console.WriteLine("enter the number ");
                //  int i = int.Parse(Console.ReadLine());
                //  Console.WriteLine("enter the ending number");
                //  int b = int.Parse(Console.ReadLine());
                //   oddeven(i, b);

            
        }
        static public void fibonachi(int w)
        {
            int a = 0;
            int b = 1;
            for (int i = 1; i <= w; i++)
            {
                Console.WriteLine(a);
                int next = a + b;
                a = b; b = next;
            }
            // Console.WriteLine("enter the number");
            // int w = int.Parse(Console.ReadLine());
            // fibonachi(w);

        }
        static public void table(int num)
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(num + " x " + i + " = " + num * i);
            }
            //  Console.WriteLine(" enter the number");
            // int num = int.Parse(Console.ReadLine());
            //  table(num);
        }
        static public void sammaition(int m)
        {
            int sum = 0;
            for (int i = 1; i <= m; i++)
            {
                sum += i;
            }
            Console.WriteLine("sum from 1 to " + m + " is " + sum);


            // Console.WriteLine("enter the number");
            // int m = int.Parse(Console.ReadLine());
            // sammaition(m);






        }
        static public void factorial(int m)
        {
            int fact = 1;
            for (int i = 1; i <= m; i++)
            {
                fact *= i;

            }
            Console.WriteLine(m + " = " + fact);
        }
        // Console.WriteLine("enter the number");
        //    int m = int.Parse(Console.ReadLine());
        // factorial(m);



        static public void prime_or_not_prime(int number)
        {
            int flag = 0;
            for (int i = 2; i <= number/2; i++)
            {
                if (number % i == 0)
                    flag = 1;
            }
            if (flag == 0)
            {
                Console.WriteLine(" number is prime");
            }
            else
            {
                Console.WriteLine(" number is not prime");
                
            }
            //console.writeline("enter the number");
            //int mnumber=int.Parse(Console.ReadLine());
            //prime_or_not_prime(number);


        }
        static public void range_of_prime_and_composit_number(int min, int max)
        {
            for (int i = min; i < max; i++)
            {
                int flag = 0;
                for (int j = 2; j < i; j++)
                {
                    if (i % j == 0)

                        flag = 1;
                }
                if (flag == 0)
                {
                    Console.WriteLine(i + "  is prime ");
                }
                else
                {
                    Console.WriteLine(i + "  is composit");
                    flag = 1;

                }
            }
             //   Console.WriteLine(" enter minimum number");
              //  int i = int.Parse(Console.ReadLine());
               // Console.WriteLine(" enter maximum number");
              //  int max = int.Parse(Console.ReadLine());
              //  range_of_prime_and_composit_number(i, max);




            // whileloop questions?
        }
        static public void whileloop_oddeven(int min , int max)

        {
            
            while(min <= max)
            {
                if (min % 2 == 0)
                {
                    Console.WriteLine(min + " is even");
                }
                else
                {
                    Console.WriteLine(min +" is odd");
                }
                min++;
            }
           // Console.WriteLine("enter the minimum number");
           // int min = int.Parse(Console.ReadLine());
           // Console.WriteLine("enter the maximum number");
           // int max = int.Parse(Console.ReadLine());
           // whileloop_oddeven(min, max);
        }
        static public void whileloop_fibonachi(int w)
        {
            int a = 0;int b = 1;
            int i = 1;
            while(i< w)
            {
                Console.WriteLine(a);
                int next = a + b;
                a = b;
                b = next;
                i++;
            }
           // Console.WriteLine("enter the number");
           // int w = int.Parse(Console.ReadLine());
           // whileloop_fibonachi(w);
        }
        static public void whileloop_table(int num)
        {
            int i = 1;
            while (i<= 10)
            {
                num = num * 1;
                Console.WriteLine(num + " x " + i + " = " + num*i);
                i++;
            }
           // Console.WriteLine(" enter the number");
           /// int num = int.Parse(Console.ReadLine());
           // whileloop_table(num);
        }
        static public void whileloop_sammaition(int num)
        {
            int sum = 0;
            int i = 1;
            while(i <= num)
            {
                sum = sum+ i;
                
                i++;
            }
            Console.WriteLine("sum from i to " + num + " =" + sum);
           // Console.WriteLine(" enter the number");
           // int num = int.Parse(Console.ReadLine());
           // whileloop_sammaition(num);
        }
        static public void whileloop_factorial(int m)
        {
            int fact = 1;
            int i = 1;
            while( i<= m)
            {
                fact = fact * i;
                i++;
            }
            Console.WriteLine(m + " = " + fact);
           // Console.WriteLine("enter the number");
           // int m = int.Parse(Console.ReadLine());
           // whileloop_factorial(m);
        }
        static public void whileloop_prime_or_not_prime(int m)
        {
            int flag = 0;
            int i = 2;
            while (i <= m /2)
            {
                if (m % i == 0)
                {
                    flag = 1;
                }
                i++;

            }if (flag == 0)
            {
                Console.WriteLine(m + " is prime");
            }
            else
            {
                Console.WriteLine(m + " is not prime ");
            }
           // Console.WriteLine("enter the number");
           // int m = int.Parse(Console.ReadLine());
           // whileloop_prime_or_not_prime(m);

        }
        static public void whileloop_range_of_prime_and_composit_number(int num,int max)
        {
            while(num <= max)
            {
                int i = 2;
                int flag = 0;
                while (i <= num/2)
                {
                    if (num % i == 0)
                    {
                        flag = 1;
                    }
                    i++;
                }if (flag==0)
                {
                    Console.WriteLine(num + " is prime");
                }
                else
                {
                    Console.WriteLine(num + " is composit");
                     flag = 1;
                }
                num++;

            }
           // Console.WriteLine("enter the number");
           // int num = int.Parse(Console.ReadLine());
          //  Console.WriteLine(" enter the maximum number");
         //   int max = int.Parse(Console.ReadLine());
          //  whileloop_range_of_prime_and_composit_number(num, max);

        }

            //DOWHILE QUESTIONS?
        static public void dowhile_evenodd(int num , int max)
        {
            do
            {

                if (num % 2 == 0)

                {
                    Console.WriteLine(num + " is even");
                }
                else
                {
                    Console.WriteLine(num + " is odd");
                }
                num++;
            } while (num <= max);
          /*  Console.WriteLine("enter the number");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine("enter the maximum number");
            int max = int.Parse(Console.ReadLine());
            dowhile_evenodd(num, max);
          */
        }
        static public void dowhile_fibonachi(int w)
        {
            int a = 0; int b = 1;
            int i = 1;
            do
            {
                Console.WriteLine(a);
                int next = a + b;
                a=b; b=next;
                i++;
            }while (i <= w);

           /* Console.WriteLine("enter the number");
            int w = int.Parse(Console.ReadLine());
            dowhile_fibonachi(w);
           */
        }
        static public void dowhile_table(int num)
        {
            int i = 1;
            do
            {
               
                Console.WriteLine(num + " x " + i +  " = " +  num * i);
                i++;
            } while (i <= 10);
          /*  Console.WriteLine(" enter the number");
            int num = int.Parse(Console.ReadLine());
            dowhile_table(num);
          */
        }
        static public void dowhile_sammaition(int num)
        {
            int sum = 0;
            int i = 1;
            do
            {
                sum = sum + i;
                
                i++;
            }while(i<=num);
            Console.WriteLine("sum from 1 to " + num + " = " + sum);
          //  Console.WriteLine(" enter the number");
           // int num = int.Parse(Console.ReadLine());
          //  dowhile_sammaition(num);
        }
        static public void dowhile_factorial(int num)
        {
            int fact = 1;
            int i = 1;
            do
            {
                fact = fact * i;
                i++;
            }while ( i<=num);
            Console.WriteLine(num + " = " + fact);
           // Console.WriteLine(" enter the number");
           // int num = int.Parse(Console.ReadLine());
          //  dowhile_factorial(num);

        }
        static public void dowhile_prime_or_not_prime(int num)
        {
            int flag = 0;
            int i = 2;
            do
            {
                if (num % i == 0)
                {
                    flag = 1;

                }
                i++;
                
            } while (i <= num / 2);
               if (flag == 0)
               {
                Console.WriteLine(num + " is prime");
               }
               else
               {
                Console.WriteLine(num + " is not prime ");

               }
           // Console.WriteLine(" enter the number ");
           // int num = int.Parse(Console.ReadLine());
          ///  dowhile_prime_or_not_prime(num);

        }
        static public void dowhile_range_of_prime_and_composit_numbers(int num , int max)
        {
            int flag = 0;
            do
            {
                int i = 2; 
                do
                {
                    if(num % i == 0)
                    {
                        flag = 1;
                    }
                    i++;
                }while( i < num );
                if (flag == 0)
                {

                    Console.WriteLine(num + "= is prime");
                }
                else
                {
                    Console.WriteLine(num + "= is composit");
                    flag = 0;
                }
                num++;
            }while(num<= max);
           /* Console.WriteLine("  enter the number ");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine(" enter the maximum number");
            int max = int.Parse(Console.ReadLine());
            dowhile_range_of_prime_and_composit_numbers(num, max);
           */
        }

















    }
}

namespace c_dav3
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //            დავალება 1:
            //Login სისტემა: პროგრამაში გვაქვს
            //username: admin
            //password: 1234
            //მომხმარებელს შემოჰყავს ორივე მნიშვნელობა
            // თუ სწორია კონსოლში გამოიტანე:
            //Welcome!
            // თუ არა:
            //Access denied
            //________________________________________
            // დავალება 2:
            //Calculator(switch-ით)
            //მომხმარებელი შეიყვანს:
            //•	რიცხვი 1
            //•	ოპერატორი(+-* /)
            //•	რიცხვი 2
            //კონსოლში გამოიტანე არითმეტიკული ოპერაციის შედეგი. (შემოყვანილი ოპერატორის შესაბამისად)
            //________________________________________
            // დავალება 3 :
            //მომხმარებელს შეაყვანინე ასაკი:
            //            დაადგინე და კონსოლში გამოიტანე:
            //•	ბავშვი(0–12)
            //•	თინეიჯერი(13–19)
            //•	ზრდასრული(20–64)
            //•	პენსიონერი(65 +)



            //დავ 1

            /*   Console.WriteLine("Enter username");
               Console.WriteLine("Enter password");

               string username = Console.ReadLine();

               string password = Console.ReadLine();

               if (username == "admin" && password == "1234")
               {
                   Console.WriteLine("Welcome!");
               }
               else
               {
                   Console.WriteLine("Access denied");
               }

               */


            // დავ 2

/*
            Console.WriteLine("Enter number 1");
            Console.WriteLine("Enter operator(+-* /)");
            Console.WriteLine("Enter number 2");


            
            int num1 = int.Parse(Console.ReadLine());
            string oper = Console.ReadLine();
            int num2 = int.Parse(Console.ReadLine());

            switch (oper)
            {
                case "+":
                    Console.WriteLine(num1 + num2);
                    break;
                case "-":
                    Console.WriteLine(num1 - num2);
                    break;
                case "*":
                    Console.WriteLine(num1 * num2);
                    break;
                case "/": Console.WriteLine(num1 / num2);
                    break;
                default:
                    Console.WriteLine("Invalid operator");
                    break;

            }

*/



            //დავ3

            Console.WriteLine("Enter your age");

            string ageStr = (Console.ReadLine());

            byte age;
            bool isValid = byte.TryParse(ageStr, out age);

            if (age <=12 && isValid == true)
            {
                Console.WriteLine("Child");
            }
            else if (age >= 13 && age <= 19 && isValid == true)
            {
                Console.WriteLine("Teenager");
            }
            else if (age >= 20 && age <= 64 && isValid == true)
            {
                Console.WriteLine("Adult" );
            }
            else if (age >= 65 && isValid == true)
            {
                Console.WriteLine("Pensioner" );
            }
            else
            {
                Console.WriteLine("Invalid age");
            }






        }
    }
}

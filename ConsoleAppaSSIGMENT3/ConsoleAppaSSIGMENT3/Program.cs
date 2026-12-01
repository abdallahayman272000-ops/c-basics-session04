
namespace ConsoleAppaSSIGMENT3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1
            double[] price = { 25.5, 40.0, 33.75 };
            Console.WriteLine(price[1]);//هيطبع 40 علشان في ال  Array start with index [0]

            //Q2
            int[,] shelfCopies =
            {
                {3,5 },
                {1,4 }
            };
            Console.WriteLine(shelfCopies[1, 0]);// الصف الثاني العمود الاول=1

            //Q3
            print();

            //Q4

            string name = "the lord of the rings";
            printBookTittle(name);

            //Q5
            int pages = 400;
            AddBonusPages(pages);//450   لان arrgument=400 وزودت عليه 50 
            Console.WriteLine(pages);//400 علشان انا بعت value type 

            //Q6
            double[] Price = { 25.5, 40.0 };
            ApplyDiscount(Price);
            Console.WriteLine(Price[0]);//20.5  علشان انا بعت refrecnce type فلما اغير عليه اغير علي الاصلي علشان الاتين ليهم نفس ال refrence

            //Q7
            AddBonusPagesByrefrence(ref pages);
            Console.WriteLine(pages);//450 علشان انا بعت  value type by using refrence

            //Q8
            Console.WriteLine("first price Array");
            replacArray(ref price);
            Console.WriteLine(price.Length);//3
            Console.WriteLine("Seconde price Array");
            replacArray(ref Price);
            Console.WriteLine(Price.Length);//3
                                            //الناتج متغيرش في ال firstArray علشان العدد كان 3
                                            //الناتج اتعير في ال SecondeArray  علشان انا عملت reAssign wuth ref


            //Q9
            bool found= TryGetPrice("Clean Code", out double prices);
            if(found)
            {
                Console.WriteLine(prices);
            }

            //Q10
            string titles = "GOT";
            int pagess = 800;
            PrintBookInfo(titles);//300 take default value
            PrintBookInfo(titles ,pagess);//800 take specific value

            //Q11

            PrintBookInfo(title: titles, pages = pagess);

            //Q12
            string ti1 = "Got";
            string ti2 = "House of the dragouns";
            string ti3 = "the hobbite";
            PrintAllTitles(ti1, ti2, ti3);

        }
        static void print()
        {
            Console.WriteLine("Welcome to the Library!");
        }


        static void printBookTittle(string bookName)
        {
            Console.WriteLine("Book title: " + bookName);
        }


        static void AddBonusPages(int pages)
        {
            pages += 50;
            Console.WriteLine(pages);
        }


        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
            Console.WriteLine(prices[0]);
        }



        static void AddBonusPagesByrefrence(ref int pages)
        {
            pages += 50;
            Console.WriteLine(pages);
        }



        static void replacArray(ref double[] prices)
        {
            prices =new double[] {10.0,12.5,15.0 };
            Console.WriteLine(prices);
        }



        static bool TryGetPrice(string title, out double price)
        {
            if(title=="Clean Code")
            {
                price = 25.5;
                return true;
            }
            else
            {
                price = 0;
                return false;
            }
        }



        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("the book name is " + title + "and the number of pages are" + pages);
        }


        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }


    }
}

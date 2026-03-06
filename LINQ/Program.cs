using System.Collections.Concurrent;
using System.ComponentModel;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("LINQ töö");
            Console.WriteLine("1. Filtreerimine (Where)");
            Console.WriteLine("2. Linn ja klient");
            Console.WriteLine("3. Väljasta ainult tootede nimed");
            Console.WriteLine("4. Jäta kolm esimest vahele");
            Console.WriteLine("5. Toode väiksem kui 100€");
            Console.WriteLine("6. Elektroonika kategooriast toode");
            Console.WriteLine("7. Keskmine hind, kallim toode ja mitu toodet kategoorias: Sport");
            Console.WriteLine("8. Kas on toodet 500€ või rohkem?");

            Console.WriteLine("Tee valik numbriga");
            int otsus = int.Parse(Console.ReadLine());

            switch (otsus)
            {
                case 1:
                    FilterLINQ();
                    break;
                case 2:
                    SortLinq();
                    break;
                case 3:
                    SelectLinq();
                    break;
                case 4:
                    SkipLinq();
                    break;
                case 5:
                    TakeWhileLINQ();
                    break;
                case 6:
                    FirstOrDefaultLINQ();
                    break;
                case 7:
                    StatisticsLINQ();
                    break;
                case 8:
                    TingimuslikKontrollLINQ();
                    break;
                default:
                    Console.WriteLine("Vale valik");
                    break;
            }
        }
        public static void FilterLINQ()
        {
            var ProductsOver50 = ProductData.Products
                .Where(x => x.Price >= 50);

            //Where-iga saab leida tooteid üle 50 euro

            foreach (var Product in ProductsOver50)
            {
                //See näitab kõike tooteid mis on üle 50 euro
                Console.WriteLine(Product.Name + " " + Product.Price);
            }
        }
        public static void SortLinq()
        {
            var SortbyCitythenClient = ClientData.clients
                .OrderBy(x => x.City)
                .ThenBy(x => x.Name);

            //OrderBy ja ThenBy sorteerivad kliendid linna ja siis nime järgi
            
            Console.WriteLine("Kliendi sorteerimine linna järgi ja see järel nime järgi");
            foreach (var Client in SortbyCitythenClient)
            {
                Console.WriteLine(Client.City + ", " + Client.Name);
            }
        }
        public static void SelectLinq()
        {
            var ProductNameOnly = ProductData.Products
                .Select(x => x.Name);

            //Selles ainult võtab välja toote nimed,
            //jättes välja teised mis ei olnud Select-is

            Console.WriteLine("Väljastab ainult toote nimed");
            foreach (var Product in ProductNameOnly)
            {
                Console.WriteLine(Product);
            }
        }
        public static void SkipLinq()
        {
            var SkipFirstThree = ProductData.Products
                .SkipWhile(x => x.Id < 4);

            //SkipWhile jätab vahele asjad kuni see on suurem või väiksem
            //selle sama väärtusega

            Console.WriteLine("Jätab vahele esimest kolme");
            foreach (var Product in SkipFirstThree)
            {
                Console.WriteLine(Product.Id + ". " + Product.Name);
            }
        }
        public static void TakeWhileLINQ()
        {
            //võta hinnalt järjestatud toodetest seni, kuni hind on alla 100€
            //ja see lõpetab kuni toode on alla 100€
            var Lessthan100 = ProductData.Products
                .TakeWhile(x => x.Price > 100);

            foreach (var Product in Lessthan100)
            {
                Console.WriteLine(Product.Name + " " + Product.Price);
            }
        }
        public static void FirstOrDefaultLINQ()
        {
            //FirstOrDefault
            //esimene toode kategooriast "elektroonika"

            var ProductCategory = ProductData.Products
                .FirstOrDefault(x => x.Category == "Electronics");
            //FirstOrDefault saab leida asju spetsiifilise kategooriaga või nimega

            Console.WriteLine(ProductCategory.Name);
        }
        public static void StatisticsLINQ()
        {                     
            //Arvuta toodete keskmine hind
            //Arvutab kõike tooted ja leiab keskmise
            var ProductAverage = ProductData.Products
                .Average(x => x.Price);
            Console.WriteLine("Keskmise toote hind");
            Console.WriteLine(ProductAverage);

            //Leia kõige kallim toode
            //See leiab kõige kallima hinna ja mitte koos toote nimega
            var HighestPrice = ProductData.Products
                .Max(x => x.Price);
            Console.WriteLine("Kallim toote hind: " + HighestPrice);

            //Loenda, mitu toodet kuulub kategooriasse (Sport)
            //Count loendab mitu toodet on selles kategoorias
            var CategoryProduct = ProductData.Products
                .Count(x => x.Category == "Sport");
            Console.WriteLine("Tooteid Spordi kategoorias on: " + CategoryProduct);
        }
        //kontrolli, kas mõni toode maksab üle 500€
        public static void TingimuslikKontrollLINQ()
        {
            //Any vaatab üle kas seal on midagi mis on üle 500€ hinnas
            var Price500orMore = ProductData.Products
                .Any(x => x.Price >= 500);
            //Console-is peab tulema tagasi vastus true või false,
            //et näha kas seal on tooteid mille hind on 500 või üle
            Console.WriteLine(Price500orMore);
        }
    }
}

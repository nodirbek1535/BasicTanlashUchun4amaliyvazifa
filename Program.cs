using System;

class Program
{
    static void Main()
    {
        // =========================
        // 1-VAZIFA: AQILLI ROBOT
        // =========================
        Console.Write("Buyruq kiriting (yur, tushun, sakra, ogiril): ");
        string buyruq = Console.ReadLine().ToLower();

        // switch expression
        string natija = buyruq switch
        {
            "yur" => "Robot yurayapti",
            "tushun" => "Robot tushunayapti",
            "sakra" => "Robot sakrayapti",
            "ogiril" => "Robot o'girilayapti",
            _ => "Noma'lum buyruq"
        };

        Console.WriteLine(natija);


        // =========================
        // 2-VAZIFA: SEHRLI DO‘KON
        // =========================
        Console.Write("\nMahsulot nomini kiriting (olma, banan, anor, gilos): ");
        string mahsulot = Console.ReadLine().ToLower();

        if (mahsulot == "olma")
        {
            Console.WriteLine("Narxi: 5000 so'm");
        }
        else if (mahsulot == "banan")
        {
            Console.WriteLine("Narxi: 8000 so'm");
        }
        else if (mahsulot == "anor")
        {
            Console.WriteLine("Narxi: 10000 so'm");
        }
        else if (mahsulot == "gilos")
        {
            Console.WriteLine("Narxi: 15000 so'm");
        }
        else
        {
            Console.WriteLine("Kechirasiz, bu mahsulot yo'q");
        }


        // =========================
        // 3-VAZIFA: TRAFIK YORITGICH
        // =========================
        string oldingiRang = "";

        for (int i = 0; i < 2; i++)
        {
            Console.Write("\nRang kiriting (qizil, sariq, yashil): ");
            string rang = Console.ReadLine().ToLower();

            // ternary operator
            string harakat = rang == "qizil" ? "To'xta!"
                             : rang == "sariq" ? "Tayyorlan!"
                             : rang == "yashil" ? "Yuring!"
                             : "Noma'lum rang!";

            // qo‘shimcha shart (&&)
            if (rang == "yashil" && oldingiRang == "yashil")
            {
                Console.WriteLine("Tez yurmayman!");
            }
            else
            {
                Console.WriteLine(harakat);
            }

            oldingiRang = rang;
        }

        Console.WriteLine("\nDastur tugadi.");
    }
}
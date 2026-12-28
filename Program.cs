
Random random = new Random();


int texmin;
int cehd  = 0;
int oyunSayi = 0;
int Qazanilan = 0;  

int yenidenOyna = 1;

while (yenidenOyna == 1)
{
   int  tutulmusEded = random.Next(1, 101);

    cehd = 0;
    oyunSayi++;

    Console.WriteLine("\n=== WELCOME ==="+Environment.NewLine+"Number Guessing Game");
    Console.WriteLine("Kompüter 1 ile 100 arasında bir eded tutdu.");
    Console.WriteLine("Hemin ededi tapmağa çalış!\n");

    bool tapildi = false;

    while (tapildi == false)
    {
        Console.Write("Texminini daxil et: ");

        texmin = Convert.ToInt32(Console.ReadLine());
        if (texmin < 1 || texmin > 100)
        {
            Console.WriteLine("Zəhmət olmasa 1 ilə 100 arasında bir eded daxil edin.");
            continue;
        }

        cehd++;

        if (texmin < tutulmusEded)
        {
            Console.WriteLine("Daha böyük eded daxil et!");
        }
        else if (texmin > tutulmusEded)
        {
            Console.WriteLine("Daha kiçik eded daxil et!");
        }
        else
        {
            Console.WriteLine("\nTEBRIKLER! DÜZGÜN TAPDIN!");
            Console.WriteLine("Cehd sayı: " + cehd);

            tapildi = true;
            Qazanilan++;
        }
    }

    Console.WriteLine("\nYENİDƏN OYNAMAQ İSTƏYİRSƏN?");
    Console.WriteLine("beli -----> 1");
    Console.WriteLine("xeyr -----> 0");

    yenidenOyna = Convert.ToInt32(Console.ReadLine());

}

Console.WriteLine("\n=== OYUN STATISTIKASI ===");

Console.WriteLine("Ümumi oyun sayı: " + oyunSayi);
Console.WriteLine("Qazanılan oyun: " + Qazanilan);
Console.WriteLine("Cehd sayı: " + cehd );

Console.WriteLine("\nOyun bitdi. Tesekkurler!");

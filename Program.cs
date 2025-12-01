using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        double bakiye = 1000;
        List<string> islemler = new List<string>();

        int secim;

        do
        {
            Console.WriteLine("\n=== ATM SİSTEMİ ===");
            Console.WriteLine("1 - Bakiye Görüntüle");
            Console.WriteLine("2 - Para Yatır");
            Console.WriteLine("3 - Para Çek");
            Console.WriteLine("4 - İşlem Geçmişi");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçimin: ");

            secim = Convert.ToInt32(Console.ReadLine());

            if (secim == 1)
            {
                Console.WriteLine($"💰 Bakiye: {bakiye} TL");
            }

            else if (secim == 2)
            {
                Console.Write("Yatırılacak tutar: ");
                double yatir = Convert.ToDouble(Console.ReadLine());

                bakiye += yatir;
                islemler.Add($"+ {yatir} TL yatırıldı");

                Console.WriteLine("✅ Para yatırıldı.");
            }

            else if (secim == 3)
            {
                Console.Write("Çekilecek tutar: ");
                double cek = Convert.ToDouble(Console.ReadLine());

                if (cek > bakiye)
                {
                    Console.WriteLine("❌ Yetersiz bakiye!");
                }
                else
                {
                    bakiye -= cek;
                    islemler.Add($"- {cek} TL çekildi");

                    Console.WriteLine("✅ Para çekildi.");
                }
            }

            else if (secim == 4)
            {
                Console.WriteLine("\n--- İşlem Geçmişi ---");

                if (islemler.Count == 0)
                {
                    Console.WriteLine("Henüz işlem yok.");
                }
                else
                {
                    for (int i = 0; i < islemler.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {islemler[i]}");
                    }
                }
            }

        } while (secim != 0);

        Console.WriteLine("ATM'den çıkış yapıldı.");
    }
}


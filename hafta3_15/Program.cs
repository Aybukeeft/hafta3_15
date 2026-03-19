using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        
        HashSet<string> kullanici = new HashSet<string>()
        {
            "Read", "Write", "Delete"
        };

        
        HashSet<string> gerekli = new HashSet<string>()
        {
            "Read", "Write"
        };

        
        if (kullanici.Contains("Delete"))
        {
            Console.WriteLine("Kullanıcıda Delete yetkisi var.");
        }
        else
        {
            Console.WriteLine("Kullanıcıda Delete yetkisi yok.");
        }

        
        Console.Write("Kaldırmak istediğiniz yetkiyi girin: ");
        string silinecek = Console.ReadLine();

        if (kullanici.Remove(silinecek))
        {
            Console.WriteLine("Yetki kaldırıldı.");
        }
        else
        {
            Console.WriteLine("Bu yetki bulunamadı.");
        }

        
        if (kullanici.SetEquals(gerekli))
        {
            Console.WriteLine("Kullanıcının yetkileri minimum yetkilerle aynı.");
        }
        else
        {
            Console.WriteLine("Yetkiler minimum set ile aynı değil.");
        }

        
        kullanici.Clear();

        
        Console.WriteLine("Tüm yetkiler temizlendi.");
        Console.WriteLine("Kalan yetki sayısı: " + kullanici.Count);
    }
}
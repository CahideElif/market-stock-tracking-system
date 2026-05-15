using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vize_Proje__5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int secim, urunSecim, stokUn=30, satilanUn, stokSut=28, satilanSut, stokBal=65, satilanBal,alinanUn,alinanBal,alinanSut;
            int stokSeker=60, stokSu=85, stokPirinc=46, alinanSeker, alinanSu, alinanPirinc, satilanSeker, satilanSu, satilanPirinc;

            while (true)
            {
                Console.WriteLine("1-Ürün satış\n2-Ürün alım\n3-Çıkış\nSeçiniz: ");
                secim=int.Parse(Console.ReadLine());
                if (secim == 1)
                {
                    Console.WriteLine("Satılan ürünü seçiniz:\n1-Un\n2-Süt\n3-Bal\n4-Şeker\n5-Su\n6-Pirinç\nSeçiniz: ");
                    urunSecim = int.Parse(Console.ReadLine());

                    if (urunSecim == 1)
                    {
                        Console.WriteLine("Kaç adet satıldı? Giriniz: ");
                        satilanUn = int.Parse(Console.ReadLine());
                        if (stokUn >= satilanUn)
                        {
                            stokUn = stokUn - satilanUn;
                            Console.WriteLine("Un ürününden {0} adet satıldı. Stokta {1} adet un kaldı.", satilanUn, stokUn);
                        }

                        else
                        {
                            Console.WriteLine("Stokta yeterli miktarda yok.");
                        }
                    }
                    else if (urunSecim == 2)
                    {
                        Console.WriteLine("Kaç adet satıldı? Giriniz: ");
                        satilanSut = int.Parse(Console.ReadLine());
                        if (stokSut >= satilanSut)
                        {
                            stokSut = stokSut - satilanSut;
                            Console.WriteLine("Süt ürününden {0} adet satıldı. Stokta {1} adet süt kaldı.", satilanSut, stokSut);
                        }

                        else
                        {
                            Console.WriteLine("Stokta yeterli miktarda yok.");
                        }
                    }
                    else if (urunSecim == 3)
                    {
                        Console.WriteLine("Kaç adet satıldı? Giriniz: ");
                        satilanBal = int.Parse(Console.ReadLine());
                        if (stokBal >= satilanBal)
                        {
                            stokBal = stokBal - satilanBal;
                            Console.WriteLine("Bal ürününden {0} adet satıldı. Stokta {1} adet bal kaldı.", satilanBal, stokBal);
                        }

                        else
                        {
                            Console.WriteLine("Stokta yeterli miktarda yok.");
                        }
                    }
                    else if (urunSecim == 4)
                    {
                        Console.WriteLine("Kaç adet satıldı? Giriniz: ");
                        satilanSeker = int.Parse(Console.ReadLine());
                        if (stokSeker >= satilanSeker)
                        {
                            stokSeker = stokSeker - satilanSeker;
                            Console.WriteLine("Şeker ürününden {0} adet satıldı. Stokta {1} adet şeker kaldı.", satilanSeker, stokSeker);
                        }

                        else
                        {
                            Console.WriteLine("Stokta yeterli miktarda yok.");
                        }
                    }
                    else if (urunSecim == 5)
                    {
                        Console.WriteLine("Kaç adet satıldı? Giriniz: ");
                        satilanSu = int.Parse(Console.ReadLine());
                        if (stokSu >= satilanSu)
                        {
                            stokSu = stokSu - satilanSu;
                            Console.WriteLine("Su ürününden {0} adet satıldı. Stokta {1} adet su kaldı.", satilanSu, stokSu);
                        }
                        else { Console.WriteLine("Stokta yeterli miktarda yok."); }
                    }
                    else if (urunSecim == 6)
                    {
                        Console.WriteLine("Kaç adet satıldı? Giriniz: ");
                        satilanPirinc = int.Parse(Console.ReadLine());
                        if (stokPirinc >= satilanPirinc)
                        {
                            stokPirinc = stokPirinc - satilanPirinc;
                            Console.WriteLine("Pirinç ürününden {0} adet satıldı. Stokta {1} adet pirinç kaldı.", satilanPirinc, stokPirinc);
                        }

                        else
                        {
                            Console.WriteLine("Stokta yeterli miktarda yok.");
                        }
                    }
                }
                else if (secim == 2)
                {
                    Console.WriteLine("Alınan ürünü seçiniz:\n1-Un\n2-Süt\n3-Bal\n4-Şeker\n5-Su\n6-Pirinç\nSeçiniz: ");
                    urunSecim = int.Parse(Console.ReadLine());
                    if (urunSecim == 1)
                    {
                        Console.WriteLine("Kaç adet un alındı? Giriniz: ");
                        alinanUn = int.Parse(Console.ReadLine());
                        stokUn += alinanUn;
                        Console.WriteLine("{0} adet un alındı. Güncel stok: {1}", alinanUn, stokUn);
                    }
                    else if (urunSecim == 2)
                    {
                        Console.WriteLine("Kaç adet süt alındı? Giriniz: ");
                        alinanSut = int.Parse(Console.ReadLine());
                        stokSut += alinanSut;
                        Console.WriteLine("{0} adet süt alındı. Güncel stok: {1}", alinanSut, stokSut);
                    }
                    else if (urunSecim == 3)
                    {
                        Console.WriteLine("Kaç adet bal alındı? Giriniz: ");
                        alinanBal = int.Parse(Console.ReadLine());
                        stokBal += alinanBal;
                        Console.WriteLine("{0} adet bal alındı. Güncel stok: {1}", alinanBal, stokBal);
                    }
                    else if (urunSecim == 4)
                    {
                        Console.WriteLine("Kaç adet şeker alındı? Giriniz: ");
                        alinanSeker = int.Parse(Console.ReadLine());
                        stokSeker += alinanSeker;
                        Console.WriteLine("{0} adet şeker alındı. Güncel stok: {1}", alinanSeker, stokSeker);
                    }
                    else if (urunSecim == 5)
                    {
                        Console.WriteLine("Kaç adet su alındı? Giriniz: ");
                        alinanSu = int.Parse(Console.ReadLine());
                        stokSu += alinanSu;
                        Console.WriteLine("{0} adet su alındı. Güncel stok: {1}", alinanSu, stokSu);
                    }
                    else if (urunSecim == 6)
                    {
                        Console.WriteLine("Kaç adet pirinç alındı? Giriniz: ");
                        alinanPirinc = int.Parse(Console.ReadLine());
                        stokPirinc += alinanPirinc;
                        Console.WriteLine("{0} adet pirinç alındı. Güncel stok: {1}", alinanPirinc, stokPirinc);
                    }
                }
                else if (secim == 3)
                {
                    Console.WriteLine("Çıkış yapılıyor.");
                    break;
                }
                else
                {
                    Console.WriteLine("Geçersiz değer girdiniz. Çıkış yapılıyor.");
                    break;
                }


            }
            Console.ReadKey();
        }
    }
}

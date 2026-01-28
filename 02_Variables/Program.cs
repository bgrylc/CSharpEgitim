using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Double_Değişkenler
            //double number;
            //number = 4.85;
            //Console.WriteLine(number);

            //double applePrice, orangePrice, strawberryPrice, potatoPrice, tomatoPrice;

            //applePrice = 14.85;
            //orangePrice = 20.95;
            //strawberryPrice = 45;
            //potatoPrice =9.74;
            //tomatoPrice =6.88;

            //Console.WriteLine("***** Manav Fiyatları *****");
            //Console.WriteLine();

            //Console.WriteLine("Elma Birim Fiyatı: " + applePrice + " TL");
            //Console.WriteLine("Portakal Birim Fiyatı: " + orangePrice + " TL");
            //Console.WriteLine("Çilek Birim Fiyatı: " + strawberryPrice + " TL");
            //Console.WriteLine("Patates Birim Fiyatı: " + potatoPrice + " TL");
            //Console.WriteLine("Domates Birim Fiyatı: " + tomatoPrice + " TL");

            //double appleGram, orangeGram, strawberryGram, potatoGram, tomatoGram;
            //appleGram = 1.245;
            //orangeGram = 2.650;
            //strawberryGram = 0.750;
            //potatoGram = 4.859;
            //tomatoGram = 3.745;

            //double appleTotalPrice= applePrice * appleGram;
            //double orangeTotalPrice= orangePrice * orangeGram;
            //double strawberryTotalPrice= strawberryPrice * strawberryGram;
            //double potatoTotalPrice= potatoPrice * potatoGram;
            //double tomatoTotalPrice = tomatoPrice * tomatoGram;
            //double totalPrice = appleTotalPrice + orangeTotalPrice + strawberryTotalPrice + potatoTotalPrice + tomatoTotalPrice;
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine("Alınan Ürün: Elma - Birim Fiyat: " + applePrice + " - Gramaj: " + appleGram + " - Toplam Tutar:" + appleTotalPrice + " TL");
            //Console.WriteLine("Alınan Ürün: Portakal - Birim Fiyat: " + orangePrice + " - Gramaj: " + orangeGram + " - Toplam Tutar:" + orangeTotalPrice + " TL");
            //Console.WriteLine("Alınan Ürün: Çilek - Birim Fiyat: " + strawberryPrice + " - Gramaj: " + strawberryGram + " - Toplam Tutar:" + strawberryTotalPrice + " TL");
            //Console.WriteLine("Alınan Ürün: Patates - Birim Fiyat: " + potatoPrice + " - Gramaj: " + potatoGram + " - Toplam Tutar:" + potatoTotalPrice + " TL");
            //Console.WriteLine("Alınan Ürün: Domates - Birim Fiyat: " + tomatoPrice + " - Gramaj: " + tomatoGram + " - Toplam Tutar:" + tomatoTotalPrice + " TL");
            //Console.WriteLine();
            //Console.WriteLine("Toplam Ödemeniz Gereken Tutar: " + totalPrice + " TL' dir");

            #endregion

            #region Char_Değişkenler

            //char symbol;
            //symbol= 'a'; //stringden farkı tek tırnak olması
            //Console.WriteLine(symbol);


            #endregion

            #region Klavyeden_Veri_Girişi_String_Karakterler

            //Console.WriteLine("***** CSharp Hava Yolları Yolcu Bilgisi *****");
            //Console.WriteLine();
            //string passangerName, passangerSurname, passengerDistrict, passengerCity, passengerAge, passengerIdintityNumber;
            //Console.Write("Yolcu Adı: ");
            //passangerName = Console.ReadLine();
            //Console.Write("Yolcu SoyAdı: ");
            //passangerSurname = Console.ReadLine();
            //Console.Write("İlçe Bilgisi: ");
            //passengerDistrict = Console.ReadLine();
            //Console.Write("Şehir Bilgisi: ");
            //passengerCity = Console.ReadLine();
            //Console.Write("Yolcu Yaşı: ");
            //passengerAge = Console.ReadLine();
            //Console.Write("Tc Kimlik Numarası: ");
            //passengerIdintityNumber = Console.ReadLine();
            //Console.WriteLine("---------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("Yolcu Tc Kimlik Numarası: " + passengerIdintityNumber + " ,Ad-Soyad:) " + passangerName + "  " + passangerSurname + " , " + passengerDistrict + "/" + passengerCity + " , " + passengerAge);

            #endregion

            #region Klavyeden_Tamsayı_Girişleri ve Dönüşümler

            //int shoePrice, computerPrice, chairPrice, tvPrice;

            //shoePrice = 1000;
            //computerPrice = 20000;
            //chairPrice = 5000;
            //tvPrice = 12000;

            //int shoeCount, computerCount, chairCount, tvCount;

            //Console.Write("Lütfen Aldığınız Ayakkabı Sayısını Giriniz: ");
            //shoeCount = int.Parse(Console.ReadLine());
            //Console.Write("Lütfen Aldığınız PC Sayısını Giriniz: ");
            //computerCount = int.Parse(Console.ReadLine());
            //Console.Write("Lütfen Aldığınız Sandalye Sayısını Giriniz: ");
            //chairCount = int.Parse(Console.ReadLine());
            //Console.Write("Lütfen Aldığınız TV Sayısını Giriniz: ");
            //tvCount = int.Parse(Console.ReadLine());

            //int totalPrice;
            //totalPrice = shoePrice*shoeCount + computerPrice*computerCount + chairPrice*chairCount + tvPrice*tvCount;
            //Console.WriteLine();
            //Console.Write("Toplam Ödemeniz Gereken Tutar: " + totalPrice + " TL'dir");

            #endregion

            #region Klavyeden_Ondalıklı_Sayı_İşlemleri
            //double exam1, exam2, exam3, result;

            //Console.Write("Lütfen 1. Sınav Sonucunu Giriniz: ");
            //exam1 = double.Parse(Console.ReadLine());
            //Console.Write("Lütfen 2. Sınav Sonucunu Giriniz: ");
            //exam2 = double.Parse(Console.ReadLine());
            //Console.Write("Lütfen 3. Sınav Sonucunu Giriniz: ");
            //exam3 = double.Parse(Console.ReadLine());
            //result = (exam1 + exam2 + exam3) / 3;
            //Console.WriteLine();
            //Console.WriteLine("Sınav Ortalamanız: " + result);

            #endregion

            #region Klavyeden_Karakter_Girişleri

            //char gender;
            //Console.Write("Lütfen Cinsiyetinizi Giriniz: ");
            //gender = char.Parse(Console.ReadLine());
            //Console.Write("Seçiminiz: "+ gender);        

            #endregion

            Console.Read();





        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Veri_Organizasyonu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //byte num1 = 8;     //_ _ _ _ _ _ _ _    ->  8 bitten oluşur, 0 veya 1 değerini alabilir. son bit işaret bitidir. 0 ise pozitif, 1 ise negatif sayıdır. 2'nin üslerinin toplamı ile ifade edilir. 
            //sbyte num2 = -8;   //sbyte işaretli byte

            //Console.WriteLine("Byte  min, max: {0}, {1}", byte.MinValue, byte.MaxValue);        // 1 1 1 1 1 1 1 1 -> 2^7 + 2^6 + 2^5 + 2^4 + 2^3 + 2^2 + 2^1 + 2^0 = 255
            //Console.WriteLine("SByte min, max: {0}, {1}", sbyte.MinValue, sbyte.MaxValue);     // işaretli byte, 1 1 1 1 1 1 1 1 -> -2^7 + 2^6 + 2^5 + 2^4 + 2^3 + 2^2 + 2^1 + 2^0 = -128,min
            //                                                                                   // 0 1 1 1 1 1 1 1 -> 2^6 + 2^5 + 2^4 + 2^3 + 2^2 + 2^1 + 2^0 = 127,max



            //var numbers = new String[]
            //{
            //    "00000000", //0
            //    "00000001", //1
            //    "00000010", //2
            //    "00000011", //3
            //    "00000011", //3
            //    "00010011", //19 = 1+2+16
            //    "10000000", //128 = 128  Byte | -128 Sbyte
            //    "10000001", //128+1=129  Byte | -128+1=-127 Sbyte
            //    "10001111", //128+15=143  Byte | -128+15=-113 Sbyte
            //    "11111111", //255  Byte | -1 Sbyte
            //};

            //foreach (var item in numbers)
            //{
            //    byte number = Convert.ToByte(item, 2);     // 2 tabanında verilen string ifadeyi byte tipine dönüştürür.
            //    Console.WriteLine(number);
            //}

            //foreach (var item in numbers)
            //{
            //    sbyte signedNumber = Convert.ToSByte(item, 2);     // 2 tabanında verilen string ifadeyi sbyte tipine dönüştürür.
            //    Console.WriteLine(signedNumber);
            //}



            //Console.WriteLine("{0} - {1}", UInt16.MinValue, UInt16.MaxValue);
            //Console.WriteLine("{0} - {1}", Int16.MinValue, Int16.MaxValue);


            Console.ReadKey();

        }
    }
}

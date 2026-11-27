

namespace TemperatueAlert
{
    delegate void TemperatureAlert(int temp);

    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1.
            //TemperatureAlert adli bir delegate yazin.Bu delegate bir int temp arqumenti qebul etsin ve void qaytarsin.
            //TooCold - eger temp < 10 olsa, "chox soyuqdur
            //Normal - eger temp 10 - 25 arasi olarsa "temp normaldir"
            //TooHot - eger temp > 25 olarsa, "istidir"
            //Main()methodunda istifadechiden temperatur deyeri al.
            //Delegate - e bu 3 methodu qosh ve daxil edilen tempe gore uygun mesaji ekrana chixart.

            void TooCold(int temp)
            {
                if (temp < 10) Console.WriteLine("Çox soyuqdur");
            }

            void Normal(int temp)
            {
                if (temp >= 10 && temp <= 25) Console.WriteLine("Temp normaldir");
            }

            void TooHot(int temp)
            {
                if (temp > 25) Console.WriteLine("İstidir");
            }

            Console.WriteLine("Zehmet olmasa temperaturu daxil edin:");
            int temp = int.Parse(Console.ReadLine()!);

            TemperatureAlert alert = TooCold;
            alert += Normal;
            alert += TooHot;

            alert(temp);



        }
    }




}
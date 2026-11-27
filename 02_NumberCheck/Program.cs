

namespace TemperatureCheck;

delegate void NumberCheck(int number);

internal class Program
{
    static void Main(string[] args)
    {
        //Task 2.
        //NumberCheck adlı bir delegate yazın.Bu delegate bir int number arqumenti qəbul etsin və void qaytarsın.
        //3 metod yaradın:
        //IsNegative – əgər number< 0 olarsa "Menfi ədəd daxil etdiniz" yazsın.
        //IsZero – əgər number == 0 olarsa "Sıfır daxil etdiniz" yazsın.
        //IsPositive – əgər number > 0 olarsa "Müsbət ədəd daxil etdiniz" yazsın.
        //Main() metodunda istifadəçidən bir ədəd alın.
        //Delegate - ə bu 3 metodu qoşun və daxil edilən ədədə görə uyğun mesajı ekrana çıxarın

        void IsNegative(int number) { if (number < 0) { Console.WriteLine("Menfi eded daxil etdiniz"); } }

        void IsZero(int number) { if (number == 0) Console.WriteLine("sifir daxil etdiniz"); }

        void IsPositive(int number) { if(number>0) Console.WriteLine("Musbet eded daxil etdiniz"); }

        Console.WriteLine("Ededi daxil edin:");
        int number = int.Parse(Console.ReadLine()!);

        NumberCheck numberCheck = IsNegative;
        numberCheck += IsZero;
        numberCheck += IsPositive;
        numberCheck(number);






        Console.ReadLine();




    }
}
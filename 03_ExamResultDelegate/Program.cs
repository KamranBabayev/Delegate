
namespace ExamResult;

delegate void ExamResult(int score);
internal class Program
{
    static void Main(string[] args)
    {

        //Task 3.
        //ExamResult adlı bir delegate yaradın.Bu delegate int score arqumenti qəbul etsin və void qaytarsın.
        //3 metod yaradın:
        //Fail – əgər score  51 - den kichik olarsa "İmtahandan keçmədiniz" yazsın.
        //Average – əgər score 51 - 80 aralığındadırsa "Orta nəticə" yazsın.
        //Excellent – əgər score 80 - den yuxari olarsa "Əla nəticə!" yazsın.
        //Main() metodunda istifadəçidən bal alın və uyğun metodu işə salın.

        static void Fail(int score)
        {
            if (score < 51) Console.WriteLine("Imtahandan kecmediniz");

        }

        static void Average(int score)
        {
            if (score >= 51 && score <= 80) Console.WriteLine("orta netice");
        }

        static void Excellent(int score)
        {
            if (score > 80) Console.WriteLine("Ela netice!");
        }



        Console.WriteLine("Zehmet olmasa ededi daxil edin:");
        int exam = int.Parse(Console.ReadLine()!);
        ExamResult examResult = Fail;
        examResult += Average;
        examResult += Excellent;
        examResult(exam);



    }
}
namespace WordCheck;

delegate void WordCheck(string word);
internal class Program
{
    static void Main(string[] args)
    {
        //Task 4.
        //WordCheck adlı bir delegate yaradın.Bu delegate bir string word arqumenti qəbul etsin və void qaytarsın.
        //3 metod yaradın:
        //IsLongWord – əgər word-un uzunlugu  7 - den boyuk olarsa, "Söz çox uzundur" yazsın.
        //IsShortWord – əgər word-un uzunlugu   3 ve 3 - den kichik olarsa, "Söz çox qısadır" yazsın.
        //IsNormalWord – əks halda "Söz normal uzunluqdadır" yazsın.
        //Main() metodunda istifadəçidən bir söz alın və uyğun nəticəni ekrana çıxarın.

        WordCheck IsLongWord = word =>
        {
            if (word.Length > 7) Console.WriteLine("Soz cox uzundur");

        };

        WordCheck IsShortWord = word =>
        {
            if (word.Length <= 3) Console.WriteLine("Soz cox qisadir");
        };

        WordCheck IsNormal = word =>
        {
            if (word.Length > 3&&word.Length<7) Console.WriteLine("Soz normal uzunluqdadir");
        };

        Console.WriteLine("Zehmet olmasa sozu daxil edin:");
        string word = Console.ReadLine()!;

        WordCheck wordCheck = IsLongWord;
        wordCheck += IsShortWord;
        wordCheck += IsNormal;
        wordCheck(word);



    }
}
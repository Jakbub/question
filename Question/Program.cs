int points = 0;
Console.WriteLine("Jakbub's question sport :D");
Thread.Sleep(3000);
Console.Clear();

Console.WriteLine("1: When is Nixon's brithday?");
Thread.Sleep(2000);
Console.WriteLine("a) 19 April   b) 17 September   c) 27 January");
string answer1 = Console.ReadLine();
answer1 = answer1 .ToLower();

if (answer1 == "a")
{
    points++;
    Console.WriteLine("correct pojk");
}
else
{
    points--;
    Console.WriteLine("WRONG");
}
Thread.Sleep(1500);
Console.Clear();


Console.WriteLine("Next question");
Thread.Sleep(1000);
Console.Clear();
Thread.Sleep(500);
Console.WriteLine("Which city in Sweden is the best?");
Thread.Sleep(3000);
Console.WriteLine("a) Stockholm   b) Märsta   c) Kallhäll");
string answer2 = Console.ReadLine();
answer2 = answer2.ToLower();

if (answer2 == "b")
{
    points++;
    Console.WriteLine("correct hohoho");
}
else
{
    points--;
    Console.WriteLine("wrong :(");
}
Thread.Sleep(1500);
Console.Clear();


Console.WriteLine("ok, last question");
Thread.Sleep(1000);
Console.Clear();
Thread.Sleep(500);
Console.WriteLine("Hur stavar man Jakub?");
Thread.Sleep(3000);
Console.WriteLine("a) Jakub   b) Aaron   c) Ulf");
string answer3 = Console.ReadLine();
answer1 = answer3.ToLower();
if (answer3 == "a")
{
    points++;
    Console.WriteLine("correct woohoo");
}
else
{
    points--;
    Console.WriteLine("wrong :d");
}
Thread.Sleep(1500);
Console.Clear();
Thread.Sleep(500);

Console.WriteLine($"Du fick {points} poäng :D");
if (points == 0)
{
    Console.WriteLine(" hur dum kan man vara");
}
else if (points < 3)
{
    Console.WriteLine("helt okej faktiskt, men inte max poäng");
}
else
{
    Console.WriteLine("Nu snackar vi, alla rätt :D");
}
Console.ReadLine();
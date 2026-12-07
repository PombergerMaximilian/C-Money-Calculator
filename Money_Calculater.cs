ulong money = 0;
bool doBool = false;
decimal input = 0;
do{
Console.WriteLine("Please enter the amount you want to convert to cash!");
if (decimal.TryParse(Console.ReadLine(), out input)) {
    doBool = true;
    try
        {
            decimal rounded = Math.Round(input, 2);
            if (input != rounded)
            {
                Console.WriteLine("Error: Only numbers with two decimal places are allowed!");
                doBool = false;
            }
            else
            {
                input *= 100;
                money = Convert.ToUInt64(input);
            }
            
        }
    catch (OverflowException)
        {
            Console.WriteLine("Error: This was a to high number!");
            doBool = false;
        }
}
else doBool = false;
}while(doBool == false);
ulong fivehundred = money/50000;
money %= 50000;
ulong twohundred = money/20000;
money %= 20000;
ulong hundred = money/10000;
money %= 10000;
ulong fifty = money/5000;
money %= 5000;
ulong twenty = money/2000;
money %= 2000;
ulong ten = money/1000;
money %= 1000;
ulong five = money/500;
money %= 500;
ulong two = money/200;
money %= 200;
ulong one = money/100;
money %= 100;
ulong fiftyCent = money/50;
money %= 50;
ulong twentyCent= money/20;
money %= 20;
ulong tenCent = money/10;
money %= 10;
ulong fiveCent = money/5;
money %= 5;
ulong twoCent = money/2;
money %= 2;
Console.WriteLine($"{fivehundred} 500€"); 
Console.WriteLine($"{twohundred} 200€"); 
Console.WriteLine($"{hundred} 100€"); 
Console.WriteLine($"{fifty}  50 €"); 
Console.WriteLine($"{twenty}  20 €");
Console.WriteLine($"{ten}  10 €");
Console.WriteLine($"{five}   5 €");
Console.WriteLine($"{two}   2 €"); 
Console.WriteLine($"{one}   1 €");
Console.WriteLine($"{fiftyCent}  50 ¢");
Console.WriteLine($"{twentyCent} 20 ¢");
Console.WriteLine($"{tenCent}  10 ¢");
Console.WriteLine($"{fiveCent}   5 ¢");
Console.WriteLine($"{twoCent}   2 ¢");
Console.WriteLine($"{money}   1 ¢");
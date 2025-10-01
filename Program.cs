//User insert # and covert to int
int four = 0;
int hundred = 0;
int fourhundred = 0;
int math = 4;
Console.WriteLine("Enter a number: ");
int num = Convert.ToInt32(Console.ReadLine());
//divide # by 4 if possible then move on if not End
four = num % math;
if (four == 0)
{
    math = 100;
    //divide # by 100 if possible then move on if not End
    hundred = num % math;
}
if (hundred == 0)
{
    math = 400;
    //divide # by 400 if possible then it is a leap year if not End
    fourhundred = num % math;

}
if (fourhundred == 0)
{
    Console.WriteLine("It is a Leap Year");
}
else
{
    Console.WriteLine("Not a leap year");
}





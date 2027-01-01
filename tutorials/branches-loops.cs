//ExploreIf();

ExploreLoops();

void ExploreLoops()
{
    /*
    int counter = 0;
    while(counter < 5)
    {
        Console.WriteLine($"The counter is at {counter}.");
        counter++;
    }

    if(counter <10)
    {
        do
        {
          Console.WriteLine($"The counter is set to {counter}");
          counter++;

        }while (counter < 10);
    }

    for(int count = 0; count < 3; count++)
    {
        Console.WriteLine($"In the 'for' loop the counter is at {count}");
    }

    for (int row = 1; row < 8; row++)
{
    Console.WriteLine($"The row is {row}");

        for (char column = 'a'; column < 'd'; column++)
        {
          Console.WriteLine($"The column is {column}");
        }
}  */
    
    // The sum of integers 1 - 20 that are divisible by 3
    int track = 0;

    for (int count = 0; count != 20 && count < 20; count++)
    {
        int spitOut;
        
        spitOut = count % 3;

        if(spitOut == 0 && count > 0)
        {
            Console.WriteLine ($"Between 1 and 20 {count} is divisible by 3");
            track = count + track;
        }
    }
    
    Console.WriteLine($"The sum of the integers divisible by 3 between 1 and 20 is {track}");
}

void ExploreIf()
{
int a = 5;
int b = 3;
if (a + b > 10)
{
 Console.WriteLine("The answer is greather than 10");
}
    else
    {
        Console.WriteLine("The answer is not greater than 10");
    }

int c = 4;
if ((a + b + c > 10) && (a > b))
    {
        Console.WriteLine("The answer is greater than 10.");
        Console.WriteLine("And the first number is greater than the second.");
    }
    else
    {
        Console.WriteLine("The answer is not greater than 10 and the first number is not greater than the second. Both must be true.");
    }

if ((a + b + c > 10) || (a > b))
    {
        Console.WriteLine("The answer is greater than 10, or the first number is larger than the second number.");
    }
    else
    {
        Console.WriteLine("Either the answer is less than 10 or the first number is not greater than the second number.");
    }
}
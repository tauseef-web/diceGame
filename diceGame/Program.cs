Random dice = new();

int roll1 = dice.Next(1, 7);
int roll2 = dice.Next(1, 7);
int roll3 = dice.Next(1, 7);

int total = roll1 + roll2 + roll3;
Console.WriteLine($"You rolled {roll1}, {roll2}, and {roll3} for a total of {total}.");

if(roll1 ==roll2 || roll1 == roll3 || roll2 == roll3)
{
    if(roll1 == roll2 && roll1 == roll3)
    {
        Console.WriteLine("You rolled triples! +6 bonus to total!");
        total += 6;
    }
    else
        Console.WriteLine("You rolled doubles! +2 bonus to total!");
    total += 2;
}

Console.WriteLine($"Your final total is {total}.");

if(total >= 15)
    Console.WriteLine("You win a new car!");
else if(total >= 10)
    Console.WriteLine("You win a new laptop!");
else if(total == 7)
    Console.WriteLine("You win a trip for two to Hawaii!");
else
    Console.WriteLine("You win a kitten!");
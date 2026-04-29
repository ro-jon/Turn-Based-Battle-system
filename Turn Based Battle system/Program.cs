using System.Collections.Generic;

Random random = new Random();
List<Character> Character = new List<Character>()
{
    new Player() { name = "King", health = 100, damage = 6 },
    new Enemy()
    {
        name= "Snake",health = 50, damage = 6 
    }
   
};

// this is a casting
Player King = (Player)Character[0];
Enemy Snake = (Enemy)Character[1];
King.health = 100;
Snake.health = 100;
// running a while loop to check both of them are alive 
while (King.health > 0 && Snake.health > 0)
{
    Console.WriteLine("Choose 1 , 2 or 3 ");
    Console.WriteLine("1  To Attack");
    Console.WriteLine("2 To Use Potion");
    Console.WriteLine("3 To Run");
    //get a input from the player
    string? input = Console.ReadLine();

    try {
        if (input == "1")
        {

            King.Attack(Snake);
        }
        else if (input == "2")
        {
            King.usePotion();
        }
        else if (input == "3") { King.Run(); }
        else throw new Exception("Invanlid Input");
            

           

        }
        catch (Exception e){
        Console.WriteLine(e.Message +" Invail Input ");
        Console.WriteLine("turn Wasted");
    }
    if(Snake.health <= 0) break;
    int chance = random.Next(1,101);
    Snake.Attack(King);
    if(King.cooldown > 0)
    {
        King.cooldown--;
    } 

    if (chance <= 30 && King.cooldown == 0
        )
    {
        Snake.SpecialAbility(King);
        King.cooldown = 3;
        Console.WriteLine("Special ability cool down to 3");
        Console.WriteLine("Snake Used Special Ability Poision");
       

    }
    Console.WriteLine(King.cooldown + "Cooldown");
    

}
if (King.health <= 0)
{
    Console.WriteLine("Snake Won");

}
else
{
    Console.WriteLine("King Won")
        ;
}
if (King.isPoisoned)
{
    King.health -= 5;
    King.poisonTurns--;
    if(King.poisonTurns <= 0)
    {
        King.isPoisoned = false;
    }
}


class Character
{
    Random random = new Random();
    public bool CanUseSpecialAbilty = true;
    public int cooldown =
        0;

    //use int limit to limit the use of potion;
    public int Limit = 3;
    //to check special ability ispoised used or not
   public  bool isPoisoned = false;
    //to check how long the poison last
    public int poisonTurns = 3;
    public string name = "";
    public int health;
    public int damage;
    public void Attack(Character target
        )
    {

        int roll = random.Next(5, 20) ;
        target.health -= roll;
        Console.WriteLine("target health" + target.name + target.health);

    }
    public void usePotion()
    {

     
     if(Limit > 0){
        health = 100;
        Limit-=1;
        }
      else
{
    Console.WriteLine("No more potion to use ");
}



            


        //add limits to potion;


    }
    public void Run()
    {
        Console.WriteLine("You won The Enemy surrender");
    }
}
class Player : Character
{
   
}
class Enemy : Character
{
    

    public void SpecialAbility(Character target)
    {
        target.isPoisoned = true;
        target.poisonTurns = 3;
        target.CanUseSpecialAbilty=true;
        target.cooldown = cooldown;
    }

}




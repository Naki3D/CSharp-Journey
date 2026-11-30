// Console.WriteLine("a" == "a");
// Console.WriteLine("a" == "A");
// Console.WriteLine("a" == "a ");
// Console.WriteLine(1 == 2);

// string myValue = "a";
// Console.WriteLine(myValue == "a");

// string value1 = " a";
// string value2 = "A ";
// Console.WriteLine(value1.Trim().ToLower() == value2.Trim().ToLower());

/* Console.WriteLine("a" != "a");
Console.WriteLine("a" != "A");
Console.WriteLine(1 != 2);

string myValue = "a";
Console.WriteLine(myValue != "a"); */

/* Console.WriteLine(1 > 2);
Console.WriteLine(1 < 2);
Console.WriteLine(1 >= 1);
Console.WriteLine(1 <= 1); */

// string pangram = "The quick brown fox jumps over the lazy dog.";
/* Console.WriteLine(pangram.Contains("fox"));
Console.WriteLine(pangram.Contains("cow")); 

Console.WriteLine(pangram.Contains("fox") == false);
Console.WriteLine(!pangram.Contains("fox")); */

/* Console.WriteLine(!pangram.Contains("fox"));
Console.WriteLine(!pangram.Contains("cow")); */ 


/* int saleAmount = 1001;
int discount = saleAmount > 1000 ? 100 : 50;
Console.WriteLine($"Discount: {discount}");
Console.WriteLine($"Discount: {(saleAmount > 1000 ? 100 : 50)}"); */

/* Random random = new Random();
int nombre = random.Next(1,6);
Console.WriteLine($"face is {(nombre >3 ? "tails": "heads")}"); */

string permission = "Admin";
int level = 42;

if (permission.Contains("Admin")) {
    Console.WriteLine($"Welcome, {(level >= 55 ? " Super Admin user": " Admin user")}");
    return;
};

if (permission.Contains("Manager")) {
    Console.WriteLine($"{(level >= 20 ? "Contact an Admin for access" : "You do not have sufficient privileges.")}");
} else
{
    Console.WriteLine("You do not have sufficient privileges.");
}
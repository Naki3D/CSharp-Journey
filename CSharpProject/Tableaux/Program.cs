// string[] fraudulentOrderIDs = new string[3];

// fraudulentOrderIDs[0] = "A123";
// fraudulentOrderIDs[1] = "B456";
// fraudulentOrderIDs[2] = "B456";
// //fraudulentOrderIDs[3] = "D000";

// string[] fraudulentOrderIDs = ["A123","B456","B456"];

// Console.WriteLine($"First: {fraudulentOrderIDs[0]}");
// Console.WriteLine($"Second: {fraudulentOrderIDs[1]}");
// Console.WriteLine($"Third: {fraudulentOrderIDs[2]}");

// fraudulentOrderIDs[0] = "F000";
// Console.WriteLine($"Reassign First: {fraudulentOrderIDs[0]}");
// Console.WriteLine($"There are  {fraudulentOrderIDs.Length} fraudulent orders to process.");


// foreach (string n in fraudulentOrderIDs)
// {
//     Console.WriteLine(n);
// }


// //instruction foreach
// string[] names =  {"Rowena", "Robin", "Bao"};

// foreach (string name in names)
// {
//     Console.WriteLine(name);
// }

// int[] inventory = { 200, 450, 700, 175, 250};
// int sum = 0;
// int bin = 0;
// foreach (int items in inventory)
// {

//     sum += items;
//     bin++;
//     Console.WriteLine($"Bin {bin} = {items} items (Running total {sum})");
// }

// Console.WriteLine($"We have {sum} items in inventory.");

//DEFI ITERATIONS IMBRIQUEES
string[] fraudulentIDs = {"B123","C234","A345","C15","B177","G3003","C235","B179"};
foreach (string ID in fraudulentIDs)
{
    if (ID.StartsWith("B"))
    {
        Console.WriteLine($"The id {ID} starts with 'B'!");
    }
}
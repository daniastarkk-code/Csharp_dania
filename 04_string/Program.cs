string name = "Ira";
string lname = "Oliunuk";
string fullname = name + " " + lname;
Console.WriteLine($"Full name: {fullname}");

char[] letters = { 'H', 'e', 'l', 'l', 'o', '!' };
string greeting = new string(letters, 1, 3);
Console.WriteLine($"Greeing: {greeting}");

string[] words = { "Hello", "my", "dear", "friend", "!" };
for (int i = 0; i < words.Length; i++)
{
    Console.WriteLine(words[i]);
}
Console.WriteLine("\n-------------------------------");
foreach (string item in words)
{
    Console.WriteLine(item);
}
Console.WriteLine("\n--------------------------------");
string message = string.Join(" ", words);
Console.WriteLine($"Message:  {message}");

string [] splitedWords = message.Split("  ", StringSplitOptions.None);
foreach (var item in splitedWords)
{
    Console.WriteLine(item);
}

string line = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.";
string[] split_line = line.Split(" ", StringSplitOptions.None);
Console.WriteLine($"Size arr : {split_line.Length}");
foreach (var item in split_line)
{
    Console.WriteLine($"|{words}|");
}
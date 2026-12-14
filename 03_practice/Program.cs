Console.WriteLine("task 1");
string myStr = "Hello,  World!";
string myStr2 = "New";
int position = 7;
string newStr = myStr.Insert(position, myStr2);
Console.WriteLine(myStr);
Console.WriteLine("Additional word : "+ myStr2 + " at posiion 7");
Console.WriteLine(newStr);
Console.WriteLine("task 2");
Console.Write("Enter string: ");
string text = Console.ReadLine() ?? "";

bool isPalindrome = true;
int left = 0;
int right = text.Length - 1;

while (left < right)
{
    if (!char.IsLetterOrDigit(text[left]))
    {
        left++;
        continue;
    }

    if (!char.IsLetterOrDigit(text[right]))
    {
        right--;
        continue;
    }

    if (char.ToLower(text[left]) != char.ToLower(text[right]))
    {
        isPalindrome = false;
        break;
    }

    left++;
    right--;
}

if (isPalindrome && !string.IsNullOrWhiteSpace(text))
    Console.WriteLine("Palindrome");
else
    Console.WriteLine("Not palindrome");
Console.WriteLine("task 3");
string TestingString = "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since 1966, when designers at Letraset and James Mosley, the librarian at St Bride Printing Library in London, took a 1914 Cicero translation and scrambled it to make dummy text for Letraset's Body Type sheets.";
int smallLetterCount = 0;
int bigLetterCount = 0;
int count_of_symbols = TestingString.Length;
foreach (char c in TestingString)
{
    if (char.IsLower(c))
        smallLetterCount++;
    else if (char.IsUpper(c))
        bigLetterCount++;
}
Console.WriteLine( );
float pentage_of_small_letters = smallLetterCount / count_of_symbols;
float pentage_of_big_letters = bigLetterCount / count_of_symbols;
Console.WriteLine(TestingString);
Console.WriteLine($"Pentage of small letters : " + pentage_of_small_letters + " %");
Console.WriteLine($"Pentage of big letters : " + pentage_of_big_letters + " %");


//main 

#region One Demention Array
// int[]  == Array
/*
int[] arr = new int[5];
arr[0] = 0;
arr[1] = 1;
arr[2] = 2;
arr[3] = 3;
arr[4] = 4;
Console.WriteLine(arr[0]);
Console.WriteLine(arr[1]);
Console.WriteLine(arr[2]);
Console.WriteLine(arr[3]);
Console.WriteLine(arr[4]);

//---------------------    2   -------------------------------
int[] arr2 = new int[5];
//numbers --> 0      bool -->  false    reference --> null
for (int i = 0; i < arr2.Length; i++)
{
    Console.Write(arr2[i] + " ");
}
Console.WriteLine();

for (int i = 0; i < arr2.Length; i++)
{
    arr2[i] = i * 2;
    Console.Write(arr2[i] + " ");
}
Console.WriteLine();

//---------------------   3   --------------------
//int[] arr3 = new int[5] {1,2,3,4,5};
int[] arr3 = [1,2,3,4,5];
for (int i = 0; i < arr3.Length; i++)
{
    Console.Write(arr3[i] + " ");
}
Console.WriteLine();

//-------------- 4 ------------------
//int[] arr4 = new int[]{ 11, 12, 13, 14, 15, 16 };
int[] arr4 = [11, 12, 13, 14, 15, 16];

for (int i = 0; i < arr4.Length; i++)
{
    Console.Write(arr4[i] + " ");
}
Console.WriteLine();

//---------------- 5 ----------------
int[] arr5 = new int[5];
for(int i = 0;i < arr5.Length; i++)
{
    Console.Write(arr5[i] + " ");
}
Console.WriteLine();

arr5.SetValue(55, 2);
arr5.SetValue(77, 4);

foreach (int elem in arr5)
{
    //read only
    Console.Write(elem + " ");
}
Console.WriteLine();
*/
#endregion
#region Two Demention Array
/*
int[,] tableau = new int[3, 3];
Console.WriteLine($"Lenght tableau : {tableau.Length}");
for (int i = 0; i < tableau.GetLength(0); i++)//GetLength(0) - rows  3
{
    for (int j = 0; j < tableau.GetLength(1); j++)//GetLength(1) - cols  3
    {
        //tableau[i][j] = 55;
        tableau[i, j] = i * j + 1;
    }
}
for (int i = 0; i <= tableau.GetUpperBound(0); i++)//2
{
    for (int j = 0; j <= tableau.GetUpperBound(1); j++)//2
    {
        Console.Write(tableau[i,j] + " ");
    }
    Console.WriteLine();
}
Console.WriteLine();

int[,,] arr_7 = new int[3, 3, 3];
int[,,,] arr_8 = new int[3, 3, 3,3];


*/
#endregion

#region Methods Array
int[] arr = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
PrintArr("Original array : ", arr);


int[] tempArr = (int[])arr.Clone();
PrintArr("Clone array : ", tempArr);

//Array.Reverse(arr);
Array.Reverse(arr, 5, 3);
PrintArr("Reverse array : ", arr);

arr = tempArr;
PrintArr("Original array : ", arr);

int[] copy = new int[20];
arr.CopyTo(copy, 9);
PrintArr("Copy array : ", copy);

//Array.Clear(arr);
Array.Clear(arr, 5, 3);
PrintArr("Clear array : ", arr);

Array.Resize(ref arr, 30);
PrintArr("Resize array : ", arr);

Array.Sort(arr);
PrintArr("Sort array : ", arr);


Console.WriteLine($"Find 5 --> {Array.IndexOf(arr, 5)}");
Console.WriteLine($"Find 5 --> {Array.IndexOf(arr, 55)}");
Console.WriteLine($"Max element --> {arr.Max()}");
Console.WriteLine($"Min element --> {arr.Min()}");
Console.WriteLine($"Average element --> {arr.Average()}");
Console.WriteLine($"Summa element --> {arr.Sum()}");
Console.WriteLine($"Rank --> {arr.Rank}");

int[,] mass = new int[2, 2];
Console.WriteLine($"Rank --> {mass.Rank}");

PrintArr("Original arr", arr);
ModifyArr(arr, 5);
PrintArr("Modify arr", arr);


int[] arr_new = new int[] { 4, 5, 6, 7, 8, 9 };
ShowArray("Arr : ", arr_new);


ShowArray("Arr : ", new int[] { 100, 200, 300, 400 });

ShowArray("Arr : ", 100, 200, 300, 400, 50, 600, 40, 50, 60, 77);
ShowArray("Arr : ", 100, 200, 300, 400);
ShowArray("Arr : ", 100, 200);

double[] array = new double[15];

Random random = new Random();

for (int i = 0; i < array.Length; i++)
{
    //array[i] = int.Parse( Console.ReadLine()!);
    array[i] = Math.Round((random.Next(50, 100) + random.NextDouble()), 2);
    Console.Write(array[i] + " ");
}
Console.WriteLine();
#endregion



void ShowArray(string text, params int[] arr)
{
    Console.Write(text + " ");
    foreach (var elem in arr)
    {
        Console.Write(elem + " ");
    }
    Console.WriteLine();
}
void ModifyArr(int[] arr, int modifier)
{
    for (int i = 0; i < arr.Length; i++)
    {
        arr[i] *= modifier;
    }
}

void PrintArr(string text, int[] arr)
{
    Console.Write(text + " ");
    foreach (var elem in arr)
    {
        Console.Write(elem + " ");
    }
    Console.WriteLine();
}
//functions
//class
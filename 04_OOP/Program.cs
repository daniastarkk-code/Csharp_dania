

Point point = new Point(10, 15);//references type
point.Print();
Console.WriteLine(point.ToString());
point.setX(25);
Console.WriteLine(point.getX());
Console.WriteLine(point);

point.Salary = 15000;
Console.WriteLine(point.Salary);

point.setX(555);
point.X = 100;//set   int value = 100;
Console.WriteLine(point.X);

//point.Type = "3D Point";
Console.WriteLine(point.Type);
point.Print();

point.NewPrint();

Point[] points = new Point[5];
points[0] = new Point(10, 10);
for (int i = 0; i < points.Length; i++)
{
    points[i] = new Point();
    points[i].X = int.Parse(Console.ReadLine()!);
}

/*
private (default for all fields)
public
protected
internal
protected intetnal 
 */
class MyClass
{
    private int number;
    private string name;
    private const float PI = 3.14f;
    private readonly int id = 10;
    public MyClass()
    {
        id = 100;
    }
    //void setId(int id)
    //{
    //    this.id = id;
    //}

}
class DerivedClass : MyClass
{

}

partial class Point
{
    private int x;
    //Properties
    public int X//(value = newX)
    {
        get { return x; }
        set
        {
            if (value > 0)
                this.x = value;
            else
                this.x = 0;
        }
    }
    private int y;
    public int Y//(value = newY)
    {
        get { return y; }
        set
        {
            if (value > 0)
                this.y = value;
            else
                this.y = 0;
        }
    }
    //Full property + propfull + TAB
    /*private string name;
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    */
    private decimal salary;

    public decimal Salary
    {
        get { return salary; }
        set
        {
            if (value > 0)
                salary = value;
            else
                salary = 0;
        }
    }


    //Auto property  prop + TAB
    //public string Name { get; private set; }
    public string Name { get; set; }

    public string Type { get; } = "2D Point";//readonly

    static int count;
    static Point()
    {
        count = 0;
    }
    public Point() : this(0, 0) { }
    public Point(int x, int y)
    {
        X = x;//set  //setX(x);
        Y = y;//setY(y);
        count++;
    }




}

using System;

public class Rectangle
{
    private int _x;
    private int _y;
    private int _width;
    private int _height;

    public Rectangle(int x, int y, int width, int height)
    {
        _x = x;
        _y = y;

        if (width < 0 || height < 0)
        {
            throw new ArgumentException("Ширина и высота не могут быть отрицательными");
        }

        _width = width;
        _height = height;
    }

    public int X
    {
        get { return _x; }
        set { _x = value; }
    }

    public int Y
    {
        get { return _y; }
        set { _y = value; }
    }

    public int Width
    {
        get { return _width; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Ширина не может быть отрицательной");
            _width = value;
        }
    }

    public int Height
    {
        get { return _height; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Высота не может быть отрицательной");
            _height = value;
        }
    }

    public int Perimeter
    {
        get { return 2 * (_width + _height); }
    }

    public int Area
    {
        get { return _width * _height; }
    }

    public void PrintInfo()
    {
        Console.WriteLine("Прямоугольник:");
        Console.WriteLine("  Координаты: ({0}, {1})", _x, _y);
        Console.WriteLine("  Ширина: {0}, Высота: {1}", _width, _height);
        Console.WriteLine("  Периметр: {0}", Perimeter);
        Console.WriteLine("  Площадь: {0}", Area);
    }
}

class Program
{
    static void Main()
    {
        // Обычный прямоугольник
        Rectangle rect = new Rectangle(5, 10, 8, 6);
        rect.PrintInfo();

        // Пробуем создать прямоугольник с отрицательной шириной
        Console.WriteLine("\n Проверка на отрицательные значения\n");

        try
        {
            Rectangle bad = new Rectangle(0, 0, -5, 10);
            bad.PrintInfo();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }
}
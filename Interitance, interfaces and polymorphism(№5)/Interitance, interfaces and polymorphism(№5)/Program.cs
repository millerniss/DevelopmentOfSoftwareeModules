using System;
using System.Collections.Generic;

interface IAreaCalculable
{
    double CalculateArea();
}

interface IDrawable
{
    void Draw();
}

// Базовый класс фигура
abstract class Shape : IAreaCalculable
{
    public string Name;

    public Shape(string name)//консьруктор
    {
        Name = name;
    }

    public void DisplayInfo()
    {
        Console.WriteLine(" Площадь " + Name + "а: " + CalculateArea());
    }

    public abstract double CalculateArea();
}

class Circle : Shape, IDrawable
{
    public double Radius;
    public ConsoleColor Color;

    public Circle(string name, double r, ConsoleColor color) : base(name)
    {
        Radius = r;
        Color = color;
    }

    public override double CalculateArea()//override для переопределения
    {
        return 3.14 * Radius * Radius;
    }

    public void Draw()
    {
        Console.ForegroundColor = Color;//свойство, управляющее цветом выводимого текста
        int r = (int)Radius;

        for (int y = -r; y <= r; y++)//перебор y от -r до r
        {
            for (int x = -r; x <= r; x++)//перебор x от -r до r
            {
                if (x * x + y * y <= r * r + r)//условие отрисовки(попадает ли (х,у) внутрь круга)
                    Console.Write("* ");
                else
                    Console.Write("  ");
            }
            Console.WriteLine();
        }

        Console.ResetColor();
    }
}

class Rectangle : Shape, IDrawable
{
    public double Width;
    public double Height;
    public ConsoleColor Color;

    public Rectangle(string name, double w, double h, ConsoleColor color) : base(name)
    {
        Width = w;
        Height = h;
        Color = color;
    }

    public override double CalculateArea()
    {
        return Width * Height;
    }

    public void Draw()
    {
        Console.ForegroundColor = Color;

        for (int i = 0; i < Height; i++)
        {
            for (int j = 0; j < Width; j++)
            {
                Console.Write("# ");
            }
            Console.WriteLine();
        }

        Console.ResetColor();
    }
}

class TextShape : Shape, IDrawable
{
    public string Text;
    public ConsoleColor Color;

    public TextShape(string name, string text, ConsoleColor color) : base(name)
    {
        Text = text;
        Color = color;
    }

    public override double CalculateArea()
    {
        return Text.Length; // площадь = длина текста
    }

    public void Draw()
    {
        Console.ForegroundColor = Color;
        Console.WriteLine(Text);
        Console.ResetColor();
    }

    // Перегрузка для изменения цвета
    public void SetColor(ConsoleColor newColor)
    {
        Color = newColor;
    }

    public void SetColor(ConsoleColor newColor, ConsoleColor newBackColor)
    {
        Color = newColor;
        Console.BackgroundColor = newBackColor;
    }
}

class Program
{
    static void Main()
    {
        List<Shape> shapes = new List<Shape>();// Создаём список фигур

        // Добавляем фигуры с разными цветами
        shapes.Add(new Circle("Круг", 5, ConsoleColor.Yellow));
        shapes.Add(new Rectangle("Прямоугольник", 8, 4, ConsoleColor.Green));
        shapes.Add(new TextShape("Текст", "Я цветная текстовая фигура", ConsoleColor.Cyan));

        foreach (Shape s in shapes)// Для каждой фигуры выводим информацию и рисуем
        {
            s.DisplayInfo();
            
            if (s is IDrawable d)// Проверяем, можно ли нарисовать
            {
                Console.WriteLine("Рисунок:");
                d.Draw();
            }
        }

        // Проверка перегрузки SetColor для текстовой фигуры
        Console.WriteLine("Другой цвет:");

        TextShape text = (TextShape)shapes[2];
        text.SetColor(ConsoleColor.Red);
        text.Draw();

        text.SetColor(ConsoleColor.Yellow, ConsoleColor.DarkBlue);
        text.Draw();

        Console.ReadLine();
    }
}

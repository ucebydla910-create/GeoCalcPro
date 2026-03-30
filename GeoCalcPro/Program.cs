using System;

namespace GeoCalcPro
{
    // Базовый класс
    abstract class Figure : ICostable
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public abstract double GetArea();
        public abstract double GetPerimeter();
        public virtual string GetInfo() => $"{Name} ({Color}): S={GetArea():F2}, P={GetPerimeter():F2}";
        public double CalculateMaterialCost(double price) => GetArea() * price;

        // Перегрузка операторов
        public static bool operator >(Figure a, Figure b) => a.GetArea() > b.GetArea();
        public static bool operator <(Figure a, Figure b) => a.GetArea() < b.GetArea();
        public static double operator +(Figure a, Figure b) => a.GetPerimeter() + b.GetPerimeter();
        public static bool operator ==(Figure a, Figure b) => Math.Abs(a.GetArea() - b.GetArea()) < 0.01;
        public static bool operator !=(Figure a, Figure b) => !(a == b);
        public override bool Equals(object obj) => obj is Figure f && this == f;
        public override int GetHashCode() => GetArea().GetHashCode();
    }

    // Круг
    class Circle : Figure
    {
        public double Radius { get; set; }
        public Circle(string name, string color, double r) { Name = name; Color = color; Radius = r; }
        public override double GetArea() => Math.PI * Radius * Radius;
        public override double GetPerimeter() => 2 * Math.PI * Radius;
        public override string GetInfo() => base.GetInfo() + $", R={Radius:F2}";
    }

    // Прямоугольник
    class Rectangle : Figure
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public Rectangle(string name, string color, double w, double h) { Name = name; Color = color; Width = w; Height = h; }
        public override double GetArea() => Width * Height;
        public override double GetPerimeter() => 2 * (Width + Height);
        public override string GetInfo() => base.GetInfo() + $", {Width:F2}x{Height:F2}";
    }

    // Треугольник
    class Triangle : Figure
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public Triangle(string name, string color, double a, double b, double c)
        {
            if (a + b <= c || a + c <= b || b + c <= a) throw new ArgumentException("Неверные стороны");
            Name = name; Color = color; A = a; B = b; C = c;
        }
        public override double GetArea()
        {
            double p = GetPerimeter() / 2;
            return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
        }
        public override double GetPerimeter() => A + B + C;
        public override string GetInfo() => base.GetInfo() + $", стороны: {A:F2},{B:F2},{C:F2}";
    }

    // Интерфейс
    interface ICostable
    {
        double CalculateMaterialCost(double pricePerUnit);
    }

    // Хранилище
    class FigureStorage
    {
        private Figure[] _figures = new Figure[10];
        public void AddFigure(Figure f)
        {
            for (int i = 0; i < _figures.Length; i++)
                if (_figures[i] == null) { _figures[i] = f; Console.WriteLine("Добавлено"); return; }
            Console.WriteLine("Хранилище полно");
        }
        public Figure[] GetAll()
        {
            int cnt = 0;
            foreach (var f in _figures) if (f != null) cnt++;
            var result = new Figure[cnt];
            int idx = 0;
            foreach (var f in _figures) if (f != null) result[idx++] = f;
            return result;
        }
        public double GetTotalArea()
        {
            double sum = 0;
            foreach (var f in _figures) if (f != null) sum += f.GetArea();
            return sum;
        }
        public Figure GetFigureAt(int i) => (i >= 0 && i < _figures.Length) ? _figures[i] : null;
    }

    // Программа
    class Program
    {
        static FigureStorage storage = new FigureStorage();

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n1-добавить 2-все 3-сравнить 4-стоимость 5-выход");
                switch (Console.ReadLine())
                {
                    case "1": Add(); break;
                    case "2": ShowAll(); break;
                    case "3": Compare(); break;
                    case "4": Cost(); break;
                    case "5": return;
                }
            }
        }

        static void Add()
        {
            Console.Write("Тип (1-круг,2-прям,3-треуг): ");
            string type = Console.ReadLine();
            Console.Write("Название: ");
            string name = Console.ReadLine();
            Console.Write("Цвет: ");
            string color = Console.ReadLine();
            try
            {
                Figure f = null;
                if (type == "1") { Console.Write("Радиус: "); f = new Circle(name, color, double.Parse(Console.ReadLine())); }
                else if (type == "2") { Console.Write("Ширина,Высота: "); var p = Console.ReadLine().Split(); f = new Rectangle(name, color, double.Parse(p[0]), double.Parse(p[1])); }
                else if (type == "3") { Console.Write("Стороны A B C: "); var p = Console.ReadLine().Split(); f = new Triangle(name, color, double.Parse(p[0]), double.Parse(p[1]), double.Parse(p[2])); }
                if (f != null) storage.AddFigure(f);
            }
            catch (Exception e) { Console.WriteLine("Ошибка: " + e.Message); }
        }

        static void ShowAll()
        {
            var figs = storage.GetAll();
            if (figs.Length == 0) Console.WriteLine("Нет фигур");
            else for (int i = 0; i < figs.Length; i++) Console.WriteLine($"{i}: {figs[i].GetInfo()}");
        }

        static void Compare()
        {
            var figs = storage.GetAll();
            if (figs.Length < 2) { Console.WriteLine("Нужно минимум 2 фигуры"); return; }
            Console.Write("Индекс 1: "); int i1 = int.Parse(Console.ReadLine());
            Console.Write("Индекс 2: "); int i2 = int.Parse(Console.ReadLine());
            var a = figs[i1]; var b = figs[i2];
            if (a == b) Console.WriteLine("Площади равны");
            else if (a > b) Console.WriteLine($"{a.Name} больше");
            else Console.WriteLine($"{b.Name} больше");
            Console.WriteLine($"Сумма периметров: {a + b:F2}");
        }

        static void Cost()
        {
            Console.Write("Цена за м2: ");
            double price = double.Parse(Console.ReadLine());
            foreach (var f in storage.GetAll())
                Console.WriteLine($"{f.Name}: {f.CalculateMaterialCost(price):F2} руб.");
        }
    }
}
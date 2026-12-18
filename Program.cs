interface IShape
{
    double Area();
    double Perimeter();
}

interface INamed
{
    string Name { get; }
}

interface IStorage<T>
{
    void Save(T x);
    IEnumerable<T> All();
}

class Circle : IShape, INamed
{
    public double R;
    public string Name => "circle";
    public double Area() => Math.PI * R * R;
    public double Perimeter() => 2 * Math.PI * R;
}

class Rect : IShape, INamed
{
    public double W, H;
    public string Name => "rect";
    public double Area() => W * H;
    public double Perimeter() => 2 * (W + H);
}

class MemStorage<T> : IStorage<T>
{
    List<T> l = new();
    public void Save(T x) => l.Add(x);
    public IEnumerable<T> All() => l;
}

class Canvas
{
    IStorage<IShape> s;
    public delegate bool Filter(IShape x);
    public delegate double Calc(IShape x);
    public event Action<IShape> Drawn;
    public Canvas(IStorage<IShape> s) { this.s = s; }
    public void Draw(IShape x) { s.Save(x); Drawn?.Invoke(x); }
    public IEnumerable<IShape> Where(Filter f) => s.All().Where(x => f(x));
    public double Sum(Calc c) => s.All().Sum(x => c(x));
}

class Program
{
    static bool Big(IShape x) => x.Area() > 50;

    static void Main()
    {
        var c = new Canvas(new MemStorage<IShape>());
        var n = 0;
        c.Drawn += x => n++;
        c.Draw(new Circle { R = 2 });
        c.Draw(new Rect { W = 10, H = 7 });
        c.Draw(new Rect { W = 1, H = 1 });
        var big = c.Where(Big).ToList();
        var rects = c.Where(x => x is Rect).ToList();
        var area = c.Sum(x => x.Area());
        var per = c.Sum(x => x.Perimeter());
        Func<double, double, double> mul = (a, b) => a * b;
        Action<string> p = s => { };
        Predicate<IShape> pr = x => x is INamed;
        var names = c.Where(x => pr(x)).Select(x => ((INamed)x).Name).ToList();
    }
}

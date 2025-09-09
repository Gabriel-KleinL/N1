public class Circulo : FiguraGeometrica
{
    private double raio;

    public Circulo(double raio)
    {
        if (raio <= 0)
            throw new ValorInvalidoException("Raio deve ser maior que zero");
        this.raio = raio;
    }

    public override double Area()
    {
        return 3.14159 * raio * raio;
    }

    public override double Perimetro()
    {
        return 2 * 3.14159 * raio;
    }

    public override void Imprimir()
    {
        Console.WriteLine($"Círculo - Raio: {raio:F2}, Área: {Area():F2}, Perímetro: {Perimetro():F2}");
    }

    public static Circulo operator +(Circulo c1, Circulo c2)
    {
        return new Circulo(c1.raio + c2.raio);
    }
}

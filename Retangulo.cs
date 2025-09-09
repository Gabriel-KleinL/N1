public class Retangulo : FiguraGeometrica
{
    protected double largura;
    protected double altura;

    public Retangulo(double largura, double altura)
    {
        if (largura <= 0)
            throw new ValorInvalidoException("Largura deve ser maior que zero");
        if (altura <= 0)
            throw new ValorInvalidoException("Altura deve ser maior que zero");
        this.largura = largura;
        this.altura = altura;
    }

    public override double Area()
    {
        return largura * altura;
    }

    public override double Perimetro()
    {
        return 2 * (largura + altura);
    }

    public override void Imprimir()
    {
        Console.WriteLine($"Retângulo - Largura: {largura:F2}, Altura: {altura:F2}, Área: {Area():F2}, Perímetro: {Perimetro():F2}");
    }

    public static Retangulo operator +(Retangulo r1, Retangulo r2)
    {
        return new Retangulo(r1.largura + r2.largura, r1.altura + r2.altura);
    }
}

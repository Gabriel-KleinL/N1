public class Quadrado : Retangulo
{
    public Quadrado(double lado) : base(lado, lado)
    {
    }

    public override double Area()
    {
        return largura * largura;
    }

    public override void Imprimir()
    {
        Console.WriteLine($"Quadrado - Lado: {largura:F2}, Área: {Area():F2}, Perímetro: {Perimetro():F2}");
    }
}

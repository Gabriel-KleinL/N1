using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<FiguraGeometrica> figuras = new List<FiguraGeometrica>();

        Console.WriteLine("=== Sistema de Figuras Geométricas ===");
        Console.WriteLine();

        try
        {
            // Criando figuras com dados do usuário
            Console.WriteLine("Criando figuras...");
            
            // Círculo
            Console.Write("Digite o raio do círculo: ");
            double raio = double.Parse(Console.ReadLine());
            figuras.Add(new Circulo(raio));

            // Retângulo
            Console.Write("Digite a largura do retângulo: ");
            double largura = double.Parse(Console.ReadLine());
            Console.Write("Digite a altura do retângulo: ");
            double altura = double.Parse(Console.ReadLine());
            figuras.Add(new Retangulo(largura, altura));

            // Quadrado
            Console.Write("Digite o lado do quadrado: ");
            double lado = double.Parse(Console.ReadLine());
            figuras.Add(new Quadrado(lado));

            Console.WriteLine();
            Console.WriteLine("=== Figuras Criadas ===");
            foreach (var figura in figuras)
            {
                figura.Imprimir();
            }

            // Testando soma de figuras do mesmo tipo
            Console.WriteLine();
            Console.WriteLine("=== Testando Soma de Figuras ===");
            
            // Soma de círculos
            Console.Write("Digite o raio do segundo círculo: ");
            double raio2 = double.Parse(Console.ReadLine());
            Circulo c1 = new Circulo(raio);
            Circulo c2 = new Circulo(raio2);
            Circulo c3 = c1 + c2;
            Console.WriteLine("Soma de círculos:");
            c3.Imprimir();

            // Soma de retângulos
            Console.Write("Digite a largura do segundo retângulo: ");
            double largura2 = double.Parse(Console.ReadLine());
            Console.Write("Digite a altura do segundo retângulo: ");
            double altura2 = double.Parse(Console.ReadLine());
            Retangulo r1 = new Retangulo(largura, altura);
            Retangulo r2 = new Retangulo(largura2, altura2);
            Retangulo r3 = r1 + r2;
            Console.WriteLine("Soma de retângulos:");
            r3.Imprimir();

        }
        catch (ValorInvalidoException ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}

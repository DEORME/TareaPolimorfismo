using FormasGeometricasApp;

Circulo circulo1 = new Circulo
{
    Nombre = "Circulo",
    Radio = 5
};

Rectangulo rectangulo1 = new Rectangulo
{
    Nombre = "Rectangulo",
    Ancho = 4,
    Alto = 6
};

List<Forma> formas = new List<Forma>();

formas.Add(circulo1);
formas.Add(rectangulo1);

formas.Add(new Circulo { Nombre = "Circulo Pequeno", Radio = 2 });
formas.Add(new Rectangulo { Nombre = "Rectangulo Grande", Ancho = 10, Alto = 8 });

Console.WriteLine("---- Calculando Areas - Programacion 2 - Polimorfismo ----\n");

foreach (Forma forma in formas)
{
    double area = forma.CalcularArea();
    Console.WriteLine($"Forma: {forma.Nombre} -> Area: {area:F2}");
}

Console.WriteLine("\nPresiona cualquier tecla para salir...");
Console.ReadKey();
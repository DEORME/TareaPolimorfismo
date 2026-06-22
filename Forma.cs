namespace FormasGeometricasApp;

public class Forma
{
    public string Nombre { get; set; }

    public virtual double CalcularArea()
    {
        return 0.0;
    }
}
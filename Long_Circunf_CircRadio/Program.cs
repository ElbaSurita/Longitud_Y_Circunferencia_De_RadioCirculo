using System;

class Long_Circunf_Area_CircRadio
{
    static void Main(string[] args)
    {
        Console.WriteLine("Introduce el radio del circulo: ");
        int radio = Convert.ToInt32(Console.ReadLine());
        double circunferencia = 2 * Math.PI * radio;
        Console.WriteLine("La circunferencia del circulo es: " + circunferencia);
        double area = Math.PI * Math.Pow(radio, 2);
        Console.WriteLine("El area del circulo es: " + area);
    }
    
}
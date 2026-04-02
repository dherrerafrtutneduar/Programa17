using System.Globalization;

namespace Programa17;

class Program
{    
   
   
    static void Main(string[] args)
    {
    double _monto = 1250.785;
    double _ratio = 0.8543;
    int _codigoHex = 255;
    long _espacioDisco = 1024 * 1024 * 512; // 512MB


        // Forzamos cultura para que los ejemplos de moneda sean consistentes (ej: $)
        CultureInfo.CurrentCulture = new CultureInfo("en-US");
        Console.WriteLine($"""
            ====================================================
            DEMOSTRACIÓN DE FORMATOS NUMÉRICOS (.NET 10)
            ====================================================
            1. MONEDA (Currency :C):
               - Por defecto:    {_monto:C}
               - Con 3 decimales: {_monto:C3}            
            2. DECIMALES FIJOS (Fixed-point :F):
               - Redondeado a 2:  {_monto:F2}
               - Relleno ceros:   {7:F3}            
            3. PORCENTAJES (Percent :P):
               - Estándar:       {_ratio:P}
               - Sin decimales:   {_ratio:P0}            
            4. HEXADECIMAL Y DÍGITOS (Decimal :D, Hex :X):
               - Entero a Hex:    {_codigoHex:X} (Mayúsculas)
               - Hex con relleno: {_codigoHex:X4} (00FF)
               - Padding decimal: {42:D5} (00042)            
            5. NOTACIÓN CIENTÍFICA Y NÚMEROS (:E, :N):
               - Científica:      {_monto:E2}
               - Con separador:   {1000000:N0} (1,000,000)
            6. ALINEACIÓN (Padding):
               - Derecha (10):   |{_monto, 10:F2}|
               - Izquierda (10): |{_monto, -10:F2}|            
            7. FORMATO PERSONALIZADO (#, 0):
               - Máscara tel:     {1234567890:###-###-####}
               - Kilobytes:       {_espacioDisco / 1024:N0} KB
            ====================================================
            """);
    }


}

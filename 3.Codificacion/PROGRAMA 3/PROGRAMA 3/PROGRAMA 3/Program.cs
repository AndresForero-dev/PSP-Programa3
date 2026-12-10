using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace RegresionLinealPSP1
{
    // Capa de Datos: representa cada par observado (x, y)
    public class ParObservacion
    {
        public double X { get; private set; }
        public double Y { get; private set; }

        public ParObservacion(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    // Capa de Datos: encapsula los resultados del análisis estadístico y la proyección
    public class ResultadoRegresion
    {
        public int N { get; private set; }
        public double Beta0 { get; private set; }
        public double Beta1 { get; private set; }
        public double R { get; private set; }
        public double R2 { get; private set; }
        public double Xk { get; private set; }
        public double YkEstimado { get; private set; }

        public ResultadoRegresion(int n, double beta0, double beta1, double r, double r2, double xk, double ykEstimado)
        {
            N = n;
            Beta0 = beta0;
            Beta1 = beta1;
            R = r;
            R2 = r2;
            Xk = xk;
            YkEstimado = ykEstimado;
        }
    }

    // Capa de Reglas: fórmulas matemáticas de regresión lineal simple y correlación
    public static class MotorEstadistico
    {
        public static double Proyectar(double beta0, double beta1, double xk)
        {
            return beta0 + (beta1 * xk);
        }

        public static ResultadoRegresion Calcular(List<ParObservacion> datos, double xk)
        {
            if (datos == null || datos.Count < 2)
            {
                return null;
            }

            int n = datos.Count;
            double sumX = 0.0;
            double sumY = 0.0;
            double sumXY = 0.0;
            double sumX2 = 0.0;
            double sumY2 = 0.0;

            for (int i = 0; i < n; i++)
            {
                double x = datos[i].X;
                double y = datos[i].Y;

                sumX += x;
                sumY += y;
                sumXY += x * y;
                sumX2 += x * x;
                sumY2 += y * y;
            }

            double mediaX = sumX / n;
            double mediaY = sumY / n;

            double denomX = sumX2 - (n * mediaX * mediaX);
            double denomY = sumY2 - (n * mediaY * mediaY);

            // Evita división por cero cuando todos los valores de X son iguales
            if (Math.Abs(denomX) < 1e-12)
            {
                return null;
            }

            double numerador = sumXY - (n * mediaX * mediaY);
            double beta1 = numerador / denomX;
            double beta0 = mediaY - (beta1 * mediaX);

            double r = 0.0;
            double productoDenom = denomX * denomY;
            if (denomY > 1e-12 && productoDenom > 0.0)
            {
                r = numerador / Math.Sqrt(productoDenom);
                // Ajuste de borde por precisión de punto flotante
                if (r > 1.0) r = 1.0;
                if (r < -1.0) r = -1.0;
            }

            double r2 = r * r;
            double ykEstimado = Proyectar(beta0, beta1, xk);

            return new ResultadoRegresion(n, beta0, beta1, r, r2, xk, ykEstimado);
        }
    }

    // Capa de Lógica: administra observaciones, carga de archivo y ejecución del análisis
    public class AnalizadorRegresion
    {
        public List<ParObservacion> Observaciones { get; private set; }

        public AnalizadorRegresion()
        {
            Observaciones = new List<ParObservacion>();
        }

        public void AgregarPar(double x, double y)
        {
            Observaciones.Add(new ParObservacion(x, y));
        }

        public bool CargarArchivo(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta))
            {
                return false;
            }

            string[] lineas = File.ReadAllLines(ruta);
            for (int i = 0; i < lineas.Length; i++)
            {
                string linea = lineas[i].Trim();
                if (string.IsNullOrEmpty(linea))
                {
                    continue;
                }

                double x;
                double y;
                if (IntentarParsearPar(linea, out x, out y))
                {
                    AgregarPar(x, y);
                }
            }

            return true;
        }

        public static bool IntentarParsearPar(string texto, out double x, out double y)
        {
            x = 0.0;
            y = 0.0;

            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }

            // Separa por coma, punto y coma o espacios en blanco
            string[] partes = texto.Split(new char[] { ',', ';', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length < 2)
            {
                return false;
            }

            return IntentarParsearNumero(partes[0], out x) && IntentarParsearNumero(partes[1], out y);
        }

        public static bool IntentarParsearNumero(string texto, out double valor)
        {
            valor = 0.0;
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }

            string limpio = texto.Trim().Replace(',', '.');
            return double.TryParse(limpio, NumberStyles.Any, CultureInfo.InvariantCulture, out valor);
        }

        public ResultadoRegresion Ejecutar(double xk)
        {
            return MotorEstadistico.Calcular(Observaciones, xk);
        }
    }

    // Capa de Presentación: formato de salida en consola
    public static class ImpresorResultados
    {
        public static void Imprimir(ResultadoRegresion res)
        {
            if (res == null)
            {
                return;
            }

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine(Linea("Pares válidos (n)", res.N.ToString(CultureInfo.InvariantCulture)));
            Console.WriteLine(Linea("Intercepto (Beta 0)", res.Beta0.ToString("F4", CultureInfo.InvariantCulture)));
            Console.WriteLine(Linea("Pendiente  (Beta 1)", res.Beta1.ToString("F4", CultureInfo.InvariantCulture)));
            Console.WriteLine(Linea("Correlación (r)", res.R.ToString("F4", CultureInfo.InvariantCulture)));
            Console.WriteLine(Linea("Determinación (r²)", res.R2.ToString("F4", CultureInfo.InvariantCulture)));
            Console.WriteLine(Linea("Proyección (ŷk)", res.YkEstimado.ToString("F4", CultureInfo.InvariantCulture)));
            Console.WriteLine("--------------------------------------------------");
        }

        public static string Linea(string etiqueta, string valor)
        {
            return etiqueta.PadRight(22) + ": " + valor;
        }
    }

    // Capa de Presentación: interacción con el usuario en consola
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Programa 3: Regresión Lineal y Correlación ===");
            Console.WriteLine("1. Ingresar pares (x, y) por teclado");
            Console.WriteLine("2. Cargar pares desde archivo");
            Console.Write("Seleccione una opción: ");

            string opcion = (Console.ReadLine() ?? string.Empty).Trim();
            AnalizadorRegresion analizador = new AnalizadorRegresion();

            if (opcion == "1")
            {
                LeerParesTeclado(analizador);
            }
            else if (opcion == "2")
            {
                Console.Write("Ruta del archivo de datos: ");
                string ruta = (Console.ReadLine() ?? string.Empty).Trim().Trim('"');
                if (!analizador.CargarArchivo(ruta))
                {
                    Console.WriteLine("Error: El archivo no existe o no se puede leer.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Error: Opción no válida.");
                return;
            }

            if (analizador.Observaciones.Count < 2)
            {
                Console.WriteLine("Error: Se requieren al menos 2 pares válidos (x, y) para calcular.");
                return;
            }

            double xk;
            if (!PedirDouble("Ingrese valor de proyección xk: ", out xk))
            {
                Console.WriteLine("Error: El valor de proyección xk no es válido.");
                return;
            }

            ResultadoRegresion resultado = analizador.Ejecutar(xk);
            if (resultado == null)
            {
                Console.WriteLine("Error: No se puede calcular la regresión (todos los valores de x son iguales).");
                return;
            }

            ImpresorResultados.Imprimir(resultado);
        }

        public static void LeerParesTeclado(AnalizadorRegresion analizador)
        {
            Console.WriteLine("Ingrese pares x,y (escriba 'fin' para terminar):");
            while (true)
            {
                Console.Write("> ");
                string entrada = (Console.ReadLine() ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(entrada) || entrada.Equals("fin", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                double x;
                double y;
                if (AnalizadorRegresion.IntentarParsearPar(entrada, out x, out y))
                {
                    analizador.AgregarPar(x, y);
                }
                else
                {
                    Console.WriteLine("Aviso: Par inválido ignorado. Use formato x,y (ejemplo: 130, 186).");
                }
            }
        }

        public static bool PedirDouble(string mensaje, out double valor)
        {
            Console.Write(mensaje);
            string texto = Console.ReadLine();
            return AnalizadorRegresion.IntentarParsearNumero(texto, out valor);
        }
    }
}
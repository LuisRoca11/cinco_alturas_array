// Definir un vector de 5 componentes de tipo float que representen las alturas de 5 personas.
// 1. Obtener el promedio de las mismas. 
// 2. Contar cuántas personas son más altas que el promedio y cuántas más bajas.

using System;

namespace cinco_sueldos_array
{
    class cinco_sueldos_array
    {
        private float[] alturas;
        private float promedio;


        float suma = 0;
        public void Carga()
        {
            alturas = new float[5];
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Ingrese la altura {i + 1}: ");
                alturas[i] = float.Parse(Console.ReadLine());
                suma = suma + alturas[i];


            }
        }
        
        

        public void Promedio()
        {
    
            promedio = suma / 5;
            Console.WriteLine($"El promedio de las alturas es: {promedio}");
        }

        int mayor, menor;
        public void Mayor_o_menor()
        {
            for (int j = 0; j < 5; j++)
            {
                if (alturas[j] > promedio)
                {
                    mayor = mayor + 1;
                }
                else
                {
                    menor = menor + 1;
                }
            }
            Console.WriteLine($"Las alturas mayores al promedio son: {mayor}");
            Console.WriteLine($"Las cantidades menores al promedio son: {menor}");
        }


        static void Main(string[] args)
        {
            cinco_sueldos_array pv = new cinco_sueldos_array();
            pv.Carga();
            pv.Promedio();
            pv.Mayor_o_menor();

        }


    }
}

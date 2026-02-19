using System;
using System.Collections.Generic;

namespace VacunacionCovid
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Conjunto universal: 500 ciudadanos ficticios
            HashSet<string> todosCiudadanos = new HashSet<string>();
            for (int i = 1; i <= 500; i++)
            {
                todosCiudadanos.Add("Ciudadano " + i);
            }

            // 2. Conjunto de 75 ciudadanos vacunados con Pfizer
            HashSet<string> pfizer = new HashSet<string>();
            for (int i = 1; i <= 75; i++)
            {
                pfizer.Add("Ciudadano " + i);
            }

            // 3. Conjunto de 75 ciudadanos vacunados con AstraZeneca
            // Se genera solapamiento de 15 personas para que haya "ambas dosis"
            HashSet<string> astrazeneca = new HashSet<string>();
            for (int i = 61; i <= 135; i++)   // Desde 61 hasta 135 → 75 personas
            {
                astrazeneca.Add("Ciudadano " + i);
            }

            // Resultados usando operaciones de conjuntos

            // A. Unión: todos los vacunados (Pfizer ∪ AstraZeneca)
            HashSet<string> vacunados = new HashSet<string>(pfizer);
            vacunados.UnionWith(astrazeneca);

            // 1. No vacunados = todos - vacunados
            HashSet<string> noVacunados = new HashSet<string>(todosCiudadanos);
            noVacunados.ExceptWith(vacunados);

            // 2. Ambas dosis = intersección (Pfizer ∩ AstraZeneca)
            HashSet<string> ambasDosis = new HashSet<string>(pfizer);
            ambasDosis.IntersectWith(astrazeneca);

            // 3. Solo Pfizer = Pfizer - AstraZeneca
            HashSet<string> soloPfizer = new HashSet<string>(pfizer);
            soloPfizer.ExceptWith(astrazeneca);

            // 4. Solo AstraZeneca = AstraZeneca - Pfizer
            HashSet<string> soloAstra = new HashSet<string>(astrazeneca);
            soloAstra.ExceptWith(pfizer);

            // Impresión de resultados (solo cantidades + ejemplos para no saturar consola)

            Console.WriteLine("RESULTADOS - CAMPAÑA DE VACUNACIÓN COVID-19");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine($"Total ciudadanos:               {todosCiudadanos.Count}");
            Console.WriteLine($"Vacunados Pfizer:               {pfizer.Count}");
            Console.WriteLine($"Vacunados AstraZeneca:          {astrazeneca.Count}");
            Console.WriteLine($"Total vacunados (unión):        {vacunados.Count}");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine();

            ImprimirLista("1. NO vacunados", noVacunados, 10);
            ImprimirLista("2. AMBAS dosis", ambasDosis, 15);
            ImprimirLista("3. SOLO Pfizer", soloPfizer, 10);
            ImprimirLista("4. SOLO AstraZeneca", soloAstra, 10);

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        static void ImprimirLista(string titulo, HashSet<string> conjunto, int maxMostrar)
        {
            Console.WriteLine($"{titulo} ({conjunto.Count} personas):");
            int cont = 0;
            foreach (var item in conjunto)
            {
                Console.WriteLine("   " + item);
                cont++;
                if (cont >= maxMostrar) break;
            }
            if (conjunto.Count > maxMostrar)
            {
                Console.WriteLine($"   ... y {conjunto.Count - maxMostrar} más");
            }
            Console.WriteLine();
        }
    }
}

using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IntroduccionRazor_ASPNet.Pages
{
    public class Programa4 : PageModel
    {
        public int[] numeros { get; set; }

        public int suma { get; set; }

        public double promedio { get; set; }

        public string moda { get; set; }

        public double mediana { get; set; }

        public void OnPost()
        {
            Random rnd = new Random();

            numeros = new int[20];

            // Generar números aleatorios
            for (int i = 0; i < numeros.Length; i++)
            {
                numeros[i] = rnd.Next(0, 101);
            }

            // SUMA
            suma = numeros.Sum();

            // PROMEDIO
            promedio = numeros.Average();

            // MODA
            var grupos = numeros
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count());

            int maxFrecuencia = grupos.First().Count();

            var modas = grupos
                .Where(g => g.Count() == maxFrecuencia)
                .Select(g => g.Key);

            moda = string.Join(", ", modas);

            // MEDIANA
            var ordenados = numeros.OrderBy(x => x).ToArray();

            int mitad = ordenados.Length / 2;

            mediana = (ordenados[mitad - 1] + ordenados[mitad]) / 2.0;
        }
    }
}
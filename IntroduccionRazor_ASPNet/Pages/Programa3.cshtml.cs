using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IntroduccionRazor_ASPNet.Pages
{
    public class ProgramaModel : PageModel
    {
        [BindProperty]
        public int a { get; set; }

        [BindProperty]
        public int b { get; set; }

        [BindProperty]
        public int x { get; set; }

        [BindProperty]
        public int y { get; set; }

        [BindProperty]
        public int n { get; set; }

        public List<string> resultados = new List<string>();

        public double total { get; set; }

        public void OnPost()
        {
            total = 0;

            for (int k = 0; k <= n; k++)
            {
                double coeficiente = Factorial(n) /
                    (Factorial(k) * Factorial(n - k));

                double termino =
                    coeficiente *
                    Math.Pow(a * x, n - k) *
                    Math.Pow(b * y, k);

                resultados.Add(
                    $"Término {k}: {termino}"
                );

                total += termino;
            }
        }

        public double Factorial(int num)
        {
            double fact = 1;

            for (int i = 1; i <= num; i++)
            {
                fact *= i;
            }

            return fact;
        }
    }
}
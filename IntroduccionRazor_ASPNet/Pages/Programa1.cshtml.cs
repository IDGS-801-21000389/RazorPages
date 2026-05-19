using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IntroduccionRazor_ASPNet.Pages
{

    
    public class Programa1Model : PageModel
    {
        [BindProperty]
        public string p { get; set; } = "";
        [BindProperty]
        public string h { get; set; } = "";

        public double imc = 0;
        public void OnGet()
        {
        }

        public void OnPost()
        {
            double peso = Convert.ToDouble(p);
            double altura = Convert.ToDouble(h);

            imc = peso / (altura*altura);

            ModelState.Clear();
        }

    }
}

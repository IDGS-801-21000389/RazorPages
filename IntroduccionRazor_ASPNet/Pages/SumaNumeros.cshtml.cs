using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IntroduccionRazor_ASPNet.Pages
{
    public class SumaNumerosModel : PageModel
    {

        [BindProperty]
        public string num1 { get; set;} = "";
        [BindProperty]
        public string num2 { get; set;} = "";
        

        public int c = 0;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            int a = Convert.ToInt32(num1);

            int b = Convert.ToInt32(num2);

            c = a + b;

            ModelState.Clear();
        }

    }
}

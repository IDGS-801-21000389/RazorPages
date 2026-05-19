using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IntroduccionRazor_ASPNet.Pages
{
    public class Programa2Model : PageModel
    {
        public char[] letras =
        {
            'A','B','C','D','E','F','G',
            'H','I','J','K','L','M','N',
            'O','P','Q','R','S','T','U',
            'V','W','X','Y','Z'
        };

        [BindProperty]
        public string mensaje { get; set; } = "";

        public string mensajeCodificado = "";
        public string mensajeDescodificado = "";

        public int n = 3;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            mensaje = mensaje.ToUpper();
            foreach (char letra in mensaje)
            {
                if (letra == ' ')
                {
                    mensajeCodificado += " ";
                    continue;
                }

                int posicion = 0;

                for (int i = 0; i < letras.Length; i++)
                {
                    if (letras[i] == letra)
                    {
                        posicion = i;
                        break;
                    }
                }

                int nuevaPos = (posicion + n) % 26;

                mensajeCodificado += letras[nuevaPos];
            }

            foreach (char letra in mensajeCodificado)
            {
                if (letra == ' ')
                {
                    mensajeDescodificado += " ";
                    continue;
                }

                int posicion = 0;

                for (int i = 0; i < letras.Length; i++)
                {
                    if (letras[i] == letra)
                    {
                        posicion = i;
                        break;
                    }
                }

                int nuevaPos = (posicion - n + 26) % 26;

                mensajeDescodificado += letras[nuevaPos];
            }
        }
    }
}
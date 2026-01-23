using Microsoft.AspNetCore.Mvc;
using MvcCorePracticas.Models;
using System;

namespace MvcCorePracticas.Controllers
{
    public class MatematicasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult VistaSumarNumerosGet(int num1,int num2)
        {
            int resultado = num1 + num2;
            ViewData["RESULTADO"] = "El resultado es: "+ resultado;
            return View();
        }

        public IActionResult VistaSumarNumerosPost()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VistaSumarNumerosPost(int num1 ,int num2)
        {
            int resultado = num1 + num2;
            ViewData["RESULTADO"] = "El resultado es: " + resultado;
            return View();
        }

        public IActionResult ConjeturaCollatzPost()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ConjeturaCollatzPost(int num1)
        {
            List<int> collatz = new List<int>();
            while (num1 != 1 )
            {
                if (num1 % 2 == 0)
                {
                    num1 = num1 / 2;
                    collatz.Add(num1);
                }
                else
                {
                   num1=num1 * 3 + 1;
                    collatz.Add(num1);
                }
                
            }
            ViewData["RESULTADO"] = "Collatz: ";
            foreach(int num in collatz){
                ViewData["RESULTADO"] += num.ToString() + " ,";//tostring al numero
            }


            return View();
        }

        //metodo tabla
        public IActionResult TablaMultiplicar()
        {

            return View();

        }
        [HttpPost]
        public IActionResult TablaMultiplicar(int num)
        {

            //List<int> resultado = new List<int>();
            //List<string> operacion = new List<string>();
            //ViewData["Operacion"] = num;
            List<Tabla> tablita = new List<Tabla>();
            for (int i = 0; i <= 10; i++)
            {
                Tabla t = new Tabla();
                t.Operacion=num +"*"+ i;   
                t.Resultado= num * i;
                tablita.Add(t);
            }


            return View(tablita);

        }


    }
}

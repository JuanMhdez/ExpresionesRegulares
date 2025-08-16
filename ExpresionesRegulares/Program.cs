using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ExpresionesRegulares
{
    class Program
    {
        static void Main(string[] args)
        {
            

            // ------------------------------------------
            string entrada = "juan@molex.com";
            string expresion = @"^[a-zA-Z]+@[a-zA-Z]+\.[a-zA-Z]{2,3}$";

            Console.WriteLine("Expresion: "+expresion+", Entrada: "+entrada+" ");
            Regex regex = new Regex(expresion);
            
            if (regex.IsMatch(entrada))
                Console.WriteLine("Si\n");
            else
                Console.WriteLine("No\n");


            // ------------------------------------------
            expresion = @"[^a.*b$]";
            entrada = "saaduthvnbdsb";
            

            Console.WriteLine("Expresion: "+expresion+", Entrada: "+entrada+" ");
            regex = new Regex(expresion);

            if (regex.IsMatch(entrada))
                Console.WriteLine("Si\n");
            else
                Console.WriteLine("No\n");

            // ------------------------------------------

            expresion = @"^a.*b$";
            entrada = "saaduthvnbdsb";
            
            Console.WriteLine("Expresion: "+expresion+", Entrada: " + entrada + " ");
            regex = new Regex(expresion);

            if (regex.IsMatch(entrada))
                Console.WriteLine("Si\n");
            else
                Console.WriteLine("No\n");

            // ------------------------------------------ FEPM890204HASRRN08 SASA980822HQRLSL01 HEPJ970207HJCRDN01

            expresion = @"^[a-zA-Z]{1}[aeiouAEIOU]{1}[a-zA-Z]{1}[a-zA-Z]{1}[0-9]{2}[0-9]{2}[0-9]{2}[a-zA-Z]{1}[a-zA-Z]{2}[^aeiouAEIOU]{3}[0-9]{2}$";
            entrada = "SASA980822HQRLSL01";

            Console.WriteLine("Expresion: " + expresion + ", Entrada: " + entrada + " ");
            regex = new Regex(expresion);

            if (regex.IsMatch(entrada))
                Console.WriteLine("Si\n");
            else
                Console.WriteLine("No\n");

            // ------------------------------------------ [)>06Y7410300000000KP2646427512V811424803T1D23108BN0000927


            expresion = @"T\w+$";  // Coincide con "es" seguido de cualquier palabra
            entrada = "[)>06Y7410300000000KP2646427512V811424803T1D23108BN0000927";

            Console.WriteLine("Expresion: " + expresion + ", Entrada: " + entrada);

            Match match = Regex.Match(entrada, expresion, RegexOptions.IgnoreCase);

            if (match.Success)
            {
                string recorte = match.Value;
                Console.WriteLine(recorte); // Salida: "es"
            }
            else
            {
                Console.WriteLine("No se encontró coincidencias");
            }


            // ------------------------------------------

            List<string> fechas = new List<string>();
            

            Console.WriteLine("");

            entrada = "Las fechas importantes son 12/05/2022 y 23/11/2023";
            expresion = @"\b\d{2}/\d{2}/\d{4}\b";

            MatchCollection coincidencias = Regex.Matches(entrada, expresion);

            foreach(Match coincidencia in coincidencias)
            {
               // Console.WriteLine("Fecha encontrada: " + coincidencia.Value);
                fechas.Add(coincidencia.Value);
            }

            foreach(var item in fechas)
            {
                Console.WriteLine("Fecha encontrada: " + item);
            }

            // ------------------------------------------

            Console.WriteLine("");


            //entrada = "Nombre: Juan Pérez, Edad: 28 años, Ciudad: Madrid, País: España";
            entrada = "Nombre: Juan Pérez, Edad: 28 años, Ciudad: Mexico, País: España";
            //expresion = @"Nombre:\s[A-Za-záéíóúÁÉÍÓÚ]+\s[A-Za-záéíóúÁÉÍÓÚ]+";
            //expresion = @"^[A-Za-z\sáéíóúÁÉÍÓÚ:,\dñ]+";
            expresion = @"(\w+)\s(\w+)";

            Match match2 = Regex.Match(entrada, expresion, RegexOptions.IgnoreCase);


            if (match2.Success)
            {
                string valor = string.Empty;

                Console.WriteLine(valor = match2.Value);
                Console.WriteLine(match2.Index);

            }
            else
            {
                Console.WriteLine("No");
            }






            Console.ReadKey();

        }
    }
}

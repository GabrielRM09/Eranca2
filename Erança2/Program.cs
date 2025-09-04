using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Erança2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Passaro passaro = new Passaro() {Voar = true, Penas = true};
            passaro.FPassaro();
        }
        public class Animal
        {
            public bool Voar;

            public void Funcao()
            {
                Console.WriteLine("O animal pode voar");
            }
        }
        public class Passaro : Animal
        {
            public bool Penas;

            public void FPassaro()
            {
                Console.WriteLine($"O animal pode voar:{Voar}\nO animal tem penas:{Penas}");
            }
        }
    }
}

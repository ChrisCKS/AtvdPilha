using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtvdPilha
{
    public class Pilha
    {
        public string[] Texto;
        public int Topo;

        public Pilha()      //construtor
        {

            this.Texto = new string[10];
            this.Topo = -1;
        }

        public bool EstaCheia()
        {
            return Topo == Texto.Length - 1; //ultima posicao do array
        }

        public bool EstaVazia()
        {
           return Topo == -1;
        }

        public void Empilhar(string text)
        {
            if (EstaCheia())
            {
                Console.WriteLine("A pilha ja esta cheia!!");
            }
            else
            {
                Topo++;
                Texto[Topo] = text;
                Console.WriteLine("Empilhado com sucesso");
            }
        }

        public string Desempilhar()
        {
            if (EstaVazia())
            {
                Console.WriteLine("Pilha está vazia!!");
                return null;
            }
            else
            {
                string aux = Texto[Topo]; //guarda o valor do topo antes de removê-lo, pra não perder o dado.
                Topo--;
                return aux;
            }
        }

        public void ExibirPilha()
        {
            if (EstaVazia())
            {
                Console.WriteLine("Pilha está vazia");
            }
            else
            {
                int aux = Topo; //para percorrer a lista sem alterar o valor original
                while(aux >= 0)
                {
                    Console.WriteLine("Conteudo da Pilha: " + Texto[aux]); //exibe o conteudo da posicao atual
                    aux--;  //vai descendo a pilha
                }
            }
        }

        public string TextoTopo()
        {
            if (EstaVazia())
            {
                Console.WriteLine("Pilha está vazia!");
                return null;
            }
            else
            {
                return Texto[Topo];
            }
        }

    }
}

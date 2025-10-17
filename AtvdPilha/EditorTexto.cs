using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace AtvdPilha
{
    public class EditorTexto
    {
        public Pilha historico;     //Atributo chamado historico do tipo Pilha.
                                   //Esse atributo será a estrutura que guarda o histórico das ações(textos digitados).
        public EditorTexto()        //Construtor
        {
            historico = new Pilha();    //Cria uma nova pilha vazia.
                                        // Atribui essa pilha ao atributo historico, para que o editor possa começar a armazenar textos.
        }

        public string Digitar(string text)
        {
            historico.Empilhar(text);
            Console.WriteLine("Texto: " + text +  "adicionado ao histórico.");
            return text;
        }

        public string Desfazer()
        {
            string textoRemovido = historico.Desempilhar();
            Console.WriteLine("Texto: " + textoRemovido + "removido");
            return textoRemovido;
        }

        public void MostrarHistorico()
        {
            if (historico.EstaVazia())
            {
                Console.WriteLine("Nenhum texto no histórico!");
            }
            else
            {
                int aux = historico.Topo;       //pois topo é da classe pilha, e historico é um atributo aqui do tipo pilha
                while (aux >= 0)
                {
                    string text = historico.Texto[aux]; //Texto tambem é da classe Pilha
                    aux--;
                    Console.WriteLine("Historico: " + text);

                }
            }
        }
    }
}

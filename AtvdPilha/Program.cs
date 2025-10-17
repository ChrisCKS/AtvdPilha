using System;
using AtvdPilha;

EditorTexto editor = new EditorTexto();
int opcao = 0;

while (opcao != 4)
{
    Console.WriteLine("\n MENU EDITOR DE TEXTO ");
    Console.WriteLine("1 - Digitar novo texto");
    Console.WriteLine("2 - Desfazer última ação");
    Console.WriteLine("3 - Mostrar histórico");
    Console.WriteLine("4 - Sair");
    Console.Write("Escolha uma opção: ");

    opcao = int.Parse(Console.ReadLine());
    Console.WriteLine();

    switch (opcao)
    {
        case 1:
            Console.Write("Digite o texto: ");
            string texto = Console.ReadLine();
            editor.Digitar(texto);
        break;

        case 2:
            string textoDesfeito = editor.Desfazer();
            if (textoDesfeito != null)
                Console.WriteLine("Última ação desfeita: " + textoDesfeito);
        break;

        case 3:
            Console.WriteLine("Histórico de textos digitados: ");
            editor.MostrarHistorico();
            break;

        case 4:
            Console.WriteLine("Encerrando o programa");
            break;

        default:
            Console.WriteLine("Opção inválida. Tente novamente!");
            break;
    }
}

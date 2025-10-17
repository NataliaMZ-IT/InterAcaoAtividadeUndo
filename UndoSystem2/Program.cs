// Sistema de Desfazer de Editor de Texto usando Pilha
using UndoSystem2;

TextStack history = new TextStack();

int op;
Text text;
do
{
    Console.WriteLine("----------------------------------");
    Console.WriteLine("\nChoose an option:\n1 - Type a New Text\n2 - Undo Previous Action\n3 - Show History\n0 - Exit");
    Console.WriteLine("----------------------------------");
    op = int.Parse(Console.ReadLine()!);
    Console.WriteLine();

    switch (op)
    {
        case 0:
            Console.WriteLine("Exiting program...");
            break;
        case 1:
            text = new Text();
            Console.WriteLine("Type your new text: ");
            text.Content = Console.ReadLine()!;
            history.PushText(text);
            break;
        case 2:
            history.PopText();
            break;
        case 3:
            history.ShowStack();
            break;
        default:
            Console.WriteLine("Invalid option!");
            break;
    }
} while (op != 0);
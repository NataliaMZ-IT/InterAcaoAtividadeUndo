// Sistema de Desfazer de Editor de Texto usando Array
using UndoSystem1;

TextEditor textEditor = new TextEditor();

int op;
string newText;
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
            Console.WriteLine("Type your new text: ");
            newText = Console.ReadLine()!;
            textEditor.TypeText(newText);
            break;
        case 2:
            textEditor.UndoText();
            break;
        case 3:
            textEditor.ShowHistory();
            break;
        default:
            Console.WriteLine("Invalid option!");
            break;
    }
} while (op != 0);
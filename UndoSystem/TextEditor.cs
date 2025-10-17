using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UndoSystem1
{
    public class TextEditor
    {
        public TextStack History;

        public TextEditor() 
        {
            History = new TextStack();
        }

        public void TypeText(string text)
        {
            History.PushText(text);
        }

        public void UndoText()
        {
            string text = History.PopText();
            if (text == null)
            {
                return;
            }
            else
            {
                Console.WriteLine("Undo: "+ text);
            }
        }

        public void ShowHistory()
        {
            Console.WriteLine("Your History:");
            History.ShowStack();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UndoSystem2
{
    public class TextStack
    {
        public Text Top { get; set; }
        public int Counter { get; set; }

        public TextStack()
        {
            Top = null;
            Counter = 0;
        }

        public void PushText(Text text)
        {
            if (Counter == 10)
            {
                Console.WriteLine("Threshold has been met! Can't hold anymore texts");
            }
            else if (IsEmptyStack())
            {
                Top = text;
                Counter++;
            }
            else
            {
                text.Next = Top;
                Top = text;
                Counter++;
            }
        }

        public void PopText()
        {
            if (IsEmptyStack())
            {
                Console.WriteLine("There is nothing left to undo!");
            }
            else
            {
                Console.WriteLine("Undo: " + Top.ToString());
                Top = Top.Next;
                Counter--;
            }
        }

        public bool IsEmptyStack()
        {
            if (Top == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void ShowStack()
        {
            if (IsEmptyStack())
            {
                Console.WriteLine("Your history is empty!");
            }
            else
            {
                Text aux = Top;
                Console.WriteLine("Your history:");
                while (aux != null)
                {
                    Console.WriteLine(aux.Content.ToString());
                    aux = aux.Next;
                }
            }
        }
    }
}

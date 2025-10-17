using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UndoSystem1
{
    public class TextStack
    {
        public string[] Texts {  get; set; }
        public int Top {  get; set; }

        public TextStack()
        {
            Texts = new string[10];
            Top = 0;
        }

        public void PushText(string item)
        {
            if (IsFullStack())
            {
                Console.WriteLine("Threshold has been met! Can't hold anymore texts");
            }
            else if (IsEmptyStack())
            {
                Texts[Top] = item;
            }
            else
            {
                Top++;
                Texts[Top] = item;
            }
        }

        public string PopText()
        {
            string aux = null;
            if (IsEmptyStack())
            {
                Console.WriteLine("There is nothing left to undo!");
            }
            else if (Top == 0)
            {
                aux = Texts[Top];
                Texts[Top] = null;
            }
            else
            {
                aux = Texts[Top];
                Top--;
            }
            return aux;
        }

        public string TopText()
        {
            return Texts[Top];
        }

        public bool IsEmptyStack()
        {
            if (TopText() == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsFullStack()
        {
            if (Top == 9)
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
                for (int i = Top; i > -1; i--)
                {
                    Console.WriteLine(Texts[i]);
                }
            }
        }
    }
}

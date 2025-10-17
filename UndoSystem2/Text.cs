using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UndoSystem2
{
    public class Text
    {
        public string Content { get; set; }
        public Text Next { get; set; }

        public Text()
        {
            Next = null;
        }

        public override string ToString()
        {
            return Content;
        }
    }
}

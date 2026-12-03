using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract_11.Models
{
    public class DocumentAccessProxy
    {

        public static bool CheckDoc(string role,string name)
        {
            if (name.Contains(".md") && role== "«Редактор»")
            {
                return true;
            }
            if (name.Contains(".md"))
                return false;
            return true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppX
{
    internal class model
    {
        public string m_Name_exam;
        public int m_mark;

        public void add(string Name_exam, int mark)
        {
            m_Name_exam = Name_exam;
            m_mark = mark;
        }
    }
}

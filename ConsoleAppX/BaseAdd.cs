using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppX
{
    internal class BaseAdd
    {
        public int m_id;
        public string m_name;
        public int m_age;

        public void add(int id, string name, int age)
        {
            m_id = id;
            m_name = name;
            m_age = age;
        }
        public void print()
        {
            Console.WriteLine("id   : " + m_id);
            Console.WriteLine("Name : " + m_name);
            Console.WriteLine("Age  : " + m_age);
        }
    }
}

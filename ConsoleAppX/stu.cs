using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppX
{
    internal class stu : BaseAdd
    {
         model[] stuednt = new model[3];
        
        public stu()
        {
            for (int i = 0; i < stuednt.Length; i++)
            {
                stuednt[i] = new model();
            }
        }
        public void add(int number_exma ,model M,int id, string name , int age)
        {
            base.add(id, name, age);
            stuednt[number_exma] = M;
        }
        public void print()
        {
            base.print();
            for (int i = 0; i < stuednt.Length; i++)
            {
                    Console.WriteLine("Exam : "+stuednt[i].m_Name_exam);
                    Console.WriteLine("Mark : " + stuednt[i].m_mark + "/100");
            }
        }
        public void add_mult (int number_exma, model[] M, int id, string name, int age)
        {
            base.add(id, name, age);
            for (int i = 0; i < stuednt.Length; i++)
            {
                stuednt[i] = M[i];
            }
        }
    }
}

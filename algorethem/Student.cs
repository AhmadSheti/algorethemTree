using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using algorethemTree;

namespace algorethem
{
    internal class Student
    {
        public int Id;
        public string FullName;
        public string City;
        public double Exam1;
        public double Exam2;
        public double Average;
        public Grade Grade;

        public void CalculateResult()
        {
          
            Average = (Exam1 + Exam2) / 2;

            if (Average < 50)
                Grade = Grade.Fail;
            else if (Average < 70)
                Grade = Grade.Good;
            else if (Average < 85)
                Grade = Grade.Very_Good;
            else
                Grade = Grade.Excellent;
        }
    }
}


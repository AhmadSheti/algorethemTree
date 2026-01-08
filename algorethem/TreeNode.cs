using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algorethem
{
    // عقدة الشجرة
    internal class TreeNode
    {
        public Student Data;
        public TreeNode Left;
        public TreeNode Right;

        public TreeNode(Student student)
        {
            Data = student;
        }
    }
}

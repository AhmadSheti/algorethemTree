
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algorethem
{
    internal class BinaryTree
    {
        private TreeNode root;
        //( إضافة طالب (حسب الرقم

        public void Insert(Student student)
        {
            root = InsertRec(root, student);
        }

        private TreeNode InsertRec(TreeNode node, Student student)
        {
            if (node == null)
                return new TreeNode(student);

            if (student.Id < node.Data.Id)
                node.Left = InsertRec(node.Left, student);
            else
                node.Right = InsertRec(node.Right, student);

            return node;
        }
        // عرض جميع الطلاب (InOrder) 


        public void Display()
        {
            DisplayRec(root);
        }

        private void DisplayRec(TreeNode node)
        {
            if (node == null)
                return;

            DisplayRec(node.Left);
            Console.WriteLine($"{node.Data.Id} - {node.Data.FullName} - {node.Data.Average} - {node.Data.Grade}");
            DisplayRec(node.Right);
        }


        // عرض الطلبة الذين محصلتهم > 85 
        public void DisplayExcellent()
        {
            DisplayExcellentRec(root);
        }

        private void DisplayExcellentRec(TreeNode node)
        {
            if (node == null)
                return;

            DisplayExcellentRec(node.Left);

            if (node.Data.Average > 85)
                Console.WriteLine($"{node.Data.FullName} - {node.Data.Average}");

            DisplayExcellentRec(node.Right);
        }


        public void Delete(int id)
        {
            root = DeleteRec(root, id);
        }

        private TreeNode DeleteRec(TreeNode node, int id)
        {
            if (node == null)
                return null;

            if (id < node.Data.Id)
                node.Left = DeleteRec(node.Left, id);
            else if (id > node.Data.Id)
                node.Right = DeleteRec(node.Right, id);
            else
            {
                // حالة عقدة بدون أبناء
                if (node.Left == null && node.Right == null)
                    return null;

                // عقدة بابن واحد
                if (node.Left == null)
                    return node.Right;
                if (node.Right == null)
                    return node.Left;

                // عقدة بابنين
                TreeNode min = FindMin(node.Right);
                node.Data = min.Data;
                node.Right = DeleteRec(node.Right, min.Data.Id);
            }

            return node;
        }

        private TreeNode FindMin(TreeNode node)
        {
            while (node.Left != null)
                node = node.Left;

            return node;
        }
    }

}

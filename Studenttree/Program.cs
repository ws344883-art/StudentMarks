using System;

namespace AlgorithmsAssignment
{
    enum Grade
    {
        Fail,
        Good,
        VeryGood,
        Excellent
    }

    class Student
    {
        public int Id;
        public string FULLName;
        public string Country;
        public double Exam1;
        public double Exam2;
        public bool HasAttendance; //هل لديه حضور؟
        public double Average;
        public Grade Grade;

        public void CalculateResult()
        {
            Average = (Exam1 + Exam2) / 2;

            if (Average < 60) Grade = Grade.Fail;
            else if (Average <= 70) Grade = Grade.Good;
            else if (Average <= 80) Grade = Grade.VeryGood;
            else Grade = Grade.Excellent;
        }
    }

    // Tree Node
    class TreeNode
    {
        public Student Data;
        public TreeNode Left;
        public TreeNode Right;

        public TreeNode(Student student)
        {
            Data = student;
            Left = Right = null;
        }
    }

    // Binary Search Tree
    class StudentTree
    {
        public TreeNode Root;

        // Insert by ID
        public void Insert(Student s)
        {
            Root = InsertRec(Root, s);
        }

        private TreeNode InsertRec(TreeNode root, Student s)
        {
            if (root == null)
                return new TreeNode(s);

            if (s.Id < root.Data.Id)
                root.Left = InsertRec(root.Left, s);
            else
                root.Right = InsertRec(root.Right, s);

            return root;
        }

        // Delete by ID
        public void Delete(int id)
        {
            Root = DeleteRec(Root, id);
        }

        private TreeNode DeleteRec(TreeNode root, int id)
        {
            if (root == null) return null;

            if (id < root.Data.Id)
                root.Left = DeleteRec(root.Left, id);
            else if (id > root.Data.Id)
                root.Right = DeleteRec(root.Right, id);
            else
            {
                // Node with one child or no child
                if (root.Left == null)
                    return root.Right;
                else if (root.Right == null)
                    return root.Left;

                // Node with two children
                TreeNode minNode = FindMin(root.Right);
                root.Data = minNode.Data;
                root.Right = DeleteRec(root.Right, minNode.Data.Id);
            }
            return root;
        }

        private TreeNode FindMin(TreeNode node)
        {
            while (node.Left != null)
                node = node.Left;
            return node;
        }

        // Print all students
        public void PrintAll(TreeNode root)
        {
            if (root == null) return;

            PrintAll(root.Left);
            PrintStudent(root.Data);
            PrintAll(root.Right);
        }

        // Print students with Average > 85
        public void PrintExcellent(TreeNode root)
        {
            if (root == null) return;

            PrintExcellent(root.Left);

            if (root.Data.Average > 85)
                PrintStudent(root.Data);

            PrintExcellent(root.Right);
        }

        private void PrintStudent(Student s)
        {
            Console.WriteLine($"{s.Id} - {s.FULLName} - {s.Country} - {s.Average} - {s.Grade}");
        }
    }

    class Program
    {
        static StudentTree tree = new StudentTree();

        static void Main(string[] args)
        {
            int choice;
            do
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1 - Add Student");
                Console.WriteLine("2 - Show Students Average > 85");
                Console.WriteLine("3 - Delete Student By ID");
                Console.WriteLine("4 - Show All Students");
                Console.WriteLine("0 - Exit");
                Console.Write("Choose: ");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddStudent();
                        break;
                    case 2:
                        Console.WriteLine("\nStudents with Average > 85:");
                        tree.PrintExcellent(tree.Root);
                        break;
                    case 3:
                        DeleteStudent();
                        break;
                    case 4:
                        Console.WriteLine("\nAll Students:");
                        tree.PrintAll(tree.Root);
                        break;
                }

            } while (choice != 0);
        }

        static void AddStudent()
        {
            Student s = ReadStudent();
            tree.Insert(s);
            Console.WriteLine("Student added successfully.");
        }

        static void DeleteStudent()
        {
            Console.Write("Enter Student ID to delete: ");
            int id = int.Parse(Console.ReadLine());
            tree.Delete(id);
            Console.WriteLine("Delete operation completed.");
        }

        static Student ReadStudent()
        {
            Student s = new Student();

            Console.Write("Student ID: ");
            s.Id = int.Parse(Console.ReadLine());

            Console.Write("Student Name: ");
            s.FULLName = Console.ReadLine();

            Console.Write("Country: ");
            s.Country = Console.ReadLine();

            Console.Write("Exam 1 mark: ");
            s.Exam1 = double.Parse(Console.ReadLine());

            Console.Write("Exam 2 mark: ");
            s.Exam2 = double.Parse(Console.ReadLine());

            Console.Write("Has attendance? (true/false): ");
            s.HasAttendance = bool.Parse(Console.ReadLine());

            if (!s.HasAttendance)
            {
                s.Exam1 = 0;
                s.Exam2 = 0;
            }

            s.CalculateResult();
            return s;
        }
    }
}

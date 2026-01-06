using System;

namespace AlgorithmsAssignment
{
    // Grade enumeration
    enum Grade
    {
        Fail,
        Good,
        VeryGood,
        Excellent
    }

    // Student class
    class Student
    {
        public int Id;
        public string FULLName;
        public string Country;
        public double Exam1;
        public double Exam2;
        public bool HasAttendance;
        public double Average;
        public Grade Grade;

        public void CalculateResult()
        {
            Average = (Exam1 + Exam2) / 2;

            if (Average < 60) Grade = Grade.Fail;
            else if (Average >= 60 && Average <= 70) Grade = Grade.Good;
            else if (Average > 70 && Average <= 80) Grade = Grade.VeryGood;
            else Grade = Grade.Excellent;
        }
    }

    // Doubly Linked List Node
    class Node
    {
        public Student Data;
        public Node Next;
        public Node Prev;

        public Node(Student student)
        {
            Data = student;
            Next = null;
            Prev = null;
        }
    }

    // Doubly Linked List
    class DoublyLinkedList
    {
        public Node Head;
        public Node Tail;

        // Add at the end
        public void AddLast(Student student)
        {
            Node newNode = new Node(student);

            if (Head == null)
            {
                Head = Tail = newNode;
            }
            else
            {
                Tail.Next = newNode;
                newNode.Prev = Tail;
                Tail = newNode;
            }
        }

        // Add at the beginning
        public void AddFirst(Student student)
        {
            Node newNode = new Node(student);

            if (Head == null)
            {
                Head = Tail = newNode;
            }
            else
            {
                newNode.Next = Head;
                Head.Prev = newNode;
                Head = newNode;
            }
        }
        // Recursive search by name
        public void RecursiveSearchByName(Node current, string name)
        {
            if (current == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            if (current.Data.FULLName == name)
            {
                PrintStudent(current.Data);
                return;
            }

            RecursiveSearchByName(current.Next, name);
        }

        // Bubble sort by name A-Z
        public void BubbleSortByName()
        {
            if (Head == null) return;

            bool swapped;
            do
            {
                swapped = false;
                Node current = Head;

                while (current.Next != null)
                {
                    if (string.Compare(current.Data.FULLName, current.Next.Data.FULLName) > 0)
                    {
                        SwapData(current, current.Next);
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

        // Bubble sort by average (ascending)
        public void BubbleSortByAverage()
        {
            if (Head == null) return;

            bool swapped;
            do
            {
                swapped = false;
                Node current = Head;

                while (current.Next != null)
                {
                    if (current.Data.Average > current.Next.Data.Average)
                    {
                        SwapData(current, current.Next);
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

        // Swap student data
        private void SwapData(Node a, Node b)
        {
            Student temp = a.Data;
            a.Data = b.Data;
            b.Data = temp;
        }

        // Print all students
        public void PrintAll()
        {
            Node current = Head;
            while (current != null)
            {
                PrintStudent(current.Data);
                current = current.Next;
            }
        }

        public void PrintStudent(Student s)
        {
            Console.WriteLine($"{s.Id} - {s.FULLName} - {s.Country} - {s.Average} - {s.Grade}");
        }
    }

    class Program
    {
        static DoublyLinkedList list = new DoublyLinkedList();

        static void Main(string[] args)
        {
            int choice;
            do
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1 - Add Student");
                Console.WriteLine("2 - Sort Students");
                Console.WriteLine("3 - Search by Exam Mark");
                Console.WriteLine("4 - Show All Students");
                Console.WriteLine("0 - Exit");
                Console.Write("Choose: ");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddStudentMenu();
                        break;                 
                    case 2:
                        SortMenu();
                        break;
                    case 3:
                        SearchByExamMenu();
                        break;
                    case 4:
                        list.PrintAll();
                        break;
                }

            } while (choice != 0);
        }

        static void AddStudentMenu()
        {
            Student s = ReadStudent();
            Console.Write("Add at (1) Beginning or (2) End? ");
            int pos = int.Parse(Console.ReadLine());

            if (pos == 1)
                list.AddFirst(s);
            else
                list.AddLast(s);
            
        }

       
        static void SortMenu()
        {
            Console.WriteLine("1 - Sort by Name A-Z");
            Console.WriteLine("2 - Sort by Average (Ascending)");
            Console.Write("Choose: ");
            int c = int.Parse(Console.ReadLine());

            if (c == 1)
            {
                list.BubbleSortByName();
                Console.WriteLine("\nStudents sorted by Name (A-Z):");
            }
            else if (c == 2)
            {
                list.BubbleSortByAverage();
                Console.WriteLine("\nStudents sorted by Average (Ascending):");
            }
            else
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            // Show result immediately after sorting
            list.PrintAll();
        }


        static void SearchByExamMenu()
        {
            Console.Write("Enter exam mark to search for: ");
            double mark = double.Parse(Console.ReadLine());

            bool found = false;
            Console.WriteLine("\nSearch results:");

            RecursiveSearchByExam(list.Head, mark, ref found);

            if (!found)
                Console.WriteLine("No student found with this exam mark.");
        }

        // Recursive search by mark
        static void RecursiveSearchByExam(Node current, double mark, ref bool found)
        {
            // Base Case
            if (current == null)
                return;

            // Check Exam1 or Exam2
            if (current.Data.Exam1 == mark || current.Data.Exam2 == mark)
            {
                list.PrintStudent(current.Data);
                found = true;
            }

            // Recursive Call
            RecursiveSearchByExam(current.Next, mark, ref found);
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

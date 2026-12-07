using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Lab14_Variant6
{
  
    [Serializable]
    public class Student
    {
        private string _lastName;
        private string _group;
        private string _studyForm;
        private double _averageScore;

        private double _test;

        public string LastName
        {
            get => _lastName;
            set => _lastName = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Прізвище не може бути порожнім") : value;
        }

        public string Group
        {
            get => _group;
            set => _group = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Група не може бути порожньою") : value;
        }

        public string StudyForm
        {
            get => _studyForm;
            set => _studyForm = value;
        }

        public double AverageScore
        {
            get => _averageScore;
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentOutOfRangeException("Середній бал має бути в межах від 0 до 100");

                _averageScore = value;

               
                if (_studyForm == "Платна" && _averageScore > 98)
                {
                    _studyForm = "За рахунок іменної стипендії";
                }
            }
        }

        public Student() { }

        public Student(string lastName, string group, string studyForm, double score)
        {
            LastName = lastName;
            Group = group;
            StudyForm = studyForm;
            AverageScore = score; 
        }

        public override string ToString()
        {
            return $"{LastName,-15} | {Group,-7} | {AverageScore,6:F1} | {StudyForm}";
        }
    }
  
    [Serializable]
    public class StudentCollection
    {
        private List<Student> _students = new List<Student>();

        public void AddStudent(Student student) => _students.Add(student);

        public void DisplayAll()
        {
            Console.WriteLine("\nСписок усіх студентів:");
            Console.WriteLine(new string('-', 55));
            _students.ForEach(s => Console.WriteLine(s));
        }

      
        public void SortAndDisplayByGroups()
        {
            var sorted = _students
                .OrderByDescending(s => s.AverageScore)
                .GroupBy(s => s.Group);

            Console.WriteLine("\nСтуденти, відсортовані за балом у розрізі груп:");
            foreach (var group in sorted)
            {
                Console.WriteLine($"--- Група: {group.Key} ---");
                foreach (var st in group) Console.WriteLine(st);
            }
        }

       
        public void SaveToFile(string fileName)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(fileName, JsonSerializer.Serialize(this, options));
            Console.WriteLine($"\nКолекцію успішно збережено у файл: {fileName}");
        }

      
        public static StudentCollection LoadFromFile(string fileName)
        {
            if (!File.Exists(fileName)) return new StudentCollection();
            return JsonSerializer.Deserialize<StudentCollection>(File.ReadAllText(fileName)) ?? new StudentCollection();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string dataFile = "students_data.dat";

            try
            {
                StudentCollection myFaculty = new StudentCollection();

                
                myFaculty.AddStudent(new Student("Іваненко", "КН-21", "Платна", 99.5));
                myFaculty.AddStudent(new Student("Петренко", "КН-22", "Бюджет", 85.0));
                myFaculty.AddStudent(new Student("Сидоренко", "КН-21", "Платна", 75.2));
                myFaculty.AddStudent(new Student("Коваль", "КН-22", "Платна", 98.5));
                myFaculty.AddStudent(new Student("Мороз", "КН-21", "Бюджет", 92.0));

                myFaculty.DisplayAll();

              
                myFaculty.SaveToFile(dataFile);

               
                Console.WriteLine("\nЗчитування даних з файлу...");
                StudentCollection restoredData = StudentCollection.LoadFromFile(dataFile);

               
                restoredData.SortAndDisplayByGroups();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
    
}
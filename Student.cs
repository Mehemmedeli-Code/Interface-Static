using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__Static
{
    internal class Student: ICodeAcademy
    {
        public static int count = 0;

        public int Id { get; private set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string CodeEmail { get => throw new NotImplementedException();
            set => throw new NotImplementedException(); }

        public Student(string name, string surname)
        {
            count++;
            Id = count;
            Name = name;
            Surname = surname;
            GenerateEmail();
        }

        public void GenerateEmail()
        {
            Email = $"{Name.ToLower()}.{Surname.ToLower()}{Id}@code.edu.az";
        }

        public override string ToString()
        {
            return $"Id: {Id}\nName: {Name}\nSurname: {Surname}\nEmail: {Email}";
        }
        public static bool CheckName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            if (name.Length < 3 || name.Length > 25)
                return false;

            foreach (char c in name)
            {
                if (!char.IsLetter(c))
                    return false;
            }

            return true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Athletes
{
    class Athlete
    {
        public int ListNumber { get; set; }
        public String Surname { get; set; }
        public String Nationality { get; set; }
        public String Gender { get; set; }
        public double Weight { get; set; }
        public int Age { get; set; }

        public Athlete(int listNumber, String surname, String nationality, String gender, double weight, int age)
        {
            ListNumber = listNumber;
            Surname = surname;
            Nationality = nationality;
            Gender = gender;
            Weight = weight;
            Age = age;
        }

        public override string ToString()
        {
            return $"No. {ListNumber} | Surname: {Surname} | Nationality: {Nationality} | Gender: {Gender} | Weight: {Weight} kg | Age: {Age}\n";
        }
    }
}

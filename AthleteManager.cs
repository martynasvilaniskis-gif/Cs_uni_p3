using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Athletes
{
    class AthleteManager
    {

        List<Athlete> athletes = new List<Athlete>();

            /// <summary>
            /// Method to add an athlete to the list
            /// </summary>
            /// <param name="athlete"> a singular athlete object </param>
        public void AddAthlete(Athlete athlete)
        {
            athletes.Add(athlete);
        }

            /// <summary>
            /// Prints all the athletes
            /// </summary>
        public void PrintAthletes()
        {
            foreach (Athlete athlete in athletes)
            {
                Console.WriteLine($" Surname: {athlete.Surname} | Nationality: {athlete.Nationality} | Gender: {athlete.Gender} | Weight: {athlete.Weight} | Age: {athlete.Age}.\n\n");
            }
        }

            /// <summary>
            /// receives index value from user, removes athlete at that placement
            /// </summary>
            /// <param name="index"> variable for place in list </param>
        public void RemoveDesiredAthlete(int index)
        {
            if (index >= 0 && index < athletes.Count)
            {
                Console.WriteLine("Athlete, successfully deleted.\n");
                athletes.RemoveAt(index);
            }
            else
            {
                Console.WriteLine("Invalid athlete number.\n");
            }
        }

            /// <summary>
            /// Searches for athletes by name and nationality, depending on input. Converts all names to lowercase
            /// </summary>
            /// <param name="searchText"> variable for user input </param>
            /// <returns> Returns whichever athlete matches searchtext </returns>
        public List<Athlete> FindAthlete(String searchText)
        {
            searchText = searchText.ToLower();

            return athletes.FindAll(athlete => athlete.Surname.ToLower().Contains(searchText) || athlete.Nationality.ToLower().Contains(searchText));
        }

        /// <summary>
        /// Method that returns the average weight of athletes of selected gender
        /// </summary>
        /// <param name="gender"> the gender property of an athlete </param>
        /// <returns> returns average weight of athletes </returns>
        public double CalcWeights(string gender)
        {
            gender = gender.ToLower();
            List<Athlete> filteredAthletes = athletes.FindAll(athlete => athlete.Gender.ToLower() == gender);

            if (filteredAthletes.Count == 0)
            {
                return 0;
            }
            return filteredAthletes.Average(athlete => athlete.Weight);
        }

        /// <summary>
        /// Sorts athletes by name in alphabetical order
        /// </summary>
        public void NameSort()
        {
            athletes.Sort((b, a) => b.Surname.CompareTo(a.Surname));
        }
    }
}

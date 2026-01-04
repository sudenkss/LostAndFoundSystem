using System;

namespace LostAndFoundApp.Models
{
    
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; } 

        public Person(string first, string last, string phone)
        {
            FirstName = first;
            LastName = last;
            Phone = phone;
        }

       
        public string FullName => $"{FirstName} {LastName} ({Phone})";
    }
}

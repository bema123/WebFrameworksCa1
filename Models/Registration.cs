using System;
using System.ComponentModel.DataAnnotations;

namespace Registration.Models;
public class Registration
{

		
		public string FirstName { get; set; } = "";

        public int Age { get; set; }

        
        public string Workshop { get; set; } = "";

        public bool RequiresLaptop { get; set; }

    public Registration(string firstName, int age, string workshop, bool requiresLaptop)
    {
        FirstName = firstName;
        Age = age;
        Workshop = workshop;
        RequiresLaptop = requiresLaptop;
    }
    
    public override string ToString()
    {
        return "First Name is - " + FirstName + 
            " age is - "  + Age +
            " Workshop is - " + Workshop + 
            " Requires Laptop - " + RequiresLaptop;
    }

}


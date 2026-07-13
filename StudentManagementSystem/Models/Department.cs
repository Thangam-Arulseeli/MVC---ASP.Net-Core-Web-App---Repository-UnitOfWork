using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

//#nullable disable
// For the specific file, we are disabling nullable reference types to avoid warnings for non-nullable properties without initializers.

namespace StudentManagementSystem.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }


        // public string DepartmentName { get; set; } // Non-nullable property  

        //public string DepartmentName { get; set; } = string.Empty; // Non-nullable property with default value

        //public string DepartmentName { get; set; } = ""; // Non-nullable property with default value

        //public string DepartmentName { get; set; } = null!; // Non-nullable property with null-forgiving operator for Entity Framework Core (EF Core) scenarios.
        // This removes the warning but does not initialize the property.
        // If you forget to assign it later, you can still get a NullReferenceException                                                  

        //public string? DepartmentName { get; set; } // Nullable property (C# 8 feature) 

        //public string DepartmentName { get; set; } // Initialise through constructor (C# 9 feature)
        //public Department()
        //{
        //    DepartmentName = "Unknown";
        //}


        [StringLength(30, MinimumLength = 3,
                 ErrorMessage = "Student Name must be between 3 and 30 characters.")]
        //  [StringLength(30, ErrorMessage = "Maximum allowed length is 30 characters.")]
        [Required]
        public required string DepartmentName { get; set; } // Non-nullable property with required modifier (C# 11 feature)

        ///Navigation property for related students
        public ICollection<Student> Students { get; set; } = new List<Student>(); 
    }

}

/*
 * 
Which option should you use?
-------------------------------
Scenario	                                                        Recommended Declaration
Property must always have a value - Initialize non-nullable value   public string StudentName { get; set; } = string.Empty;
Property is optional                                                public string? StudentName { get; set; }
Property must be supplied during object creation    	            public required string StudentName { get; set; }
Property is set later by a framework (e.g., EF Core)	            public string StudentName { get; set; } = null!;

*/


/*
Which approach should you choose?
Recommendation
----------------
Since we've been learning ASP.NET Core MVC and Web API using .NET 9, : Recommend using the following approach for your model properties:

Keep <Nullable>enable</Nullable>. in 
Use required for mandatory properties when appropriate.
Use string? only for optional fields.
Initialize non-nullable strings with string.Empty where required isn't suitable.
Reserve null! mainly for Entity Framework Core entities when the framework will populate the values.

This gives you the benefits of compile-time null checking while following practices commonly used in modern .NET applications. 

 */
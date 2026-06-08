using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Validators
{
    public class UniqueEmailAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string? email = value as string;
            if (email == null)
                return new ValidationResult("Email is required.");

            var student = (StudentDTO)validationContext.ObjectInstance;
            var context = (StudentContext)validationContext.GetService(typeof(StudentContext))!;
            if (student.ID == 0)
            {
                var existingStudent = context.Students.FirstOrDefault(s => s.Email == email);
                if (existingStudent != null)
                    return new ValidationResult("Email must be unique.");
            }
            else {
                var existingStudent = context.Students.FirstOrDefault(s => s.Email == email && s.ID != student.ID);
                if (existingStudent != null)
                    return new ValidationResult("Email must be unique.");
            }

            return ValidationResult.Success;
        }
    }
}

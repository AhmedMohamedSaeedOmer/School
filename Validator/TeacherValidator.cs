using FluentValidation;
using School.Models.Dtos;

namespace School.Validator
{
    public class TeacherValidator
    {
        
        public abstract class TeacherValidator<T> : AbstractValidator<T>
            where T : TeacherDto
        {
            
            protected TeacherValidator()
            {
                RuleFor(x => x.Name)
                     .NotEmpty().WithMessage("Full name is required.")
                    .MinimumLength(3).WithMessage("Full name must be at least 3 characters.")
                    .MaximumLength(100).WithMessage("Full name cannot exceed 100 characters.")

            .Must(name => !string.IsNullOrWhiteSpace(name) && name.Any(char.IsLetter))
            .WithMessage("Full name must contain at least one letter.");

                RuleFor(x => x.Salary)
             .GreaterThan(0m).WithMessage("Salary must be positive.")
             .LessThanOrEqualTo(1_000_000m).WithMessage("Salary is unrealistically high.");


                RuleFor(x => x.age)
            .InclusiveBetween(0, 50)
            .WithMessage("Years of experience must be between 0 and 50.");


            }
        }
    }
}

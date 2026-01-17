using FluentValidation;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace AI_Workforce_HR_Assistant.Application_Layer.Validators
{
    public class CsvFileValidator : AbstractValidator<IFormFile>
    {
        public CsvFileValidator()
        {
            RuleFor(file => file)
                .NotNull().WithMessage("File must not be null.")
                .Must(file => file.Length > 0).WithMessage("File is empty.")
                .Must(file => file.FileName.EndsWith(".csv")).WithMessage("Invalid file type. Only CSV files are allowed.")
                .MustAsync(HasValidHeaders).WithMessage("Invalid CSV format. The file must have 'Department', 'Team Name', 'Role Title', 'Grade' and 'User JD Description Context' as headers.");
        }
        private async Task<bool> HasValidHeaders(IFormFile file, CancellationToken cancellationToken)
        {
            using var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8);
            string firstLine = await reader.ReadLineAsync();
            string modifiedCSVHeaders = firstLine.Trim().ToLower();
            return firstLine != null && firstLine.Trim().ToLower() == "department,team name,role title,grade,user jd description context";
        }
    }
}

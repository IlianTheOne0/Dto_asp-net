namespace Dto_asp_net.Pages;

using Microsoft.AspNetCore.Mvc.RazorPages;

public class StudentProfileModel : PageModel
{
    public StudentProfileDto? StudentInfo { get; set; } = null;

    public void OnGet()
    {
        StudentInfo = new StudentProfileDto
        {
            StudentId = Guid.NewGuid(),
            FullName = "John Doe",
            BirthDate = new DateTime(2000, 5, 15),
            EnrollmentDateTime = new DateTime(2018, 9, 1),
            Course = 4,
            GPA = 3.75f,
            Faculty = "Computer Science",
            IsBudgetStudent = true,
            HasScholarship = false,
            IsGraduatingStudent = true
        };
    }

    public class StudentProfileDto
    {
        public Guid StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }

        public DateTime EnrollmentDateTime { get; set; }
        public int Course { get; set; }
        public double GPA { get; set; }
        public string Faculty { get; set; } = string.Empty;
        
        public bool IsBudgetStudent { get; set; }
        public bool HasScholarship { get; set; }
        public bool IsGraduatingStudent { get; set; }
    }
}

using BusinessObject.DTOs.Member;
using DataAccess.Models;

namespace BusinessObject.Mappers
{
    public static class MemberDetailMapper
    {
        public static FacultyDetailsDto? ToDto(Faculty? faculty) =>
            faculty == null
                ? null
                : new FacultyDetailsDto
                {
                    Title = faculty.Title,
                    Department = faculty.Department,
                    University = faculty.University,
                    Address = faculty.Address,
                    Phone = faculty.Phone,
                    Fax = faculty.Fax,
                    ScholarProfileUrl = faculty.ScholarProfileUrl,
                };

        public static StudentDetailsDto? ToDto(Student? student) =>
            student == null
                ? null
                : new StudentDetailsDto
                {
                    StudentType = student.StudentType,
                    Education = student.Education,
                    CurrentUniversity = student.CurrentUniversity,
                    Department = student.Department,
                };

        public static AlumnusDetailsDto? ToDto(Alumnus? alumnus) =>
            alumnus == null
                ? null
                : new AlumnusDetailsDto
                {
                    GraduationType = alumnus.GraduationType,
                    GraduationDate = alumnus.GraduationDate?.ToDateTime(TimeOnly.MinValue),
                    CurrentAffiliation = alumnus.CurrentAffiliation,
                    Education = alumnus.Education,
                };
    }
}

namespace MappingCompare.Helpers;

public static class DateTimeExtensions
{
    public static int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;
        
        // Adjust if birthday hasn't occurred yet this year
        if (today < birthDate.AddYears(age))
        {
            age--;
        }
        
        return age;
    }
}

using MappingCompare.Helpers;

namespace MappingCompare.Models;

public class PersonDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Email { get; set; } = string.Empty;
    public AddressDto Address { get; set; } = new();
    public List<string> PhoneNumbers { get; set; } = new();
    
    // Constructor for Facet-style mapping
    public PersonDto() { }
    
    public PersonDto(Person person)
    {
        Id = person.Id;
        FullName = $"{person.FirstName} {person.LastName}";
        Age = DateTimeExtensions.CalculateAge(person.BirthDate);
        Email = person.Email;
        Address = new AddressDto(person.Address);
        PhoneNumbers = new List<string>(person.PhoneNumbers);
    }
}

public class AddressDto
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    
    public AddressDto() { }
    
    public AddressDto(Address address)
    {
        Street = address.Street;
        City = address.City;
        State = address.State;
        ZipCode = address.ZipCode;
        Country = address.Country;
    }
}

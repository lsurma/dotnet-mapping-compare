using BenchmarkDotNet.Running;
using MappingCompare.Benchmarks;
using MappingCompare.Models;
using MappingCompare.Helpers;
using Mapster;

namespace MappingCompare;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=================================================");
        Console.WriteLine("   .NET 10 Mapping Solutions Comparison");
        Console.WriteLine("=================================================\n");

        // Create sample data
        var person = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            BirthDate = new DateTime(1990, 5, 15),
            Email = "john.doe@example.com",
            Address = new Address
            {
                Street = "123 Main Street",
                City = "New York",
                State = "NY",
                ZipCode = "10001",
                Country = "USA"
            },
            PhoneNumbers = new List<string> { "555-1234", "555-5678" }
        };

        Console.WriteLine("Source Person:");
        Console.WriteLine($"  Name: {person.FirstName} {person.LastName}");
        Console.WriteLine($"  Birth Date: {person.BirthDate:yyyy-MM-dd}");
        Console.WriteLine($"  Email: {person.Email}");
        Console.WriteLine($"  Address: {person.Address.Street}, {person.Address.City}, {person.Address.State} {person.Address.ZipCode}");
        Console.WriteLine();

        // 1. AutoMapper
        Console.WriteLine("--- AutoMapper ---");
        var autoMapperConfigExpression = new AutoMapper.MapperConfigurationExpression();
        autoMapperConfigExpression.CreateMap<Person, PersonDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
            .ForMember(dest => dest.Age, opt => opt.MapFrom(src => DateTimeExtensions.CalculateAge(src.BirthDate)));
        autoMapperConfigExpression.CreateMap<Address, AddressDto>();
        
        var autoMapperConfig = new AutoMapper.MapperConfiguration(autoMapperConfigExpression);
        var autoMapper = autoMapperConfig.CreateMapper();
        var autoMapperDto = autoMapper.Map<PersonDto>(person);
        PrintPersonDto(autoMapperDto);

        // 2. Mapster
        Console.WriteLine("--- Mapster ---");
        Mapster.TypeAdapterConfig<Person, PersonDto>.NewConfig()
            .Map(dest => dest.FullName, src => $"{src.FirstName} {src.LastName}")
            .Map(dest => dest.Age, src => DateTimeExtensions.CalculateAge(src.BirthDate));
        var mapsterDto = person.Adapt<PersonDto>();
        PrintPersonDto(mapsterDto);

        // 3. Facet
        Console.WriteLine("--- Facet ---");
        var facetDto = new PersonDto(person);
        PrintPersonDto(facetDto);

        Console.WriteLine("\n=================================================");
        Console.WriteLine("Running Performance Benchmarks...");
        Console.WriteLine("=================================================\n");

        // Check if running in benchmark mode
        if (args.Length > 0 && args[0] == "--benchmark")
        {
            BenchmarkRunner.Run<MappingBenchmarks>();
        }
        else
        {
            Console.WriteLine("To run detailed benchmarks, use: dotnet run --configuration Release -- --benchmark");
            Console.WriteLine("\nBasic performance comparison completed!");
        }
    }

    static void PrintPersonDto(PersonDto dto)
    {
        Console.WriteLine($"  ID: {dto.Id}");
        Console.WriteLine($"  Full Name: {dto.FullName}");
        Console.WriteLine($"  Age: {dto.Age}");
        Console.WriteLine($"  Email: {dto.Email}");
        Console.WriteLine($"  Address: {dto.Address.Street}, {dto.Address.City}, {dto.Address.State} {dto.Address.ZipCode}");
        Console.WriteLine($"  Phone Numbers: {string.Join(", ", dto.PhoneNumbers)}");
        Console.WriteLine();
    }
}

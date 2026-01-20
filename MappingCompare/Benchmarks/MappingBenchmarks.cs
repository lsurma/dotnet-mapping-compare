using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using MappingCompare.Models;
using MappingCompare.Helpers;
using Mapster;

namespace MappingCompare.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class MappingBenchmarks
{
    private Person _person = null!;
    private AutoMapper.IMapper _autoMapper = null!;
    
    [GlobalSetup]
    public void Setup()
    {
        // Create test data
        _person = new Person
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            BirthDate = new DateTime(1990, 1, 1),
            Email = "john.doe@example.com",
            Address = new Address
            {
                Street = "123 Main St",
                City = "New York",
                State = "NY",
                ZipCode = "10001",
                Country = "USA"
            },
            PhoneNumbers = new List<string> { "555-1234", "555-5678" }
        };

        // Configure AutoMapper
        var configExpression = new AutoMapper.MapperConfigurationExpression();
        configExpression.CreateMap<Person, PersonDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
            .ForMember(dest => dest.Age, opt => opt.MapFrom(src => DateTimeExtensions.CalculateAge(src.BirthDate)));
        configExpression.CreateMap<Address, AddressDto>();
        
        var config = new AutoMapper.MapperConfiguration(configExpression);
        _autoMapper = config.CreateMapper();

        // Configure Mapster
        Mapster.TypeAdapterConfig<Person, PersonDto>.NewConfig()
            .Map(dest => dest.FullName, src => $"{src.FirstName} {src.LastName}")
            .Map(dest => dest.Age, src => DateTimeExtensions.CalculateAge(src.BirthDate));
        
        // Facet uses constructor-based mapping in this demo
    }

    [Benchmark]
    public PersonDto AutoMapper_Map()
    {
        return _autoMapper.Map<PersonDto>(_person);
    }

    [Benchmark]
    public PersonDto Mapster_Map()
    {
        return _person.Adapt<PersonDto>();
    }

    [Benchmark]
    public PersonDto Facet_Map()
    {
        return new PersonDto(_person);
    }
}

using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using StockFlow.Application.Mappings;

namespace StockFlow.Tests.Unit;

public static class TestMapperFactory
{
    public static IMapper Create()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance);
        return config.CreateMapper();
    }
}


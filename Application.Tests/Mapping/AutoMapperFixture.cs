using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Application.Mapping;

namespace Application.Tests.Mapping;

public static class AutoMapperFixture
{
    public static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ProductProfile>();
            cfg.AddProfile<ItemProfile>();
        });

        config.AssertConfigurationIsValid();

        return config.CreateMapper();
    }
}
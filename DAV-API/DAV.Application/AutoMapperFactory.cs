using AutoMapper;

namespace DAV.Application;

public static class AutoMapperFactory
{
    public static IMapper Create(Profile profile)
    {
        var mappingConfig = new MapperConfiguration(mc =>
        {
            mc.AddProfile(profile);
        });

        return mappingConfig.CreateMapper();
    }
}
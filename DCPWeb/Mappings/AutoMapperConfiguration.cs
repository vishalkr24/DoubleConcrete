using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DCPWeb.Mappings
{
    public static class AutoMapperConfiguration
    {
        public static MapperConfiguration InitializeAutoMapper()
        {
            MapperConfiguration config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new DomainToViewModelMappingProfile());//mapping between Web and Business layer objects
                cfg.AddProfile(new ViewModelToDomainMappingProfile());
            });

            return config;
        }
    }
}
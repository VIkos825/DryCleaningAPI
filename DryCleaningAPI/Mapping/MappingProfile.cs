using AutoMapper;
using DryCleaningApi.Models;
using DryCleaningAPI.DTOs;

namespace DryCleaningAPI.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Client
        CreateMap<Client, ClientDto>();
        CreateMap<CreateClientDto, Client>();
        CreateMap<UpdateClientDto, Client>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Service
        CreateMap<Service, ServiceDto>();
        CreateMap<CreateServiceDto, Service>();
        CreateMap<UpdateServiceDto, Service>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Order
        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client.FullName))
            .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service.Name));
        CreateMap<CreateOrderDto, Order>();
        CreateMap<UpdateOrderDto, Order>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
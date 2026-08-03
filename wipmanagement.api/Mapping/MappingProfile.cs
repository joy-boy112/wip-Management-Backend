using AutoMapper;
using wipmanagement.api.DTOs;
using wipmanagement.api.Models;

namespace wipmanagement.api.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDto>().ReverseMap();
            CreateMap<EmployeeCreateDto, Employee>();
            CreateMap<EmployeeRegisterRequest, Employee>();
            CreateMap<Employee, EmployeeResponse>();

            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<ProductCreateDto, Product>();

            CreateMap<Warehouse, WarehouseDto>().ReverseMap();
            CreateMap<Rack, RackDto>().ReverseMap();

            CreateMap<WipInventory, WipInventoryDto>().ReverseMap();
            CreateMap<CheckIn, CheckInDto>().ReverseMap();
            CreateMap<CheckOut, CheckOutDto>().ReverseMap();

            CreateMap<NotificationCreateDto, Notification>();
            CreateMap<Notification, NotificationResponseDto>();

            CreateMap<PredictionCreateDto, Prediction>();
            CreateMap<Prediction, PredictionResponseDto>();

            CreateMap<ReportCreateDto, Report>();
            CreateMap<Report, ReportResponseDto>();

            // New report mapping
            CreateMap<CheckIn, TransactionReportDetailDto>()
                .ForMember(dest => dest.TransactionId, opt => opt.MapFrom(src => src.CheckInId))
                .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.Timestamp))
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.Name))
                .ForMember(dest => dest.EmployeeCode, opt => opt.MapFrom(src => src.Employee.EmployeeCode))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.WipInventory.Product.Name))
                .ForMember(dest => dest.ProductCode, opt => opt.MapFrom(src => src.WipInventory.Product.ProductCode))
                .ForMember(dest => dest.Warehouse, opt => opt.MapFrom(src => src.WipInventory.Rack.Warehouse.Name))
                .ForMember(dest => dest.RackCode, opt => opt.MapFrom(src => src.WipInventory.Rack.RackCode))
                .ForMember(dest => dest.TransactionType, opt => opt.MapFrom(src => "CheckIn"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Completed"));

            CreateMap<CheckOut, TransactionReportDetailDto>()
                .ForMember(dest => dest.TransactionId, opt => opt.MapFrom(src => src.CheckOutId))
                .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.Timestamp))
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.Name))
                .ForMember(dest => dest.EmployeeCode, opt => opt.MapFrom(src => src.Employee.EmployeeCode))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.WipInventory.Product.Name))
                .ForMember(dest => dest.ProductCode, opt => opt.MapFrom(src => src.WipInventory.Product.ProductCode))
                .ForMember(dest => dest.Warehouse, opt => opt.MapFrom(src => src.WipInventory.Rack.Warehouse.Name))
                .ForMember(dest => dest.RackCode, opt => opt.MapFrom(src => src.WipInventory.Rack.RackCode))
                .ForMember(dest => dest.TransactionType, opt => opt.MapFrom(src => "CheckOut"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));
        }
    }
}

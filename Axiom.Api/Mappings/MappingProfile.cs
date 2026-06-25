using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Shared.Models;

namespace Axiom.Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<AccountingAccount, AccountingAccountDto>().ReverseMap();
        CreateMap<AccountingPeriod, AccountingPeriodsDto>()
            .ReverseMap()
            .ForMember(dest => dest.ClosedAt, opt => opt.Ignore())
            .ForMember(dest => dest.ClosedByUserId, opt => opt.Ignore());
        CreateMap<AccountPeriodBalance, AccountPeriodBalanceDto>().ReverseMap();
        CreateMap<ApplicationRole, ApplicationRoleDto>().ReverseMap();
        CreateMap<ApplicationUser, ApplicationUserDto>().ReverseMap();
        CreateMap<Client, ClientDto>().ReverseMap();
        CreateMap<Company, CompanyDto>().ReverseMap();
        CreateMap<Country, CountryDto>().ReverseMap();
        CreateMap<Currency, CurrencyDto>().ReverseMap();
        CreateMap<Document, DocumentDto>().ReverseMap();
        CreateMap<DocumentAccountDetail, DocumentAccountDetailDto>().ReverseMap();
        CreateMap<DocumentItem, DocumentItemDto>().ReverseMap();
        CreateMap<DocumentType, DocumentTypeDto>().ReverseMap();
        CreateMap<DocumentTypeModuleEffect, DocumentTypeModuleEffectDto>().ReverseMap();
        CreateMap<ExchangeRate, ExchangeRateDto>().ReverseMap();
        CreateMap<JournalEntry, JournalEntryDto>().ReverseMap();
        CreateMap<JournalEntryLine, JournalEntryLineDto>().ReverseMap();
        CreateMap<LogEntry, LogEntryDto>().ReverseMap();
        CreateMap<PriceList, PriceListDto>().ReverseMap();
        CreateMap<PriceListItem, PriceListItemDto>().ReverseMap();
        CreateMap<Product, ProductDto>().ReverseMap();
        CreateMap<ProductStandardCost, ProductStandardCostDto>().ReverseMap();
        CreateMap<UserCompanyRole, UserCompanyRoleDto>().ReverseMap();
        CreateMap<Vendor, VendorDto>().ReverseMap();
        CreateMap<Warehouse, WarehouseDto>().ReverseMap();
    }
}
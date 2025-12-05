using AutoMapper;
using _365InternDemoArchitectureNLayer.Entities;
using _365InternDemoArchitectureNLayer.Models;

namespace _365InternDemoArchitectureNLayer.MappingProfiles
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<CreateMovieRequest, Movie>()
                .ForMember(dest => dest.ID, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.Tags, opt => opt.Ignore()); // Bỏ qua Tags, sẽ xử lý thủ công

            CreateMap<UpdateMovieRequest, Movie>()
                .ForMember(dest => dest.ID, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.Tags, opt => opt.Ignore()) // Bỏ qua Tags, sẽ xử lý thủ công
                .ConvertUsing(new NullValueIgnoringConverter<UpdateMovieRequest, Movie>());

            CreateMap<CreateCategoryRequest, Category>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Movies, opt => opt.Ignore());

            CreateMap<UpdateCategoryRequest, Category>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Movies, opt => opt.Ignore());

            
            CreateMap<CreateTagRequest, Tag>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Movies, opt => opt.Ignore());

            CreateMap<UpdateTagRequest, Tag>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Movies, opt => opt.Ignore());
        }
    }
}
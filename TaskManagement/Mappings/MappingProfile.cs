using AutoMapper;
using System.Linq;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Profile,
                       opt => opt.MapFrom(src => src.Profile))
            .ForMember(dest => dest.RoleNames,
                       opt => opt.Ignore());

        CreateMap<UserProfile, UserProfileDto>();

        CreateMap<RegisterDto, User>()
            .ForMember(dest => dest.UserName,
                       opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Profile,
                       opt => opt.MapFrom(src => new UserProfile
                       {
                           FullName = src.Profile.FullName,
                       }));

        CreateMap<Project, ProjectDto>().ReverseMap();

        CreateMap<TagDto, Tag>().ReverseMap();

        CreateMap<TaskDto, TaskItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Assignments, opt => opt.Ignore())
            .ForMember(dest => dest.TaskTags, opt => opt.Ignore())
            .ReverseMap()
            .ForMember(dest => dest.TagIds, opt => opt.MapFrom(src => src.TaskTags.Select(tt => tt.TagId)));
    }
}

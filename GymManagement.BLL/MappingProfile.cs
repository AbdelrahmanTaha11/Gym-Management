
using AutoMapper;
using GymManagement.BLL.ViewModels.Member;
using GymManagement.BLL.ViewModels.Session;
using GymManagement.DAL.Models;

namespace GymManagement.BLL;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Member ==> MemberViewModel
        CreateMap<Member, MemberViewModel>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber}, {src.Address.City}"));


        // CreateSessionViewModel ===> Session

        CreateMap<CreateSessionViewModel, Session>();

        //Trainer ==> TrainerSelectViewModel

        CreateMap<Trainer, TrainerSelectViewModel>();

        //Category ==> CategorySelectViewModel
        CreateMap<Category, CategorySelectViewModel>(); 

        //Session ==> SessionViewModel

        CreateMap<Session , SessionViewModel>()
            .ForMember(dest=>dest.TrainerName , opt=>opt.MapFrom(src => src.Trainer.Name))
            .ForMember(dest=>dest.CategoryName , opt=>opt.MapFrom(src => src.Category.CategoryName));


        CreateMap<Session, UpdateSessionViewModel>();
        CreateMap<UpdateSessionViewModel, Session>();
           

    }

}

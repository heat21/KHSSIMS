using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.Auth;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Application.Dtos.SIMS.StudentRegistration;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Models.SIMS.StudentRegistration;
using DAV.Domain.Repositories;
using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Domain.Models.SIMS.Assessment;
namespace DAV.Application
{
    public class AutoMapperProfileConfiguration : Profile
    {
        public AutoMapperProfileConfiguration()
            : this("MyProfile")
        {
        }

        protected AutoMapperProfileConfiguration(string profileName)
            : base(profileName)
        {
            CreateMap<PromotionPolicyDto, PromotionPolicy>().ReverseMap();
            CreateMap<Page<PromotionPolicy>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });  
            CreateMap<ClassDto, Class>().ReverseMap();
            CreateMap<Page<Class>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });   
            CreateMap<SectionDto, Section>().ReverseMap();
            CreateMap<Page<Section>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });   CreateMap<StudentSectionDto, StudentSection>().ReverseMap();
            CreateMap<Page<StudentSection>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            }); 
            CreateMap<StudentRegistrationRequestDto, StudentCourseRegistration>().ReverseMap();
            CreateMap<Page<StudentCourseRegistration>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<CurriculumCourseDto, CurriculumCourse>().ReverseMap();
            CreateMap<Page<CurriculumCourse>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<SubjectPassMarkDto, SubjectPassMark>().ReverseMap();
            CreateMap<Page<SubjectPassMark>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<FiscalYearDto, FiscalYear>().ReverseMap();
            CreateMap<Page<FiscalYear>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<PeriodDto, Period>().ReverseMap();
            CreateMap<Page<Period>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<SemesterDto, Semester>().ReverseMap();
            CreateMap<Page<Semester>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<Domain.Models.SIMS.StudentBio.StudentBioDto, StudentBio>().ReverseMap();
            CreateMap<Page<StudentBio>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<StudentBioDocumentDto, StudentBioDocument>().ReverseMap();
            CreateMap<Page<StudentBioDocument>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<StudentReAdmissionDto, StudentReAdmission>().ReverseMap();
            CreateMap<Page<StudentReAdmission>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });      
            CreateMap<AssessmentTypeDto, AssessmentType>().ReverseMap();
            CreateMap<Page<AssessmentType>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });   
            CreateMap<AssessmentDto, Assessment>().ReverseMap();
            CreateMap<Page<Assessment>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });  
            CreateMap<TeacherDto, Teacher>().ReverseMap();
            CreateMap<Page<Teacher>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });        
            CreateMap<TeacherCourseAssignDto, TeacherCourseAssign>().ReverseMap();
            CreateMap<Page<TeacherCourseAssign>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });   
            CreateMap<StudentAssessmentScoreDto, StudentAssessmentScore>().ReverseMap();
            CreateMap<Page<StudentAssessmentScore>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<StudentRegistrationDto, Domain.Models.SIMS.StudentRegistration.StudentRegistration>().ReverseMap();
            CreateMap<Page<Domain.Models.SIMS.StudentRegistration.StudentRegistration>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<StudentWithDrawalDto, StudentWithDrawal>().ReverseMap();
            CreateMap<Page<StudentWithDrawal>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });

            CreateMap<AccidentCauseDto, AccidentCause>().ReverseMap();
            CreateMap<Page<AccidentCause>, Pagination>().BeforeMap((s, d) =>
                {
                    d.PageNumber = s.PageNumber;
                    d.PageSize = s.PageSize;
                    d.TotalPages = s.TotalPages;
                    d.TotalItems = s.TotalItems;
                });
           
            CreateMap<AccidentTypeDto, AccidentType>().ReverseMap();
            CreateMap<Page<AccidentType>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
			CreateMap<GlobalOperationLog, GlobalOperationLog>().ReverseMap();
			CreateMap<Page<GlobalOperationLog>, Pagination>().BeforeMap((s, d) =>
			{
				d.PageNumber = s.PageNumber;
				d.PageSize = s.PageSize;
				d.TotalPages = s.TotalPages;
				d.TotalItems = s.TotalItems;
			});

		
            CreateMap<ZoneDto, Zone>().ReverseMap();
            CreateMap<Page<Zone>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<WeredaDto, Wereda>().ReverseMap();
            CreateMap<Page<Wereda>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<RegionDto, Region>().ReverseMap();
            CreateMap<Page<Region>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<CountryDto, Country>().ReverseMap();
            CreateMap<Page<Country>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<KebeleDto, Kebele>().ReverseMap();
            CreateMap<Page<Kebele>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LetterRequestingRegistrationDto, LetterRequestingRegistration>().ReverseMap();
            CreateMap<Page<LetterRequestingRegistration>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LetterTemplatesDto, LetterTemplates>().ReverseMap();
            CreateMap<Page<LetterTemplates>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LetterTypeDto, LetterType>().ReverseMap();
            CreateMap<Page<LetterType>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LetterHeaderDto, LetterHeader>().ReverseMap();
            CreateMap<Page<LetterHeader>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<OwnerDto, Owner>().ReverseMap();
            CreateMap<Page<Owner>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<PaymentOrderDto, PaymentOrder>().ReverseMap();
            CreateMap<Page<PaymentOrder>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<PaymentOrderTypeDto, PaymentOrderType>().ReverseMap();
            CreateMap<Page<PaymentOrderType>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            }); 
            CreateMap<PaymentOrderDetailDto, PaymentOrderDetail>().ReverseMap();
            CreateMap<Page<PaymentOrderDetail>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
         

        }
    }

}




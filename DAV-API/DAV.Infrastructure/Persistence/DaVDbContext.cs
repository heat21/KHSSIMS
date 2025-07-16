using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Serialization;
using System.Security.Principal;
using static DAV.Infrastructure.Persistence.VMSConfiguration;
using DAV.Domain.Models.Settings;
using static DAV.Infrastructure.Persistence.SettingConfiguration;
using DAV.Domain.Models.Auth;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Models.SIMS.StudentRegistration;
using static DAV.Infrastructure.Persistence.StudentBioDocumentConfiguration;
using DAV.Domain.Models.SIMS.Assessment;
using static DAV.Infrastructure.Persistence.StudentBioDocumentConfiguration.TeacherConfiguration;
using static DAV.Infrastructure.Persistence.StudentBioDocumentConfiguration.TeacherConfiguration.TeacherCourseAssignConfiguration;


namespace DAV.Infrastructure.Persistence
{
    public partial class DaVDbContext : DbContext
    {
        public DaVDbContext()
        {
        }
        public DaVDbContext(DbContextOptions<DaVDbContext> options)
                  : base(options)
        {
        }
        public DbSet<Class> Classs { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<StudentSection> StudentSections { get; set; }
        public DbSet<StudentCourseRegistration> StudentCourseRegistrations { get; set; }
        public DbSet<CurriculumCourse> CurriculumCourses { get; set; }
        public virtual DbSet<SubjectPassMark> SubjectPassMarks { get; set; }
        public virtual DbSet<PromotionPolicy> PromotionPolicys { get; set; }
        public virtual DbSet<FiscalYear> FiscalYears { get; set; }
        public virtual DbSet<Semester> Semesters { get; set; }
        public virtual DbSet<Period> Periods { get; set; }
        public virtual DbSet<StudentBio> StudentBio { get; set; }
        public virtual DbSet<StudentBioDocument> StudentBioDocument { get; set; }
        public virtual DbSet<StudentWithDrawal> StudentWithdrawal { get; set; }
        public virtual DbSet<Domain.Models.SIMS.StudentRegistration.StudentRegistration> StudentRegistration { get; set; }
        public virtual DbSet<StudentReAdmission> StudentReAdmission { get; set; }
        public virtual DbSet<AssessmentType> AssessmentType { get; set; }
        public virtual DbSet<Assessment> Assessments { get; set; }
        public virtual DbSet<Teacher> Teachers { get; set; }
        public virtual DbSet<TeacherCourseAssign> TeacherCourseAssigns { get; set; }
        public virtual DbSet<StudentAssessmentScore> StudentAssessmentScores { get; set; }
        public virtual DbSet<AccidentCause> AccidentCauses { get; set; } = null!;
        
       
        public virtual DbSet<GlobalOperationLog> GlobalOperationLog { get; set; }

        

     
        public virtual DbSet<LetterType> LetterType { get; set; }
        public virtual DbSet<EducationLevel> EducationLevel { get; set; }
        public virtual DbSet<LetterHeader> LetterHeader { get; set; }
        public virtual DbSet<LetterTemplates>LetterTemplates { get; set; }
        public virtual DbSet<LetterRequestingRegistration> LetterRequestingRegistration { get; set; }
        public virtual DbSet<Country> Country{ get; set; }
        public virtual DbSet<Region>Region { get; set; }
        public virtual DbSet<Zone> Zone { get; set; }
        public virtual DbSet<Wereda>Wereda { get; set; }
        public virtual DbSet<Kebele> Kebele { get; set; }
        public virtual DbSet<Owner> Owner { get; set; }
        public virtual DbSet<PaymentOrder> PaymentOrder { get; set; }
        public virtual DbSet<PaymentOrderDetail> PaymentOrderDetail { get; set; }
        public virtual DbSet<PaymentOrderType> PaymentOrderType { get; set; }
      

       
       

        //public class ApplicationDbContext : DbContext
        //{
        //    public DbSet<VehicleInspection> VehicleInspections { get; set; }
        //    public DbSet<VehicleModel> VehicleModels { get; set; }

        //    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        //        : base(options)
        //    {
        //    }
        //}
        #region Auth
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<UserRole> UserRoles { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ClassConfig());
            modelBuilder.ApplyConfiguration(new SectionConfig());
            modelBuilder.ApplyConfiguration(new StudentSectionConfig());
            modelBuilder.ApplyConfiguration(new StudentCourseRegistrationConfig());
            modelBuilder.ApplyConfiguration(new StudentCourseRegistrationConfig());
            modelBuilder.ApplyConfiguration(new CurriculumCourseConfig());
            modelBuilder.ApplyConfiguration(new SubjectPassMarkConfig());
            modelBuilder.ApplyConfiguration(new PromotionPolicyConfig());
            modelBuilder.ApplyConfiguration(new FiscalYearConfig());
            modelBuilder.ApplyConfiguration(new SemesterConfig());
            modelBuilder.ApplyConfiguration(new StudentBioConfiguration());
            modelBuilder.ApplyConfiguration(new StudentBioDocumentConfiguration());
            modelBuilder.ApplyConfiguration(new StudentAssessmentScoreConfiguration());
            modelBuilder.ApplyConfiguration(new AssessmentConfiguration());
            modelBuilder.ApplyConfiguration(new TeacherConfiguration());
            modelBuilder.ApplyConfiguration(new TeacherCourseAssignConfiguration());

            modelBuilder.ApplyConfiguration(new LetterHeaderConfiguration());
            modelBuilder.ApplyConfiguration(new LetterTypeConfiguration());//LetterHeaderConfiguration
            modelBuilder.ApplyConfiguration(new LetterTemplatesConfiguration());
            modelBuilder.ApplyConfiguration(new LetterRequestingRegistrationConfiguration());
            modelBuilder.ApplyConfiguration(new CountryConfiguration());
            modelBuilder.ApplyConfiguration(new RegionConfiguration());
            modelBuilder.ApplyConfiguration(new ZoneConfiguration());
            modelBuilder.ApplyConfiguration(new WeredaConfiguration());
            modelBuilder.ApplyConfiguration(new KebeleConfiguration());
            modelBuilder.ApplyConfiguration(new OwnerConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentOrderConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentOrderDetailConfiguration());
            //License Management System
          
           // modelBuilder.ApplyConfiguration(new ExamCodeConfiguration());
       


            #region Auth
            modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
            modelBuilder.ApplyConfiguration(new RoleEntityConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleEntityConfiguration());
            #endregion

        }
    }
}


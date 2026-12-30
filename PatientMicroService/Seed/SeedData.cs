using Microsoft.EntityFrameworkCore;
using PatientMicroService.Classes;
using PatientMicroService.Referential;
using SharedLibrary;


namespace PatientMicroService.Seed
{
    public class SeedData
    {

        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new PatientMSReferential(
                serviceProvider.GetRequiredService<DbContextOptions<PatientMSReferential>>());

            Console.WriteLine("Seeding data");

            if (context.Patients.Any())
            {
                return;
            }


            Patient patient1 = new
                (Guid.Parse("e5ec9edf-8a30-4d18-8818-4b7facf0a469"), new DateOnly(1966, 12, 31),"TestNone","Test",HelperEnum.PatientSex.FEMALE.ToString(),"1 Brookside St","100-222-3333");
            Patient patient2 = new
                (Guid.Parse("469f3ef3-1994-4513-b803-cb3b7b6dbe0d"),new DateOnly(1945, 06, 24),"TestBorderline","Test",HelperEnum.PatientSex.MALE.ToString(),"2 High St","200-333-4444");
            Patient patient3 = new
                (Guid.Parse("df2d0296-7ec8-4cc5-8a5a-edcef231fd2b"),new DateOnly(2004, 06, 18),"TestInDanger","Test",HelperEnum.PatientSex.MALE.ToString(),"3 Club Road","300-444-5555");
            Patient patient4 = new
                (Guid.Parse("1c09215e-6014-487f-b599-a932c87689c3"),new DateOnly(2002, 06, 28),"TestEarlyOnset","Test",HelperEnum.PatientSex.FEMALE.ToString(),"4 Valley Dr","400-555-6666");

            context.Patients.AddRange(patient1);
            context.SaveChanges();
            context.Patients.AddRange(patient2);
            context.SaveChanges();
            context.Patients.AddRange(patient3);
            context.SaveChanges();
            context.Patients.AddRange(patient4);
            context.SaveChanges();

        }
    }
}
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
                (Guid.NewGuid(),new DateOnly(1966, 12, 31),"TestNone","Test",HelperEnum.PatientSex.FEMALE.ToString(),"1 Brookside St","100-222-3333");
            Patient patient2 = new
                (Guid.NewGuid(),new DateOnly(1945, 06, 24),"TestBorderline","Test",HelperEnum.PatientSex.MALE.ToString(),"2 High St","200-333-4444");
            Patient patient3 = new
                (Guid.NewGuid(),new DateOnly(2004, 06, 18),"TestInDanger","Test",HelperEnum.PatientSex.MALE.ToString(),"3 Club Road","300-444-5555");
            Patient patient4 = new
                (Guid.NewGuid(),new DateOnly(2002, 06, 28),"TestEarlyOnset","Test",HelperEnum.PatientSex.FEMALE.ToString(),"4 Valley Dr","400-555-6666");

            context.Patients.AddRange(patient1, patient2, patient3, patient4);
            context.SaveChanges();

        }
    }
}
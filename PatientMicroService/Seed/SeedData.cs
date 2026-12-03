using Microsoft.EntityFrameworkCore;
using PatientMicroService.Classes;
using PatientMicroService.Referential;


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
                (Guid.NewGuid(),new DateOnly(1966, 12, 31),"TestNone","Test","1 Brookside St","100-222-3333", HelperEnum.PatientSex.FEMALE.ToString());
            Patient patient2 = new
                (Guid.NewGuid(),new DateOnly(1945, 06, 24),"TestBorderline","Test","2 High St","200-333-4444", HelperEnum.PatientSex.MALE.ToString());
            Patient patient3 = new
                (Guid.NewGuid(),new DateOnly(2004, 06, 18),"TestInDanger","Test","3 Club Road","300-444-5555", HelperEnum.PatientSex.MALE.ToString());
            Patient patient4 = new
                (Guid.NewGuid(),new DateOnly(2002, 06, 28),"TestEarlyOnset","Test","4 Valley Dr","400-555-6666", HelperEnum.PatientSex.FEMALE.ToString());

            context.Patients.AddRange(patient1, patient2, patient3, patient4);
            context.SaveChanges();

        }
    }
}
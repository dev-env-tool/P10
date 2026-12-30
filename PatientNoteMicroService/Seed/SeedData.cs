using Microsoft.EntityFrameworkCore;
using PatientNoteMicroService.Classes;
using PatientNoteMicroService.Context;
using SharedLibrary;
using static System.Collections.Specialized.BitVector32;


namespace PatientNoteMicroService.Seed
{
    public class SeedData
    {

        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = new MongoDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<MongoDbContext>>());

            

            if (context.PatientNotes.Any())
            {
                Console.WriteLine("No data seed, database has at least one element");
                return;
            }
            Console.WriteLine("Seeding data");


            PatientNote patientNote1 = new
                (Guid.NewGuid(), Guid.Parse("e5ec9edf-8a30-4d18-8818-4b7facf0a469"),DateTime.Now, "Le patient déclare qu'il 'se sent très bien' Poids égal ou inférieur au poids recommandé");
            PatientNote patientNote2 = new
                (Guid.NewGuid(), Guid.Parse("469f3ef3-1994-4513-b803-cb3b7b6dbe0d"), DateTime.Now, "Le patient déclare qu'il ressent beaucoup de stress au travail Il se plaint également que son audition est anormale dernièrement");
            PatientNote patientNote3 = new
                (Guid.NewGuid(), Guid.Parse("469f3ef3-1994-4513-b803-cb3b7b6dbe0d"), DateTime.Now, "Le patient déclare avoir fait une réaction aux médicaments au cours des 3 derniers mois Il remarque également que son audition continue d'être anormale");
            PatientNote patientNote4 = new
                (Guid.NewGuid(), Guid.Parse("df2d0296-7ec8-4cc5-8a5a-edcef231fd2b"), DateTime.Now, "Le patient déclare qu'il fume depuis peu");
            PatientNote patientNote5 = new
                (Guid.NewGuid(), Guid.Parse("df2d0296-7ec8-4cc5-8a5a-edcef231fd2b"), DateTime.Now, "Le patient déclare qu'il est fumeur et qu'il a cessé de fumer l'année dernière Il se plaint également de crises d’apnée respiratoire anormales Tests de laboratoire indiquant un taux de cholestérol LDL élevé");
            PatientNote patientNote6 = new
                (Guid.NewGuid(), Guid.Parse("1c09215e-6014-487f-b599-a932c87689c3"), DateTime.Now, "Le patient déclare qu'il lui est devenu difficile de monter les escaliers Il se plaint également d’être essoufflé Tests de laboratoire indiquant que les anticorps sont élevés Réaction aux médicaments");
            PatientNote patientNote7 = new
                (Guid.NewGuid(), Guid.Parse("1c09215e-6014-487f-b599-a932c87689c3"), DateTime.Now, "Le patient déclare qu'il a mal au dos lorsqu'il reste assis pendant longtemps");
            PatientNote patientNote8 = new
                (Guid.NewGuid(), Guid.Parse("1c09215e-6014-487f-b599-a932c87689c3"), DateTime.Now, " Le patient déclare avoir commencé à fumer depuis peu Hémoglobine A1C supérieure au niveau recommandé");
            PatientNote patientNote9 = new
                (Guid.NewGuid(), Guid.Parse("1c09215e-6014-487f-b599-a932c87689c3"), DateTime.Now, "Taille, Poids, Cholestérol, Vertige et Réaction");



            context.PatientNotes.AddRange(patientNote1);
            await context.SaveChangesAsync();
            context.PatientNotes.AddRange(patientNote2);
            await context.SaveChangesAsync();
            context.PatientNotes.AddRange(patientNote3);
            await context.SaveChangesAsync();
            context.PatientNotes.AddRange(patientNote4);
            await context.SaveChangesAsync();
            context.PatientNotes.AddRange(patientNote5);
            await context.SaveChangesAsync();
            context.PatientNotes.AddRange(patientNote6);
            await context.SaveChangesAsync();
            context.PatientNotes.AddRange(patientNote7);
            await context.SaveChangesAsync();
            context.PatientNotes.AddRange(patientNote8);
            await context.SaveChangesAsync();
            context.PatientNotes.AddRange(patientNote9);
            await context.SaveChangesAsync();

        }
    }
}
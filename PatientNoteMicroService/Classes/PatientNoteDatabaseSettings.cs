namespace PatientNoteMicroService.Classes
{
    public class PatientNoteDatabaseSettings
    {
        public string ConnectionString { get; set; } = null!;

        public string DatabaseName { get; set; } = null!;

        public string PatientNotesCollectionName { get; set; } = null!;
    }
}

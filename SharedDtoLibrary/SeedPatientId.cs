namespace SharedLibrary
{

    public class SeedPatientId
    {
        public Guid PatientNoteIdTestNone { get; set; } = Guid.NewGuid();
        public Guid PatientNoteIdTestBorderline { get; set; } = Guid.NewGuid();
        public Guid PatientNoteIdTestInDanger { get; set; } = Guid.NewGuid();
        public Guid PatientNoteIdTestEarlyOnset { get; set; } = Guid.NewGuid();
        public SeedPatientId SeedPatientIds = new SeedPatientId();



        public SeedPatientId GetSeedPatientId()
        {
            return SeedPatientIds;
        }

        public void SetPatientNoteIdTestNoneInSeedPatientIds(Guid id)
        {
            SeedPatientIds.PatientNoteIdTestNone = id;
        }
        public void SetPatientNoteIdTestBorderlineInSeedPatientIds(Guid id)
        {
            SeedPatientIds.PatientNoteIdTestBorderline = id;
        }
        public void SetPatientNoteIdTestEarlyOnsetInSeedPatientIds(Guid id)
        {
            SeedPatientIds.PatientNoteIdTestEarlyOnset = id;
        }
        public void SetPatientNoteIdTestInDangerInSeedPatientIds(Guid id)
        {
            SeedPatientIds.PatientNoteIdTestInDanger = id;
        }
    }


}

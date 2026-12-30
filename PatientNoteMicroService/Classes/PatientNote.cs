
using MongoDB.Bson.Serialization.Attributes;

namespace PatientNoteMicroService.Classes
{
    public class PatientNote
    {
        [BsonId]
        [BsonElement("_id"), BsonRepresentation(MongoDB.Bson.BsonType.String)]

        public Guid PatientNoteId { get; set; }

        [BsonElement("patient_note_patient_id"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
        public Guid PatientNotePatientId { get; set; }

        [BsonElement("patient_note_date_time"), BsonRepresentation(MongoDB.Bson.BsonType.DateTime)]
        public DateTime PatientNoteDateTime { get; set; }

        [BsonElement("patient_note_content"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
        public string PatientNoteContent { get; set; }


        public PatientNote(Guid patientNoteId, Guid patientNotePatientId, DateTime patientNoteDateTime,
            string patientNoteContent)
        {
            PatientNoteId = patientNoteId;
            PatientNotePatientId = patientNotePatientId;
            PatientNoteDateTime = patientNoteDateTime;
            PatientNoteContent = patientNoteContent;
        }
    }
}

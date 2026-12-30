using MongoDB.Driver;
using PatientNoteMicroService.Classes;
using PatientNoteMicroService.Context;

namespace PatientNoteMicroService.Data
{
    public class MongoDbService
    {
        private readonly MongoDbContext _context;


        public MongoDbService(MongoDbContext context)
        {
            _context = context;
            _context.Database.EnsureCreated();
        }

        

    }
}


//namespace PatientNoteMicroService.Data
//{
//    public class MongoDbService
//    {
//        private readonly IConfiguration _configuration;
//        private readonly IMongoDatabase _database;
//        private readonly IMongoCollection<PatientNote> _collection;


//        public MongoDbService(IConfiguration configuration)
//        {
//            _configuration = configuration;
//            var connectionString = _configuration.GetConnectionString("ConnectionString");
//            var mongoUrl = MongoUrl.Create(connectionString);
//            var mongoClient = new MongoClient(mongoUrl);
//            _database = mongoClient.GetDatabase(mongoUrl.DatabaseName);
//            //_database.CreateCollection("PatientNotes");
//            //_collection = _database.GetCollection<PatientNote>("PatientNotes");
//        }

//        public IMongoDatabase? Database => _database;

//    }
//}

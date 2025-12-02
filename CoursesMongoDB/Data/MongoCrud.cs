using CoursesMongoDB.Models;
using MongoDB.Driver;

namespace CoursesMongoDB.Data
{
    public class MongoCrud
    {
        private IMongoDatabase db { get; set; }

        public MongoCrud(string database)
        {
            var client = new MongoClient();
            db = client.GetDatabase(database);
            
        }

        public async Task<Courses> AddCourse(string CollectionName, Courses course )
        {
            var collection = db.GetCollection<Courses>(CollectionName);
            await collection.InsertOneAsync(course);
            return course;

        }

        public async Task<List<Courses>> GetAllCourses(string CollectionName)
        {
            var collection = db.GetCollection<Courses>(CollectionName);
            var courses = await collection.Find(_ => true).ToListAsync();
            return courses;
        }

        public async Task<Courses> GetCourse(string collectionName,string Id)
        {
            var collection = db.GetCollection<Courses>(collectionName);
            var course = await collection.Find(c => c.Id == Id).FirstOrDefaultAsync();
            return course;
        }

        public async Task<bool> UpdateCourse(string collectionName, string Id, Courses updatedCourse)
        {
            var collection = db.GetCollection<Courses>(collectionName);

            updatedCourse.Id = Id;

            var result = await collection.ReplaceOneAsync(x => x.Id == Id, updatedCourse);
            if(result.MatchedCount == 0)
            {
                return false;
            }
            return true;
        }


        public async Task<string> DeleteCourse(string collectionName, string Id)
        {
            var collection = db.GetCollection<Courses>(collectionName);
            var result = await collection.DeleteOneAsync(c => c.Id == Id);

            return "Course Was Deleted";

        }






    }
}

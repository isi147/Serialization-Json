//////Serializaton and Deserialization of JSON in C#
//////Serilization obyektin JSON formatina cevrilmesidir
//////Deserialization ise JSON formatindaki datanin obyekte cevrilmesidir

//////Evveller Nuget Package Manager-dan Newtonsoft.Json paketini yukleyin
//////Artiq ehtiyac yox, cunku .NET-in son versiyalarinda System.Text.Json kitabxanasi var ve bu kifay edir

////using System.Text.Json;



////class Student
////{
////    public int Id { get; set; }
////    public string Name { get; set; }
////    public int Age { get; set; }
////}

////class Program
////{
////    static void Main(string[] args)
////    {
////        //Student student = new Student() { Age = 21, Id = 1, Name = "John Doe" };
////        //Student student2 = new Student() { Age = 22, Id = 2, Name = "Jane Smith" };
////        //List<Student> students = new List<Student>() { student, student2 };


////        ////Serialization
////        //var options = new JsonSerializerOptions { WriteIndented = true };
////        //string jsonString = JsonSerializer.Serialize(students,options);
////        ////Console.WriteLine(jsonString.ToString());
////        //File.WriteAllText("students.json", jsonString);
////        //daha seliqli gormek ucun JsonSerializerOptions istifade edirik



////        //Deserialization
////        string jsonStringFromFile = File.ReadAllText("students.json");
////        List<Student> deserializedStudents = JsonSerializer.Deserialize<List<Student>>(jsonStringFromFile);
////        foreach (var student in deserializedStudents)
////        {
////            Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Age: {student.Age}");
////        }

////    }
////}



//using System.Text.Json;

//class Certificate
//{
//    public string Name { get; set; }
//    public DateTime GivenDate { get; set; }
//    public override string ToString()
//    {
//        return $"Certificate Name: {Name}, Given Date: {GivenDate.ToShortDateString()}";
//    }
//}

//class Student
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public int Age { get; set; }
//    public List<Certificate> Certificates { get; set; }
//    public override string ToString()
//    {
//        string certificatesInfo = string.Join(", ", Certificates.Select(c => c.ToString()));
//        return $"Id: {Id}, Name: {Name}, Age: {Age}, Certificates: [{certificatesInfo}]";
//    }



//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        //Student student1 = new Student() 
//        //{
//        //    Id = 1,
//        //    Name = "John Doe", 
//        //    Age = 21,
//        //    Certificates = new List<string>() { "C#", "ASP.NET", "SQL" }
//        //};
//        //Student student2 = new Student()
//        //{
//        //    Id = 2,
//        //    Name = "Jane Smith",
//        //    Age = 22,
//        //    Certificates = new List<string>() { "Java", "Spring", "Hibernate" }
//        //};
//        //Student student3 = new Student()
//        //{
//        //    Id = 3,
//        //    Name = "Mike Johnson",
//        //    Age = 23,
//        //    Certificates = new List<string>() { "Python", "Django" }
//        //};



//        //List<Student> students = new List<Student>() { student1, student2, student3 };
//        ////Serialization
//        //var options = new JsonSerializerOptions { WriteIndented = true };
//        //string jsonString = JsonSerializer.Serialize(students,options);
//        //File.WriteAllText("NewStudents.json", jsonString);


//        //Deserialization
//        //string jsonStringFromFile = File.ReadAllText("NewStudents.json");
//        //List<Student> deserializedStudents = JsonSerializer.Deserialize<List<Student>>(jsonStringFromFile);
//        //foreach (var student in deserializedStudents)
//        //{
//        //    Console.WriteLine(student.ToString());
//        //}


//        //Certificate cert1 = new Certificate() { Name = "C#", GivenDate = new DateTime(2022, 5, 1) };
//        //Certificate cert2 = new Certificate() { Name = "ASP.NET", GivenDate = new DateTime(2022, 6, 15) };
//        //Certificate cert3 = new Certificate() { Name = "SQL", GivenDate = new DateTime(2022, 7, 20) };
//        //Student student1 = new Student()
//        //{
//        //    Id = 1,
//        //    Name = "John Doe",
//        //    Age = 21,
//        //    Certificates = new List<Certificate>() { cert1, cert2, cert3 }
//        //};
//        //Student student2 = new Student()
//        //{
//        //    Id = 2,
//        //    Name = "Jane Smith",
//        //    Age = 22,
//        //    Certificates = new List<Certificate>() { cert1, cert3 }
//        //};
//        //Student student3 = new Student()
//        //{
//        //    Id = 3,
//        //    Age = 23,
//        //    Name = "Mike Johnson",
//        //    Certificates = new List<Certificate>() { cert2 }
//        //};

//        //List<Student> students = new List<Student>() { student1, student2, student3 };
//        ////Serialization
//        //var options = new JsonSerializerOptions { WriteIndented = true };
//        //string jsonString = JsonSerializer.Serialize(students, options);
//        //File.WriteAllText("NewStudentsWithCertificates.json", jsonString);


//        //Deserialization

//        //string jsonStringFromFile = File.ReadAllText("NewStudentsWithCertificates.json");
//        //List<Student> deserializedStudents = JsonSerializer.Deserialize<List<Student>>(jsonStringFromFile);
//        //foreach (var student in deserializedStudents)
//        //{
//        //    Console.WriteLine(student.ToString());
//        //}



//    }
//}



using System.Text.Json;
class address
{
    public string street { get; set; }
    public string suite { get; set; }
    public string city { get; set; }
    public string zipcode { get; set; }
    public geo geo { get; set; }
}
class geo
{
    public string lat { get; set; }
    public string lng { get; set; }
}
class company
{
    public string name { get; set; }
    public string catchPhrase { get; set; }
    public string bs { get; set; }
}
class User
{
    public int id { get; set; }
    public string name { get; set; }
    public string username { get; set; }
    public string email { get; set; }
    public address address { get; set; }
    public string phone { get; set; }
    public string website { get; set; }
    public company company { get; set; }
}


class Program
{
    static void Main(string[] args)
    {
        string jsonStringFromFile = File.ReadAllText("user.json");
        List<User> deserializedUsers = JsonSerializer.Deserialize<List<User>>(jsonStringFromFile);
        foreach (var user in deserializedUsers)
        {
            Console.WriteLine($"Id: {user.id}, Name: {user.name}, Username: {user.username}, Email: {user.email}");
            Console.WriteLine($"Address: {user.address.street}, {user.address.suite}, {user.address.city}, {user.address.zipcode}");
            Console.WriteLine($"Geo: Lat - {user.address.geo.lat}, Lng - {user.address.geo.lng}");
            Console.WriteLine($"Phone: {user.phone}, Website: {user.website}");
            Console.WriteLine($"Company: {user.company.name}, CatchPhrase: {user.company.catchPhrase}, BS: {user.company.bs}");
            Console.WriteLine("---------------------------------------------------");
        }


    }
}
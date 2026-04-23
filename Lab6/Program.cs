using System;
using System.Reflection;

namespace CSharpProgramming6
{
    public interface IMapper<TSource, TDest>
    {
        TDest Map(TSource source);
    }

    public class DataMapper<TSource, TDest> : IMapper<TSource, TDest>
        where TSource : class, new()
        where TDest : class, new()
    {
        public TDest Map(TSource source)
        {
            if (source == null)
            {
                return default(TDest);
            }

            TDest destination = new TDest();

            PropertyInfo[] sourceProperties = typeof(TSource).GetProperties();
            PropertyInfo[] destProperties = typeof(TDest).GetProperties();

            foreach (var sourceProp in sourceProperties)
            {
                if (!sourceProp.CanRead) continue;

                foreach (var destProp in destProperties)
                {
                    if (destProp.Name == sourceProp.Name &&
                        destProp.PropertyType == sourceProp.PropertyType &&
                        destProp.CanWrite)
                    {
                        var value = sourceProp.GetValue(source);
                        destProp.SetValue(destination, value);
                        break;
                    }
                }
            }

            return destination;
        }
    }

    public class User
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    public class UserDto
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class Program
    {
        static void Main()
        {
            var user = new User { Name = "Mark", Age = 18, Email = "test@example.com" };

            IMapper<User, UserDto> mapper = new DataMapper<User, UserDto>();

            UserDto dto = mapper.Map(user);

            Console.WriteLine($"Name: {dto.Name}, Age: {dto.Age}");

            User nullUser = null;
            UserDto nullDto = mapper.Map(nullUser);
            Console.WriteLine(nullDto == null ? "nullDto is null" : "Error");
        }
    }
}
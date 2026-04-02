using System;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

List<Person> people = new List<Person>
{
    new Person
    {
        Id = 1,
        Name = "Nemat",
        Age = 20,
        CityId = 3,
    },
    new Person
    {
        Id = 2,
        Name = "Abdubasir",
        Age = 26,
        CityId = 2,
    },
    new Person
    {
        Id = 3,
        Name = "Alice",
        Age = 18,
        CityId = 1,
    },
    new Person
    {
        Id = 4,
        Name = "Javohir",
        Age = 23,
        CityId = 2,
    },
    new Person
    {
        Id = 5,
        Name = "Yusuf",
        Age = 17,
        CityId = 4,
    },
};
List<City> cities = new List<City>
{
    new City
    {
        Id = 1,
        Name = "Dushanbe",
        Population = 3000000,
        CountryId = 1,
    },
    new City
    {
        Id = 2,
        Name = "Xatlon",
        Population = 2500000,
        CountryId = 3,
    },
    new City
    {
        Id = 3,
        Name = "Varzob",
        Population = 4000000,
        CountryId = 4,
    },
    new City
    {
        Id = 4,
        Name = "Dushanbe",
        Population = 1500000,
        CountryId = 5,
    },
    new City
    {
        Id = 5,
        Name = "Norak",
        Population = 3000000,
        CountryId = 1,
    },
    new City
    {
        Id = 6,
        Name = "Xujand",
        Population = 5500000,
        CountryId = 3,
    },
};

List<Country> countries = new List<Country>
{
    new Country { Id = 1, Name = "Tajikistan" },
    new Country { Id = 2, Name = "Russia" },
    new Country { Id = 3, Name = "Uzbekistan" },
    new Country { Id = 4, Name = "Kazahstan" },
    new Country { Id = 5, Name = "Kirgiziya" },
};

// // // // task1
// // var result = people
// //     .Select(s => s.Name)
// //     .Where(s => cities.Any(c => c.CountryId == cities.Id && c.Population > 3000000));
// // foreach (var item in result)
// // {
// //  System.Console.WriteLine($"{item.Name}");
// // }
// // task3
//  var result=from c in cities
//  join cc in countries on c.CountryId equals cc.Id
//  max ccc in c.Population
//  group by cc.Name
//  select new
//  {
//     Name=cc.Key,
//     Max=ccc.Max
//  }
//  foreach (var item in result)
//  {
// System.Console.WriteLine($"{item.Name} {item.Max}");    
//  }

 // task4
// var result = (
//     from s in people
//     join c in cities on s.CityId equals c.Id
//     join cc in countries on c.CountryId equals cc.Id
//     select new
//     {
//         Idp = s.Id,
//         Namep = s.Name,
//         Agep = s.Age,
//         CityName = c.Name,
//         Population = c.Population,
//         NameCountry = cc.Name,
//     }
// );
// foreach (var item in result)
// {
// System.Console.WriteLine($"{item.Idp} {item.Namep} {item.Agep} {item.CityName} {item.Population} {item.NameCountry}");
// }

// task5
// var result =
//     from c in cities
//  where c.Id = (from s in people  where s.Name.ToLower == "alice" select s.CityId)
//     select new { Name = c.Name };
// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.Name}");
// }
// ;
// task8
// int n =Convert.ToInt32(Console.ReadLine());
// var result = from p in people
// join c in  cities on  p.CityId equals c.Id
// where c.Name.Length==n
// select new
// {
//     Name=p.Name
// };
// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.Name}");
// };
// // task 15
// var result = from   p in people
// join c in cities on p.CityId equals c.Id
// groupby c.Name
// count s in s.CityId
// select new
//         {
//            Name= c.Key,
//            Count= s.Count
//         }
//         foreach (var item in result)
//         {
//             System.Console.WriteLine($"{item.Name} {item.Count}");
//         }
// task 12
// var result = countries
//     .Select(cc => cc.Id)
//     .Where(c => cities.Any(x => countries.Id == x.CountryId && x.Population < 1000000));
// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.Name}");
// }
// task14
// var result =
//     from s in people
//     join c in cities on s.CityId equals c.Id
//     where s.CityId is null
//     select c;
// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.Name}");
// }



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    public class ClientData
    {
        public static readonly List<Client> clients = new List<Client>
        {
            new Client()
            {
                Id = 1,
                Name = "Artur",
                City = "Tallinn"
            },            
            new Client()
            {
                Id = 2,
                Name = "Paul",
                City = "Pärnu"
            },            
            new Client()
            {
                Id = 3,
                Name = "Grete",
                City = "Tartu"
            },            
            new Client()
            {
                Id = 4,
                Name = "Michael",
                City = "California"
            },            
            new Client()
            {
                Id = 5,
                Name = "Bob",
                City = "Texas"
            },            
            new Client()
            {
                Id = 6,
                Name = "Carl",
                City = "New York"
            },            
            new Client()
            {
                Id = 7,
                Name = "Anna",
                City = "Paris"
            },            
            new Client()
            {
                Id = 8,
                Name = "Leon",
                City = "London"
            },            
            new Client()
            {
                Id = 9,
                Name = "Dimitri",
                City = "Warsaw"
            },            
            new Client()
            {
                Id = 10,
                Name = "Joosep",
                City = "Narva"
            },
        };
    }
}

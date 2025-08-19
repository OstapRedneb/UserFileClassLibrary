using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace _2048ClassLibrary
{
    public record User : IComparable<User>
    {
        public string Name { get; init; } = "Noname";
        public int Result { get; set; } = 0;
        public User() { }
        public User(string name) => Name = name;
        public void Deconstruct(out string name, out int result) => (name, result) = (Name, Result);

        public int CompareTo(User other) 
        {
            return Result.CompareTo(other.Result);
        }
        public override string ToString() => Name + " - " + Result;
    }
}

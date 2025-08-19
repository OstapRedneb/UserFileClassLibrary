using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace _2048ClassLibrary
{
    public static class FileWorker
    {
        public static string Path = "UserResults.json";

        public static void CashUsers(List<User> users) 
        {
            using (StreamWriter writer = new StreamWriter(Path, false))
            {
                string jsonString = JsonConvert.SerializeObject(users);
                writer.WriteLine(jsonString);
                writer.Close();
            }
        }
        public static void AddUser(User user)
        {
            List<User> users = GetUsersList();
            users.Add(user);
            CashUsers(users);
        }
        public static List<User> GetUsersList() 
        {
            if (File.Exists(Path))
                return JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(Path)) ?? new List<User>();
            else
                return new List<User>();
        }
        public static bool IsFileExists() 
        {
            return File.Exists(Path);
        }
        public static void Clear() 
        {
            CashUsers(new List<User>());
        }
    }
}

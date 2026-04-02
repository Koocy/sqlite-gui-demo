using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace winforms_client
{
    class DataWorker
    {
        static string url = "http://localhost:49943/api/users/";
        
        public static async Task<List<User>> GetUsers(bool getAlphabetical)
        {
            string tempUrl = url;
            if (getAlphabetical) tempUrl += "a";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage cevap = await client.GetAsync(tempUrl);
                    
                    string JSON = await cevap.Content.ReadAsStringAsync();
                    List<User> data = JsonConvert.DeserializeObject<List<User>>(JSON);

                    List<User> users = new List<User>(data.Count);
                    for (int i = 0; i < data.Count; i++)
                        users.Add(new User { isim = data[i].isim, yas = data[i].yas, ID = data[i].ID });

                    return users;
                }
            }
            catch
            {
                throw;
            }
        }

        public static async Task AddUser(User user)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string tempUrl = url + "add";
        
                    string JSON = JsonConvert.SerializeObject(user);
                    
                    var content = new StringContent(JSON, Encoding.UTF8, "application/json");
        
                    HttpResponseMessage response = await client.PostAsync(tempUrl, content);
                    
                    response.EnsureSuccessStatusCode(); // This will throw if 4xx/5xx
                }
            }
            catch
            {
                throw;
            }
        }

        public static async Task<User> GetByID(long id)
        {
            string tempUrl = url + "id/" + id.ToString();

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage cevap = await client.GetAsync(tempUrl);

                    string JSON = await cevap.Content.ReadAsStringAsync();

                    User user = JsonConvert.DeserializeObject<User>(JSON);

                    return user;
                }
            }
            catch
            {
                throw;
            }
        }

        public static async Task<User> SearchByName(string name)
        {
            string tempUrl = url + "isim/" + name;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage cevap = await client.GetAsync(tempUrl);

                    string JSON = await cevap.Content.ReadAsStringAsync();

                    User user = JsonConvert.DeserializeObject<User>(JSON);

                    return user;
                }
            }
            catch
            {
                throw;
            }
        }

        public static async Task Delete(long id)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string tempUrl = url + "del/" + id.ToString();

                    HttpResponseMessage response = await client.GetAsync(tempUrl);

                    response.EnsureSuccessStatusCode(); // This will throw if 4xx/5xx
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
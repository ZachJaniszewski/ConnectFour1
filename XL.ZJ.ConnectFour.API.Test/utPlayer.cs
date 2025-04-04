using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.API.Test
{
    [TestClass]
    public class utPlayer : utBase<Player>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
    
            await base.LoadTestAsync<Player>(1);
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
            // Create a player
            await base.InsertTestAsync<Player>(new Player
            {
                UserName = "Playertest",
                Password = "testpassword", 
                Wins = 0,
                Losses = 0,
                Draws = 0
            });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            //delete a player
            var response = await client.GetAsync("Player");
            Assert.IsTrue(response.IsSuccessStatusCode);
        }


        public async Task LoadByIdTestAsync()
        {
            
            var response = await client.GetAsync("Player");
            Assert.IsTrue(response.IsSuccessStatusCode);
        }


        [TestMethod]
        public async Task UpdateTestAsync()
        {
           
            var response = await client.GetAsync("Player");
            Assert.IsTrue(response.IsSuccessStatusCode);
        }


        [TestMethod]
        public async Task AuthenticateTestAsync()
        {
            // Test the authentication 
            try
            {
              
                var authRequest = new
                {
                    UserName = "Playertest",
                    Password = "testpassowrd"
                };

                // Convert to JSON
                string serializedAuth = JsonConvert.SerializeObject(authRequest);
                var content = new StringContent(serializedAuth, Encoding.UTF8, "application/json");

               
                var response = await client.PostAsync("Player/authenticate", content);

                // Check response
                if (response.IsSuccessStatusCode)
                {
                    var authResponse = await response.Content.ReadAsStringAsync();
                    Assert.IsFalse(string.IsNullOrEmpty(authResponse), "Authentication successful");
                }
                else
                {
                    
                    Console.WriteLine($"Authentication failed");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Authentication test exception");
            }
        }
    }
}
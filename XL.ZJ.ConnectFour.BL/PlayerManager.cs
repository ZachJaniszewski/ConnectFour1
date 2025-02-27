namespace XL.ZJ.ConnectFour.BL
{
    public class LoginFailureException : Exception
    {
        public LoginFailureException() : base("Cannot log in with these credentials.")
        {
        }

        public LoginFailureException(string message) : base(message)
        {
        }
    }

    public class PlayerManager : GenericManager<tblPlayer>
    {
        public PlayerManager(DbContextOptions<ConnectFourEntities> options, ILogger logger) : base(options, logger) { }

        public static string GetHash(string password)
        {
            using (var hasher = SHA1.Create())
            {
                var hashbytes = Encoding.UTF8.GetBytes(password);
                return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
            }
        }

        public async Task<Guid> InsertAsync(Player player, bool rollback = false)
        {
            try
            {
                tblPlayer row = Map<Player, tblPlayer>(player);
                return await base.InsertAsync(row,
                                              e => e.UserName == player.UserName,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(Player player, bool rollback = false)
        {
            try
            {
                tblPlayer row = Map<Player, tblPlayer>(player);
                return await base.UpdateAsync(row, 
                                              e => e.UserName == player.UserName, 
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Player>> LoadAsync()
        {
            try
            {
                List<Player> rows = new List<Player>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblPlayer, Player>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> Login(Player player)
        {
            try
            {
                if (!string.IsNullOrEmpty(player.UserName))
                {
                    if (!string.IsNullOrEmpty(player.Password))
                    {
                        using (ConnectFourEntities dc = new ConnectFourEntities(options))
                        {
                            tblPlayer tblPlayer = dc.tblPlayers.FirstOrDefault(p => p.UserName == player.UserName);

                            if (tblPlayer != null)
                            {
                                if (tblPlayer.Password == GetHash(player.Password))
                                {
                                    // Login successful
                                    player.Id = tblPlayer.Id;
                                    player.UserName = tblPlayer.UserName;
                                    player.Wins = tblPlayer.Wins;
                                    player.Losses = tblPlayer.Losses;
                                    player.Draws = tblPlayer.Draws;
                                    return true;
                                }
                                else
                                {
                                    throw new Exception("Cannot log in with these credentials.");
                                }
                            }
                            else
                            {
                                throw new Exception("Username was not found.");
                            }
                        }
                    }
                    else
                    {
                        throw new Exception("Password was not entered.");
                    }
                }
                else
                {
                    throw new Exception("Username was not entered.");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

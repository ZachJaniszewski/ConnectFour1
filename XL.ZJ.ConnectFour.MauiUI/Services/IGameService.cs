using XL.ZJ.ConnectFour.BL.Models;

namespace XL.ZJ.ConnectFour.MauiUI.Services
{
    public interface IGameService
    {
        Task<bool> ConnectToGameAsync();
        Task<bool> MakePlayerMoveAsync(int column);
        Task<bool> StartNewGameAsync();
        Task<bool> MakeComputerMoveAsync();
        event Action<Game> GameStateUpdated;
    }
}
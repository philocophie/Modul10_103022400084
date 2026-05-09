using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Modul10_103022400084.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        private static List<Game> games = new List<Game>
        {
            new Game {
                id = 1,
                Nama = "Valorant",
                Developer = "Riot Games",
                tahunRilis = 2020,
                Genre = "FPS",
                Rating = 8.5,
                Platform = new List<string> { "PC" },
                Mode = new List<string> {"Multiplayer"},
                IsOnline = true,
                Harga = 0
            },
            new Game {
                id = 2,
                Nama = "GTA V",
                Developer = "Rockstar Games",
                tahunRilis = 2013,
                Genre = "Open World",
                Rating = 9.5,
                Platform = new List<string> { "PC", "PS4", "PS5", "Xbox" },
                Mode = new List<string> {"Singleplayer", "Multiplayer"},
                IsOnline = true,
                Harga = 300000
            },
            new Game {
                id = 3,
                Nama = "The Witcher 3",
                Developer = "CD Projekt Red",
                tahunRilis = 2015,
                Genre = "RPG",
                Rating = 9.7,
                Platform = new List<string> { "PC", "PS4", "PS5", "Xbox", "Switch" },
                Mode = new List<string> {"Singleplayer"},
                IsOnline = false,
                Harga = 250000
            }
        };

        [HttpGet]
        public ActionResult<List<Game>> GetAll()
        {
            return games;
        }

        [HttpGet("{index}")]
        public ActionResult<Game> GetByIndex(int index)
        {
            return games[index - 1];
        }

        [HttpPost]
        public ActionResult AddGame_(Game game)
        {
            games.Add(game);
            return Ok();
        }

        [HttpPut]
        public ActionResult UpdateGame(int id, Game updateGame)
        {
            var game = games.FirstOrDefault(g => g.id == id);
            if (game==null)
            {
                return NotFound();
            }
            game.Nama = updateGame.Nama;
            game.Developer = updateGame.Developer;
            game.tahunRilis = updateGame.tahunRilis;
            game.Genre = updateGame.Genre;
            game.Rating = updateGame.Rating;
            game.Platform = updateGame.Platform;
            game.Mode = updateGame.Mode;
            game.IsOnline = updateGame.IsOnline;
            game.Harga = updateGame.Harga;
            return NoContent();
        }

        [HttpDelete("{index}")]
        public ActionResult DeleteGame(int index)
        {
            games.RemoveAt(index - 1);
            return Ok();
        }
    }
}

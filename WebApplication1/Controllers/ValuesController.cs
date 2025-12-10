using Microsoft.AspNetCore.Mvc;
using WebApplication1.JokeModels;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApplication1.Controllers
{
    [Route("api/film")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        // GET: api/<ValuesController>
        [HttpGet]
        public IActionResult Get()
        {
            JokeModels.FunnyDatabaseContext context = new JokeModels.FunnyDatabaseContext();
            return Ok(context.Films.ToList());
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            JokeModels.FunnyDatabaseContext context = new JokeModels.FunnyDatabaseContext();
            var seletcet = (from x in context.Films

                            where x.FilmId == id
                            select x).FirstOrDefault();
            if (seletcet == null)
            {
                return NotFound();
            }
            return Ok(seletcet);
        }

        // POST api/<ValuesController>
        [HttpPost]
        public void Post([FromBody] Film value)
        {
            JokeModels.FunnyDatabaseContext context = new JokeModels.FunnyDatabaseContext();
            context.Films.Add(value);
            context.SaveChanges();
        }

        // PUT api/<ValuesController>/5
        [HttpPost("{id}")]
        public IActionResult Post(int id, [FromBody] Film value)
            
        {
            JokeModels.FunnyDatabaseContext context = new JokeModels.FunnyDatabaseContext();
            var selected = (from x in context.Films
                            where x.FilmId == id
                            select x).FirstOrDefault();
            if (selected == null)
            {
                return NotFound();
            }
            selected.Title = value.Title;
            selected.ReleaseYear = value.ReleaseYear;
            selected.ReleaseYear = value.ReleaseYear;
            selected.Genre = value.Genre;
            selected.IsAvailable = value.IsAvailable;
            context.SaveChanges();
            return Ok(selected);
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            JokeModels.FunnyDatabaseContext context = new JokeModels.FunnyDatabaseContext();
            var selected = (from x in context.Films
                            where x.FilmId == id
                            select x).FirstOrDefault();
            if (selected == null)
            {
                return NotFound();
            }
            context.Films.Remove(selected);
            context.SaveChanges();
            return Ok("sikcess");
        }
    }
}

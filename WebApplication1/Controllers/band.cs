using Microsoft.AspNetCore.Mvc;
using WebApplication1.JokeModels;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApplication1.Controllers
{
    [Route("api/band")]
    [ApiController]
    public class band : ControllerBase
    {
        

        // GET api/<band>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            JokeModels.FunnyDatabaseContext context = new JokeModels.FunnyDatabaseContext();
            var seletcet = (from x in context.Bands

                            where x.BandId == id
                            select x).FirstOrDefault();
            if (seletcet == null)
            {
                return NotFound();
            }
            return Ok(seletcet);
        }

        // POST api/<band>
        [HttpPost("{id}")]
        public IActionResult Post(int id,[FromBody] Band value)
        {
            JokeModels.FunnyDatabaseContext context = new JokeModels.FunnyDatabaseContext();
            var selected = (from x in context.Bands
                            where x.BandId == id
                            select x).FirstOrDefault();
            if (selected == null)
            {
                return NotFound();
            }
            selected.Name = value.Name;
            selected.Genre = value.Genre;
            selected.FormationYear = value.FormationYear;
            selected.IsActive = value.IsActive;
            selected.Country = value.Country;
            context.SaveChanges();
            return Ok(selected);
        }

        
    }
}

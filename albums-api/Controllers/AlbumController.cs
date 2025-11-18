using albums_api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;
using System.Text;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace albums_api.Controllers
{
    [Route("albums")]
    [ApiController]
    public class AlbumController : ControllerBase
    {
        // GET: /albums
        [HttpGet]
        public IActionResult Get()
        {
            var albums = Album.GetAll();
            return Ok(albums);
        }

        // GET /albums/{id}
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var album = Album.GetById(id);
            if (album is null)
                return NotFound();
            return Ok(album);
        }

        // POST /albums
        [HttpPost]
        public IActionResult Create([FromBody] Album album)
        {
            if (album is null) return BadRequest();
            // Assign new id
            var maxId = Album.GetAll().Select(a => a.Id).DefaultIfEmpty(0).Max();
            var newAlbum = album with { Id = maxId + 1 };
            Album.Add(newAlbum);
            return CreatedAtAction(nameof(Get), new { id = newAlbum.Id }, newAlbum);
        }

        // PUT /albums/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Album album)
        {
            if (album is null) return BadRequest();
            var exists = Album.Update(id, album);
            if (!exists) return NotFound();
            return NoContent();
        }

        // DELETE /albums/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = Album.Delete(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        // GET /albums/search/year/{year}
        [HttpGet("search/year/{year}")]
        public IActionResult SearchByYear(int year)
        {
            var results = Album.SearchByYear(year);
            return Ok(results);
        }

    }
}

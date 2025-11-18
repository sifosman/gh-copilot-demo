using System;
using System.Collections.Generic;
using System.Net;
using albums_api.Models;
using albums_api.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace albums_api.Models
{
    public class AlbumControllerTests
    {
        [Fact]
        public void Get_ReturnsAllAlbums()
        {
            var controller = new albums_api.Controllers.AlbumController();
            var result = controller.Get() as OkObjectResult;
            Assert.NotNull(result);
            var albums = result.Value as List<Album>;
            Assert.NotNull(albums);
            Assert.True(albums.Count > 0);
        }

        [Fact]
        public void GetById_ReturnsAlbumOrNotFound()
        {
            var controller = new albums_api.Controllers.AlbumController();
            var result = controller.Get(1);
            Assert.IsType<OkObjectResult>(result);
            var notFound = controller.Get(9999);
            Assert.IsType<NotFoundResult>(notFound);
        }

        [Fact]
        public void Create_AddsAlbum()
        {
            var controller = new albums_api.Controllers.AlbumController();
            var album = new Album(0, "Test Album", new Artist("Test Artist", DateTime.Now, "Test City"), 9.99, 2025, "img");
            var result = controller.Create(album) as CreatedAtActionResult;
            Assert.NotNull(result);
            var created = result.Value as Album;
            Assert.NotNull(created);
            Assert.Equal("Test Album", created.Title);
        }

        [Fact]
        public void Update_UpdatesAlbum()
        {
            var controller = new albums_api.Controllers.AlbumController();
            var album = new Album(0, "ToUpdate", new Artist("A", DateTime.Now, "B"), 1.0, 2025, "img");
            var create = controller.Create(album) as CreatedAtActionResult;
            var created = create.Value as Album;
            var updated = created with { Title = "Updated!" };
            var updateResult = controller.Update(created.Id, updated);
            Assert.IsType<NoContentResult>(updateResult);
            var getResult = controller.Get(created.Id) as OkObjectResult;
            var got = getResult.Value as Album;
            Assert.Equal("Updated!", got.Title);
        }

        [Fact]
        public void Delete_DeletesAlbum()
        {
            var controller = new albums_api.Controllers.AlbumController();
            var album = new Album(0, "ToDelete", new Artist("A", DateTime.Now, "B"), 1.0, 2025, "img");
            var create = controller.Create(album) as CreatedAtActionResult;
            var created = create.Value as Album;
            var delResult = controller.Delete(created.Id);
            Assert.IsType<NoContentResult>(delResult);
            var getResult = controller.Get(created.Id);
            Assert.IsType<NotFoundResult>(getResult);
        }

        [Fact]
        public void SearchByYear_ReturnsAlbums()
        {
            var controller = new albums_api.Controllers.AlbumController();
            var album = new Album(0, "YearTest", new Artist("A", DateTime.Now, "B"), 1.0, 2030, "img");
            controller.Create(album);
            var result = controller.SearchByYear(2030) as OkObjectResult;
            var albums = result.Value as List<Album>;
            Assert.Contains(albums, a => a.Title == "YearTest");
        }
    }
}

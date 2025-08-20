
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;
using SimpleMicroservice;
using SimpleMicroservice.Controllers;

namespace SimpleMicroservice.Tests
{
    public class ContractTests
    {
        private WebApplicationFactory<Program> _factory = null!;
        private HttpClient _client = null!;

        [SetUp]
        public void Setup()
        {
            _factory = new WebApplicationFactory<Program>();
            _client = _factory.CreateClient();
        }

        [Test]
        public async Task CreateReadUpdateDelete_Item_Works()
        {
            // Create
            var create = new Item { Name = "TestItem" };
            var createResp = await _client.PostAsJsonAsync("/items", create);
            Assert.That(createResp.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            var created = await createResp.Content.ReadFromJsonAsync<Item>();
            Assert.That(created, Is.Not.Null);
            Assert.That(created!.Name, Is.EqualTo("TestItem"));

            // Read
            var getResp = await _client.GetAsync($"/items/{created.Id}");
            Assert.That(getResp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var getItem = await getResp.Content.ReadFromJsonAsync<Item>();
            Assert.That(getItem, Is.Not.Null);
            Assert.That(getItem!.Id, Is.EqualTo(created.Id));

            // Update
            var updated = new Item { Name = "UpdatedName" };
            var putResp = await _client.PutAsJsonAsync($"/items/{created.Id}", updated);
            Assert.That(putResp.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));

            // Read updated
            var getUpdatedResp = await _client.GetAsync($"/items/{created.Id}");
            var updatedItem = await getUpdatedResp.Content.ReadFromJsonAsync<Item>();
            Assert.That(updatedItem!.Name, Is.EqualTo("UpdatedName"));

            // Delete
            var delResp = await _client.DeleteAsync($"/items/{created.Id}");
            Assert.That(delResp.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));

            // Confirm deleted
            var getDeletedResp = await _client.GetAsync($"/items/{created.Id}");
            Assert.That(getDeletedResp.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [TearDown]
        public void TearDown()
        {
            _client?.Dispose();
            _factory?.Dispose();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace RedisClient.API.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class StoreController : ControllerBase
{
	private readonly IDistributedCache _cache;
	private readonly ProductService _service;

	private const string AllPrefix = "_products_all";
	private const string OnePrefix = "_products_one";

	public StoreController(IDistributedCache cache, ProductService service)
	{
		_cache = cache;
		_service = service;
	}

	[HttpPost]
	public async Task<IActionResult> Add(
		[FromQuery] string name,
		[FromQuery] long quantity,
		[FromQuery] decimal price)
	{
		_service.Add(new Product(name, quantity, price));

		await _cache.RemoveAsync(AllPrefix);

		return Ok("Created");
	}

	[HttpDelete]
	public async Task<IActionResult> Remove([FromQuery] string id)
	{
		var product = _service.GetAll().FirstOrDefault(p => p.Id == id);

		if (product == null)
			return NotFound();

		_service.Remove(product);

		await _cache.RemoveAsync(AllPrefix);
		await _cache.RemoveAsync($"{OnePrefix}_{id}");

		return Ok("Removed");
	}

	[HttpGet]
	public async Task<IActionResult> GetOne([FromQuery] string id)
	{
		var data = await _cache.GetStringAsync($"{OnePrefix}_{id}");

		if (string.IsNullOrEmpty(data))
		{
			var product = _service.GetAll().FirstOrDefault(p => p.Id == id);

			await Task.Delay(500); // simulate db call.

			if (product == null)
				return NotFound();

			string productJson = JsonSerializer.Serialize(product);

			await _cache.SetStringAsync(
				$"{OnePrefix}_{id}",
				productJson,
				options: new()
				{
					AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(1),
					SlidingExpiration = TimeSpan.FromSeconds(10)
				});

			return Ok(product);
		}

		return Ok(JsonSerializer.Deserialize<Product>(data));
	}

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var data = await _cache.GetStringAsync(AllPrefix);

		if (string.IsNullOrEmpty(data))
		{
			string productsJson = JsonSerializer.Serialize(_service.GetAll());

			await Task.Delay(1000); // simulate db call.

			await _cache.SetStringAsync(
				AllPrefix,
				productsJson,
				options: new()
				{
					AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(1),
					SlidingExpiration = TimeSpan.FromSeconds(10)
				});

			return Ok(_service.GetAll());
		}

		return Ok(JsonSerializer.Deserialize<List<Product>>(data));
	}
}

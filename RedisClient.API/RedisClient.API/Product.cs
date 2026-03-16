namespace RedisClient.API;

public class Product(string name, long quantity, decimal price)
{
	public string Id { get; set; } = Guid.NewGuid().ToString();
	public string Name { get; set; } = name;
	public long Quantity { get; set; } = quantity;
	public decimal Price { get; set; } = price;
}

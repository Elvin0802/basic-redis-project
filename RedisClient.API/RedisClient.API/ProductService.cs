namespace RedisClient.API;

public class ProductService
{
	private readonly List<Product> _products = [];

	public void Add(Product product) => _products.Add(product);

	public void Remove(Product product) => _products.Remove(product);

	public List<Product> GetAll() => _products;
}

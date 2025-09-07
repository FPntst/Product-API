namespace ApiRestfull.Models
{
    //Entidade
    public class Product
    {
        public int Id { get;  private set; }
        public string Name { get;  private set; }
        public double Price { get;  private  set; }
        public string Description { get;  private set; }
        public int Stock { get;  private set; }
        public DateTime CreatedIn { get;  set; } = DateTime.Now;

        // Construtor da classe 

        public Product()
        {
            
        }

        public Product(string name, double price, string description, int stock)
        {
            Name = name;
            Price = price;
            Description = description;
            Stock = stock;
        }

        public void Update(double price , int stock)
        {
            var condition = (price >= Price) && (stock > 0) && (stock >= Stock);
            if (!condition) {
                throw new ArgumentException("O produto não pode ser atualizado por que viola a regra de négocio");
            }

            Price = price;
            Stock = stock;
        }
    }

}

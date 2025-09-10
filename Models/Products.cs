namespace WebApplication2.Models
{
    public class Products
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SubcategoryName { get; set; }
        public string ImageUrl { get; set; }
        public int DiscountPrice { get; set; }
        public int OldPrice { get; set; }
        public string Badge {get; set;}

    }
}

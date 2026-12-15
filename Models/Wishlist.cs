namespace PrettyPlease.Models
{
    public class Wishlist
    {
        public string Name { get; set; } = "";
        public List<WishlistItem> Items { get; set; } = new List<WishlistItem>();

        public decimal GetTotal()
        {
            decimal total = 0;

            foreach (WishlistItem item in Items)
            {
                total += item.Price;
            }

            return total;
        }
    }
}
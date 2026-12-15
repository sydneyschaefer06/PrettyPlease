using PrettyPlease.Models;

namespace PrettyPlease.Services
{
    public class WishlistService
    {
        private List<Wishlist> wishlists = new List<Wishlist>();

        public void AddWishlist(Wishlist wishlist)
        {
            wishlists.Add(wishlist);
        }

        public void RemoveWishlist(Wishlist wishlist)
        {
            wishlists.Remove(wishlist);
        }

        public List<Wishlist> GetWishlists()
        {
            return wishlists;
        }
    }
}
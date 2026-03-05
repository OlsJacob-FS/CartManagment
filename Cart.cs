using System;

namespace CartManagement
{
    public class Cart
    {
        private string ownersCart;
        private int maxCartItems;
        private int itemsInCart;

        public Cart(string name, int maxItems)
        {
            ownersCart = name;
            maxCartItems = maxItems;

            Console.WriteLine($"Cart: {ownersCart} has been created with a max of {maxCartItems} allowed in the cart.");
        }

        public string AddItem(string itemName)
        {
           if(maxCartItems > 0)
            {
                itemsInCart++;
                Console.WriteLine($"{itemName}: has been added to the cart.");
                maxCartItems--;
            }
            else
            {
                Console.WriteLine($"Cannot add {itemName} to cart. Cart is Full");

            }
            return itemName;
        }

        public void DisplayItems()
        {
            Console.WriteLine($"{ownersCart} has {itemsInCart} total items.");
        }

        ~Cart()
        {
            Console.WriteLine($"{ownersCart} has been destoryed and all {itemsInCart} have been removed.");
        }  
    }
}
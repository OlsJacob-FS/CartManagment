using System;

namespace CartManagement
{
    public class Program
    {
        public static void Main()
        {
            Console.Write("Please enter the owner of the carts name: ");
            string name = Console.ReadLine();
            Console.Write("Please enter the maximum number of items allowed in the cart: ");
            int cartTotal = int.Parse(Console.ReadLine());
        
            Cart usersCart = new Cart(name, cartTotal);

            do
            {
                Console.WriteLine("You may now enter items into your cart: ");
                string cartItem = Console.ReadLine();
                usersCart.AddItem(cartItem);
                cartTotal--;
            }while(cartTotal > 0);
            
            usersCart.DisplayItems();

            
        }
    }
}
    

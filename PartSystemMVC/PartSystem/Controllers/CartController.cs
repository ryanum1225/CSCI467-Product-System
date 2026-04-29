using Microsoft.AspNetCore.Mvc;
using PartSystem.Data;
using PartSystem.DTOs;
using PartSystem.Models.Legacy;
using PartSystem.Services;
using System.Data;

namespace PartSystem.Controllers
{
    public class CartController : Controller
    {
        //DataTable _data;
        private PartsDbContext _context;
        private AccessLeg _leg;

        public CartController(PartsDbContext Context, AccessLeg Leg)
        {
            _context = Context;
            _leg = Leg;
        }

        public async Task<IActionResult> AddToCart(BuyPartDto buyPart)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            var product = _context.AvailableForPurchase.FirstOrDefault(p => p.PartNum == buyPart.PartNum);
            if (product == null) return NotFound();

            var cartItem = cart.FirstOrDefault(c => c.part.Number == buyPart.PartNum);
            if (cartItem != null)
            {
                cartItem.Count += buyPart.Count;
            }
            else
            {
                Part newPart = await _leg.GetPartByNum(buyPart.PartNum);

                cart.Add(new CartItem { part = newPart, Count = buyPart.Count });
            }


            HttpContext.Session.SetObjectAsJson("Cart", cart);

            return RedirectToAction("Index", "Customer");
        }

        public async Task<IActionResult> UpdatePartInCart(int id, BuyPartDto updatePart)
        {
            if (id != updatePart.PartNum)
            {
                return NotFound();
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            var cartItem = cart.FirstOrDefault(c => c.part.Number == id);

            if (cartItem != null)
            {
                var cartIndex = cart.FindIndex(c => c.part.Number == id);
                cartItem.Count = updatePart.Count;
                cart[cartIndex] = cartItem;
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);

            return RedirectToAction("MyCart", "Customer");
        }


        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            var cartItem = cart.FirstOrDefault(c => c.part.Number == id);

            if (cartItem != null)
            {
                cart.Remove(cartItem);
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);

            return RedirectToAction("MyCart", "Customer");
        }
    }
}

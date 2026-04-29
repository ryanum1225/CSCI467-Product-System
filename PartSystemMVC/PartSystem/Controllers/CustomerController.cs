using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PartSystem.Data;
using PartSystem.DTOs;
using PartSystem.Models;
using PartSystem.Models.Legacy;
using PartSystem.Services;

namespace PartSystem.Controllers
{
    public class CustomerController : Controller
    {
        private PartsDbContext _context;
        private AccessLeg _leg;
        private AuthPurchase _auth;

        public CustomerController(PartsDbContext context, AccessLeg Leg, AuthPurchase auth)
        {
            _context = context;
            _leg = Leg;
            _auth = auth;
        }

        // Show the catalog of purchaseable parts.
        public async Task<IActionResult> Index(string searchString, string currentFilter, int? pageNumber)
        {
            List<PartAndQuantityDto> fullParts = new List<PartAndQuantityDto>();

            if (searchString != null)
            {
                pageNumber = 1;
            }

            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

            var purchasable = from p in _context.AvailableForPurchase select p;

            // Manually fill the Part and Quantity DTO List.
            foreach (var item in purchasable)
            {
                Part partUpdate = await _leg.GetPartByNum(item.PartNum);
                var invenUpdate = await _context.Inventory.FindAsync(item.PartNum);

                PartAndQuantityDto partAndQuan = new PartAndQuantityDto();
                partAndQuan.Number = item.PartNum;
                partAndQuan.Description = partUpdate.Description;
                partAndQuan.Price = partUpdate.Price;
                partAndQuan.Weight = partUpdate.Weight;
                partAndQuan.PictureUrl = partUpdate.PictureUrl;
                partAndQuan.Count = invenUpdate.Num;

                fullParts.Add(partAndQuan);
            }

            var linqInven = from q in fullParts select q;

            if (!String.IsNullOrEmpty(searchString))
            {
                linqInven = linqInven.Where(q => q.Description.ToUpper().Contains(searchString.ToUpper()));
            }

            int pageSize = 10;

            // Quickly check how many items are in the cart, and store them in ViewData.
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            ViewData["cartSize"] = cart.Count;

            return View(await PaginatedList<PartAndQuantityDto>.CreateAsync(linqInven, pageNumber ?? 1, pageSize));
        }


        // Gets the contents of the user's cart.
        public IActionResult MyCart()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            return View(cart);
        }

        // Get screen to confirm removing an item from the cart.
        public async Task<IActionResult> RemoveCartItem(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            var cartItem = cart.FirstOrDefault(c => c.part.Number == id);
            if (cartItem == null)
            {
                return NotFound();
            }

            PartAndQuantityDto partAndQuan = new PartAndQuantityDto();
            partAndQuan.Number = cartItem.part.Number;
            partAndQuan.Description = cartItem.part.Description;
            partAndQuan.Price = cartItem.part.Price;
            partAndQuan.Weight = cartItem.part.Weight;
            partAndQuan.PictureUrl = cartItem.part.PictureUrl;
            partAndQuan.Count = cartItem.Count;

            return View(partAndQuan);
        }

        // Send user to the 'Purchase Parts' page.
        public async Task<IActionResult> PurchaseParts()
        {
            CheckoutDto checkoutDto = new CheckoutDto();

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            // Calculate the total weight of all items in cart.
            float totalWeight = 0;
            foreach ( var cartItem in cart)
            {
                totalWeight += cartItem.part.Weight;
            }

            checkoutDto.CartItems = cart;

            // Get all shipping brackets.
            var bracks = await _context.Brackets.ToListAsync();

            // Loop through the brackets and see under which shipping bracket this order falls.
            foreach (var brak in bracks)
            {
                if (brak.MinWeight <= totalWeight && brak.MaxWeight > totalWeight)
                {
                    checkoutDto.ShippingFee = brak.Fee;
                }
            }

            // Set bracket to the highest max bracket if order falls outside all bracks.
            if (checkoutDto.ShippingFee == -1)
            {
                checkoutDto.ShippingFee = bracks.Last().Fee * 2;
            }

            

            return View(checkoutDto);
        }


        public async Task<IActionResult> HandleCheckout(PurchaseInfoDto purchaseInfoDto)
        {
            // Create empty array to hold list of errors later.
            string[] errors = [];

            purchaseInfoDto.TransactionId = _auth.GenerateTransactionId();
            int authNum = await _auth.HandlePurchase(purchaseInfoDto, errors);

            if (authNum != -1)
            {

            }

            else
            {

            }

            throw new NotImplementedException();
        }

    }
}

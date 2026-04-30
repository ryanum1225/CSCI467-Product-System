using Microsoft.AspNetCore.Mvc;
<<<<<<< HEAD
using Microsoft.AspNetCore.Mvc.Rendering;
=======
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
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

<<<<<<< HEAD
        public List<State> stateList = new List<State>()
        {
            new State() {Abbr = "AL", StateName = "Alabama"},
            new State() {Abbr = "AK", StateName = "Alaska"},
            new State() {Abbr = "AZ", StateName = "Arizona"},
            new State() {Abbr = "AR", StateName = "Arkansas"},
            new State() {Abbr = "CA", StateName = "California"},
            new State() {Abbr = "CO", StateName = "Colorado"},
            new State() {Abbr = "CT", StateName = "Connecticut"},
            new State() {Abbr = "DE", StateName = "Delaware"},
            new State() {Abbr = "FL", StateName = "Florida"},
            new State() {Abbr = "GA", StateName = "Georgia"},
            new State() {Abbr = "HI", StateName = "Hawaii"},
            new State() {Abbr = "ID", StateName = "Idaho"},
            new State() {Abbr = "IL", StateName = "Illinois"},
            new State() {Abbr = "IN", StateName = "Indiana"},
            new State() {Abbr = "IA", StateName = "Iowa"},
            new State() {Abbr = "KS", StateName = "Kansas"},
            new State() {Abbr = "KY", StateName = "Kentucky"},
            new State() {Abbr = "LA", StateName = "Louisiana"},
            new State() {Abbr = "ME", StateName = "Maine"},
            new State() {Abbr = "MD", StateName = "Maryland"},
            new State() {Abbr = "MA", StateName = "Massachusetts"},
            new State() {Abbr = "MI", StateName = "Michigan"},
            new State() {Abbr = "MN", StateName = "Minnesota"},
            new State() {Abbr = "MS", StateName = "Mississippi"},
            new State() {Abbr = "MO", StateName = "Missouri"},
            new State() {Abbr = "MT", StateName = "Montana"},
            new State() {Abbr = "NE", StateName = "Nebraska"},
            new State() {Abbr = "NV", StateName = "Nevada"},
            new State() {Abbr = "NH", StateName = "New Hampshire"},
            new State() {Abbr = "NJ", StateName = "New Jersey"},
            new State() {Abbr = "NM", StateName = "New Mexico"},
            new State() {Abbr = "NY", StateName = "New York"},
            new State() {Abbr = "NC", StateName = "North Carolina"},
            new State() {Abbr = "ND", StateName = "North Dakota"},
            new State() {Abbr = "OH", StateName = "Ohio"},
            new State() {Abbr = "OK", StateName = "Oklahoma"},
            new State() {Abbr = "OR", StateName = "Oregon"},
            new State() {Abbr = "PA", StateName = "Pennsylvania"},
            new State() {Abbr = "RI", StateName = "Rhode Island"},
            new State() {Abbr = "SC", StateName = "South Carolina"},
            new State() {Abbr = "SD", StateName = "South Dakota"},
            new State() {Abbr = "TN", StateName = "Tennessee"},
            new State() {Abbr = "TX", StateName = "Texas"},
            new State() {Abbr = "UT", StateName = "Utah"},
            new State() {Abbr = "VT", StateName = "Vermont"},
            new State() {Abbr = "VA", StateName = "Virginia"},
            new State() {Abbr = "WA", StateName = "Washington"},
            new State() {Abbr = "WV", StateName = "West Virginia"},
            new State() {Abbr = "WI", StateName = "Wisconsin"},
            new State() {Abbr = "WY", StateName = "Wyoming"}
        }; 

=======
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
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
<<<<<<< HEAD
            PurchaseInfoDto purchaseInfoDto = new PurchaseInfoDto();
=======
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            // Calculate the total weight of all items in cart.
            float totalWeight = 0;
            foreach ( var cartItem in cart)
            {
                totalWeight += cartItem.part.Weight;
            }

            checkoutDto.CartItems = cart;
<<<<<<< HEAD
            purchaseInfoDto.CartItems = cart;
            purchaseInfoDto.TotalWeight = totalWeight;
=======
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382

            // Get all shipping brackets.
            var bracks = await _context.Brackets.ToListAsync();

            // Loop through the brackets and see under which shipping bracket this order falls.
            foreach (var brak in bracks)
            {
                if (brak.MinWeight <= totalWeight && brak.MaxWeight > totalWeight)
                {
                    checkoutDto.ShippingFee = brak.Fee;
<<<<<<< HEAD
                    purchaseInfoDto.ShippingFee = brak.Fee;
=======
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
                }
            }

            // Set bracket to the highest max bracket if order falls outside all bracks.
<<<<<<< HEAD
            if (checkoutDto.ShippingFee == -1 && bracks.Count > 0)
            {
                checkoutDto.ShippingFee = bracks.Last().Fee * 2;
                purchaseInfoDto.ShippingFee = bracks.Last().Fee * 2;
            }
            else
            {
                checkoutDto.ShippingFee = 0;
                purchaseInfoDto.ShippingFee = 0;
            }

            ViewData["StateList"] = new SelectList(stateList, "Abbr", "StateName");

            return View(purchaseInfoDto);
=======
            if (checkoutDto.ShippingFee == -1)
            {
                checkoutDto.ShippingFee = bracks.Last().Fee * 2;
            }

            

            return View(checkoutDto);
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
        }


        public async Task<IActionResult> HandleCheckout(PurchaseInfoDto purchaseInfoDto)
        {
            // Create empty array to hold list of errors later.
            string[] errors = [];

            purchaseInfoDto.TransactionId = _auth.GenerateTransactionId();
            int authNum = await _auth.HandlePurchase(purchaseInfoDto, errors);

            if (authNum != -1)
            {
<<<<<<< HEAD
                Order order = new Order();
                List<PartsOrdered> partsOrdered = new List<PartsOrdered>();
                var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

                // Get a list of parts to save as PartsOrdered
                foreach (var item in cart)
                {
                    PartsOrdered newPart = new PartsOrdered();
                    newPart.PartNum = item.part.Number;
                    newPart.Quan = item.Count;

                    order.PartList.Add(newPart);
                }

                // Initialize order with data gotten from form.
                order.AuthNum = authNum;
                order.ShipStreet = purchaseInfoDto.ShipStreet;
                order.City = purchaseInfoDto.City;
                order.State = purchaseInfoDto.State;
                order.PostCode = purchaseInfoDto.PostCode;
                order.OrderDateTime = DateTime.Now;
                order.OrderStatus = "Open";
                order.TotalWeight = purchaseInfoDto.TotalWeight;
                order.TotalCost = purchaseInfoDto.Amount;
                //order.PartList = partsOrdered;


                _context.Orders.Add(order);
                //_context.PartsOrdered.AddRange(partsOrdered);
                await _context.SaveChangesAsync();

                // Empty the shopping cart once a successful order has been placed.
                cart.Clear();
                HttpContext.Session.SetObjectAsJson("Cart", cart);

                return RedirectToAction("SuccessfulPurchase");
=======

>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
            }

            else
            {
<<<<<<< HEAD
                return RedirectToAction("FailedPurchase");
            }

        }

        // Show view for successfully purchasing parts.
        public IActionResult SuccessfulPurchase()
        {
            return View();
        }

        // Show error view for failing to purchase parts.
        public IActionResult FailedPurchase()
        {
            return View();
=======

            }

            throw new NotImplementedException();
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
        }

    }
}

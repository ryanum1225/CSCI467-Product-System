using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartSystem.Data;
using PartSystem.DTOs;
using PartSystem.Models;
using PartSystem.Models.Legacy;
using PartSystem.Services;

namespace PartSystem.Controllers
{
    public class WarehouseController : Controller
    {
        private PartsDbContext _context;
        private AccessLeg _leg;

        public WarehouseController(PartsDbContext context, AccessLeg Leg)
        {
            _context = context;
            _leg = Leg;
        }

        // Get Warehouse Index view. Acts as the main base of operations for the Warehouse crew.
        public IActionResult Index()
        {
            return View();
        }

        // Get parts in inventory - with Pagination and Search Abilities.
        public async Task<IActionResult> GetInventory(string searchString, string currentFilter, int? pageNumber)
        { 
            List<PartQuantityThreshDto> fullParts = new List<PartQuantityThreshDto>();

            if (searchString != null)
            {
                pageNumber = 1;
            }

            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

            var inven = from q in _context.Inventory select q;

            // Manually load the Parts over into the Quan Model.
            foreach (var item in inven)
            {
                Part partUpdate = await _leg.GetPartByNum(item.PartNum);
                var thresh = await _context.AvailableForPurchase.FindAsync(item.PartNum);

                PartQuantityThreshDto partAndQuan = new PartQuantityThreshDto();
                partAndQuan.Number = partUpdate.Number;
                partAndQuan.Description = partUpdate.Description;
                partAndQuan.Price = partUpdate.Price;
                partAndQuan.Weight = partUpdate.Weight;
                partAndQuan.PictureUrl = partUpdate.PictureUrl;
                partAndQuan.Count = item.Num;

                if (thresh == null)
                {
                    partAndQuan.Threshold = 0;
                }
                else
                {
                    partAndQuan.Threshold = thresh.Threshold;
                }

                fullParts.Add(partAndQuan);
            }


            var linqInven = from q in fullParts select q;

            if (!String.IsNullOrEmpty(searchString))
            {
                linqInven = linqInven.Where(q => q.Description.ToUpper().Contains(searchString.ToUpper()));
            }

            int pageSize = 10;
            return View(await PaginatedList<PartQuantityThreshDto>.CreateAsync(linqInven, pageNumber ?? 1, pageSize));
        }

        // Get screen for adding more to current inventory
        public async Task<IActionResult> AddToInventory(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inv = await _context.Inventory.FindAsync(id);
            if (inv == null)
            {
                return NotFound();
            }

            var part = await _leg.GetPartByNum(inv.PartNum);
            PartAndQuantityDto partAndQuantityDto = new PartAndQuantityDto();
            partAndQuantityDto.Number = part.Number;
            partAndQuantityDto.Description = part.Description;
            partAndQuantityDto.Price = part.Price;
            partAndQuantityDto.Weight = part.Weight;
            partAndQuantityDto.PictureUrl = part.PictureUrl;
            partAndQuantityDto.Count = 0;

            return View(partAndQuantityDto);
        }

        // Handle adding more parts to current inventory.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToInventory(int id, [Bind("Number,Description,Price,Weight,PictureUrl,Count")] PartAndQuantityDto dto)
        {
            if (id != dto.Number)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var og = await _context.Inventory.FindAsync(dto.Number);

                og.Num += dto.Count;

                try
                {
                    _context.Update(og);
                    await _context.SaveChangesAsync();
                }

                catch (DbUpdateConcurrencyException)
                {
                    if (!QuantityExists(dto.Number))
                    {
                        return NotFound();
                    }

                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(GetInventory));
            }

            return View(dto);
        }

        // Get screen for updating the inventory
        public async Task<IActionResult> UpdateInventory(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inv = await _context.Inventory.FindAsync(id);
            if (inv == null)
            {
                return NotFound();
            }

            var part = await _leg.GetPartByNum(inv.PartNum);
            PartAndQuantityDto partAndQuantityDto = new PartAndQuantityDto();
            partAndQuantityDto.Number = part.Number;
            partAndQuantityDto.Description = part.Description;
            partAndQuantityDto.Price = part.Price;
            partAndQuantityDto.Weight = part.Weight;
            partAndQuantityDto.PictureUrl = part.PictureUrl;
            partAndQuantityDto.Count = 0;

            return View(partAndQuantityDto);
        }

        // Handle updating the Inventory, instead of adding.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateInventory(int id, [Bind("Number,Description,Price,Weight,PictureUrl,Count")] PartAndQuantityDto dto)
        {
            if (id != dto.Number)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var og = await _context.Inventory.FindAsync(dto.Number);

                og.Num = dto.Count;

                try
                {
                    _context.Update(og);
                    await _context.SaveChangesAsync();
                }

                catch (DbUpdateConcurrencyException)
                {
                    if (!QuantityExists(dto.Number))
                    {
                        return NotFound();
                    }

                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(GetInventory));
            }

            return View(dto);
        }




        // Get view of all unfulfilled orders.
        public async Task<IActionResult> ViewOrders(int? pageNum)
        {
            var orders = await _context.Orders.Where(o => o.OrderStatus == "Open").OrderByDescending(o => o.OrderDateTime).ToListAsync();

            int pageSize = 10;
            return View(await PaginatedList<Order>.CreateAsync(orders, pageNum ?? 1, pageSize));
        }


        // Get the Shipping Label.
        public async Task<IActionResult> ShippingLabel(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // Get the Invoice.
        public async Task<IActionResult> Invoice(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            var parts = _context.PartsOrdered.Where(p => p.OrderId == id);

            order.PartList = parts.ToList();
            foreach (var item in order.PartList)
            {
                item.part = await _leg.GetPartByNum(item.PartNum);
            }

            return View(order);
        }

        // Handle changing the status of an order.
        public async Task<IActionResult> ShipOrder(int id)
        {
            bool invenHasParts = true;

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            var parts = _context.PartsOrdered.Where(p => p.OrderId == id);

            // Load in part data into order.
            order.PartList = parts.ToList();

            // Check if inventory has enough parts to handle shipping the order.
            foreach (var item in order.PartList)
            {
                var quantity = await _context.Inventory.FindAsync(item.PartNum);

                if (quantity.Num < item.Quan )
                {
                    invenHasParts = false;
                    break;
                }
            }

            if (invenHasParts)
            {
                List<Quantity> invenUpList = new List<Quantity>();

                foreach (var item in order.PartList)
                {
                    var inven = await _context.Inventory.FindAsync(item.PartNum);
                    inven.Num -= item.Quan;

                    invenUpList.Add(inven);
                }

                _context.UpdateRange(invenUpList);

                order.OrderStatus = "Fulfilled";
                _context.Orders.Update(order);

                await _context.SaveChangesAsync();

                return RedirectToAction("ViewOrders");
            }

            else
            {
                return RedirectToAction("FailedShip");
            }
        }

        // Return error page if model cannot ship order due to low inventory.
        public IActionResult FailedShip()
        {
            return View();
        }


        private bool QuantityExists(int partNum)
        {
            return _context.Inventory.Any(e => e.PartNum == partNum);
        }
    }
}

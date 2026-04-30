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
                    partAndQuan.Threshold = int.MaxValue;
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



<<<<<<< HEAD
        // Get view of all unfulfilled orders.
        public async Task<IActionResult> ViewOrders()
        {
            throw new NotImplementedException();
        }


        // Get the Shipping Label.
        public async Task<IActionResult> ShippingLabel()
        {
            throw new NotImplementedException();
        }

        // Get the Invoice.
        public async Task<IActionResult> Invoice()
        {
            throw new NotImplementedException();
        }

        // Handle changing the status of an order.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeOrderStatus(int id)
        {
            throw new NotImplementedException();
        }

=======


>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
        private bool QuantityExists(int partNum)
        {
            return _context.Inventory.Any(e => e.PartNum == partNum);
        }
    }
}

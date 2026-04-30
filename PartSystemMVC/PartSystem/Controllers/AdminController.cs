using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using PartSystem.Data;
using PartSystem.DTOs;
using PartSystem.Models;
using PartSystem.Models.Legacy;
using PartSystem.Services;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace PartSystem.Controllers
{
    public class AdminController : Controller
    {
        private PartsDbContext _context;
        private RefactorBrackets _refact;
        private AccessLeg _leg;
        public AdminController(PartsDbContext context, RefactorBrackets Refact, AccessLeg Leg)
        {
            _context = context;
            _refact = Refact;
            _leg = Leg;
        }

        // Displays the main admin page. From here, administrators can chose to either
        // look at the shipping brackets, or to look at past orders.
        public async Task<IActionResult> Index()
        {
            return View();
        }

        // Return a view that displays all brackets.
        public async Task<IActionResult> ViewBrackets()
        {
            var braks = await _context.Brackets.ToListAsync();

            return View(braks);
        }

        // Get the create screen for a bracket.
        public IActionResult CreateBracket()
        {
            return View();
        }

        // Handle creating a new Bracket.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBracket([Bind("MinWeight,MaxWeight,Fee")] BracketDto bracketDto )
        {
            try
            {
                if (ModelState.IsValid)
                {
                    Bracket newBrack = new Bracket();

                    newBrack.MinWeight = bracketDto.MinWeight;
                    newBrack.MaxWeight = bracketDto.MaxWeight;
                    newBrack.Fee = Convert.ToDecimal(bracketDto.Fee);

                    _context.Add(newBrack);
                    await _context.SaveChangesAsync();

                    await _refact.AutoAdjust();

                    return RedirectToAction(nameof(ViewBrackets));
                }
            }

            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists, contact your system admin.");
            }

            return View(bracketDto);
        }

        // Get the edit screen for a bracket.
        public async Task<IActionResult> EditBracket(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var brak = await _context.Brackets.FindAsync(id);
            if (brak == null)
            {
                return NotFound();
            }

            else
            {
                BracketDto bracketDto = new BracketDto();

                bracketDto.Id = brak.Id;
                bracketDto.MinWeight = brak.MinWeight;
                bracketDto.MaxWeight = brak.MaxWeight;
                bracketDto.Fee = (float) brak.Fee;

                return View(bracketDto);
            }
        }

        // Handle editing an already existing bracket.
        [HttpPost, ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBracket(int id, [Bind("Id,MinWeight,MaxWeight,Fee")] BracketDto editBrakDto)
        {
            if (id != editBrakDto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                Bracket editBrack = new Bracket();

                editBrack.Id = editBrakDto.Id;
                editBrack.MinWeight = editBrakDto.MinWeight;
                editBrack.MaxWeight = editBrakDto.MaxWeight;
                editBrack.Fee = Convert.ToDecimal(editBrakDto.Fee);

                try
                {
                    _context.Brackets.Update(editBrack);
                    await _context.SaveChangesAsync();
                }

                catch (DbUpdateConcurrencyException)
                {
                    if (!BracketExists(editBrack.Id))
                    {
                        return NotFound();
                    }

                    else
                    {
                        throw;
                    }
                }

                await _refact.AutoAdjust();

                return RedirectToAction(nameof(ViewBrackets));
            }

            return View(editBrakDto);
        }

        // Get Delete Page for a bracket.
        public async Task<IActionResult> DeleteBracket(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bracket = await _context.Brackets.FirstOrDefaultAsync(e => e.Id == id);
            if (bracket == null)
            {
                return NotFound();
            }

            return View(bracket);
        }

        // Handle deleting a bracket.
        [HttpPost, ActionName("DeleteBracket")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBracketConfirmed(int id)
        {
            var bracket = await _context.Brackets.FindAsync(id);
            if (bracket != null)
            {
                _context.Brackets.Remove(bracket);
            }

            await _context.SaveChangesAsync();
            await _refact.AutoAdjust();

            return RedirectToAction(nameof(ViewBrackets));
        }

        



        // Get all items in Inventory.
        public async Task<IActionResult> ViewPurchaseable()
        {
            var pcs = await _context.AvailableForPurchase.ToListAsync();

            foreach (var item in  pcs)
            {
                var part = await _leg.GetPartByNum(item.PartNum);

                item.part = part;
            }

            return View(pcs);
        }

        // Get page to add a part to purchaseable inventory.
        public async Task<IActionResult> CreatePurchaseable()
        {
            List<Part> parts = _leg.GetParts();
            var alreadyPur = await _context.AvailableForPurchase.ToListAsync();

            foreach (var item in alreadyPur)
            {
                parts.Remove(item.part);
            }

            ViewData["PartNum"] = new SelectList(parts, "Number", "Description");
            return View();
        }

        // Handle adding a part to purchaseable.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePurchaseable([Bind("PartNum,Threshold")] PurchaseableDto purchaseableDto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    Purchaseable newPurchaseable = new Purchaseable();

                    newPurchaseable.PartNum = purchaseableDto.PartNum;
                    newPurchaseable.Threshold = purchaseableDto.Threshold;

                    _context.AvailableForPurchase.Add(newPurchaseable);
                    await _context.SaveChangesAsync();

                    return Redirect(nameof(ViewPurchaseable));
                    
                }
            }

            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists, contact your system admin.");
            }

            return View(purchaseableDto);
        }

        public async Task<IActionResult> UpdateThreshold(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pc = await _context.AvailableForPurchase.FirstOrDefaultAsync(e => e.PartNum == id);
            if (pc == null)
            {
                return NotFound();
            }

            else
            {
                PurchaseableDto purchaseableDto = new PurchaseableDto();

                purchaseableDto.PartNum = pc.PartNum;
                purchaseableDto.Threshold = pc.Threshold;

                return View(purchaseableDto);
            }
        }

        // Update Threshold.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateThreshold(int partNum, [Bind("PartNum,Threshold")] PurchaseableDto purchaseableDto)
        {
            if (partNum != purchaseableDto.PartNum)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                Purchaseable purchaseable = new Purchaseable();

                purchaseable.PartNum = purchaseableDto.PartNum;
                purchaseable.Threshold = purchaseableDto.Threshold;

                try
                {
                    _context.AvailableForPurchase.Update(purchaseable);
                    await _context.SaveChangesAsync();
                }

                catch (DbUpdateConcurrencyException)
                {
                    if (!PurchaseableExists(purchaseable.PartNum))
                    {
                        return NotFound();
                    }

                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(ViewPurchaseable));
            }

            return View(purchaseableDto);
        }

        // Get Delete Page for a Purchasable
        public async Task<IActionResult> DeletePurchaseable(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pc = await _context.AvailableForPurchase.FindAsync(id);
            if (pc == null)
            {
                return NotFound();
            }

            var part = await _leg.GetPartByNum(pc.PartNum);
            pc.part = part;

            return View(pc);
        }

        [HttpPost, ActionName("DeletePurchaseable")]
        [ValidateAntiForgeryToken]
        // Handle deleteing a Purchasable
        public async Task<IActionResult> DeletePurchaseableConfirmed(int id)
        {
            var pc = await _context.AvailableForPurchase.FindAsync(id);
            if (pc != null)
            {
                _context.AvailableForPurchase.Remove(pc);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ViewPurchaseable));
        }




        // Return a view that displays all orders.
<<<<<<< HEAD
        public async Task<IActionResult> ViewOrders(string currentFilter, string orderStat, int? pageNumber)
        {
            if (orderStat != null)
            {
                pageNumber = 1;
            }

            else
            {
                orderStat = currentFilter;
            }

            ViewData["CurrentFilter"] = orderStat;

            var orders = from o in _context.Orders select o;

            if (!String.IsNullOrEmpty(orderStat))
            {
                orders = orders.Where(c => c.OrderStatus == orderStat);
            }

            int pageSize = 10;
            return View(await PaginatedList<Order>.CreateAsync(orders, pageNumber ?? 1, pageSize));
        }

        // View an order in detail.
        public async Task<IActionResult> OrderDetails(int? id)
        {
            if (id == null)
=======
        public async Task<IActionResult> ViewOrders()
        {
            return View(await _context.Orders.ToListAsync());
        }

        // View an order in detail.
        public async Task<IActionResult> OrderDetails(int? orderNum)
        {
            if (orderNum == null)
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
            {
                return NotFound();
            }

<<<<<<< HEAD
            var order = await _context.Orders.FirstOrDefaultAsync(e => e.Id == id);
=======
            var order = await _context.Orders.FirstOrDefaultAsync(e => e.Id == orderNum);
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
            if (order == null)
            {
                return NotFound();
            }

<<<<<<< HEAD
            var parts = _context.PartsOrdered.Where(p => p.OrderId == id);

            order.PartList = parts.ToList();
            foreach (var item in order.PartList)
            {
                item.part = await _leg.GetPartByNum(item.PartNum);
            }

=======
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
            return View(order);
        }








        // Helper function that checks if a bracket exists or not.
        private bool BracketExists(int id)
        {
            return _context.Brackets.Any(e => e.Id == id);
        }

        // Helper func
        private bool PurchaseableExists(int partNum)
        {
            return _context.AvailableForPurchase.Any(p => p.PartNum == partNum);
        }
    }
}

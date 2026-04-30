using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using GroceryApp.DAL;
using GroceryApp.Model;


namespace GroceryApp.Service
{
    
        public class GroceryService
        {
            public readonly GroceryApplicationContext _context;

            public GroceryService(GroceryApplicationContext context)
            {
                _context = context;
            }

           
            public List<GroceryModel> GetGroceriesByUser(int userId)
            {
                return _context.Groceries.Where(g => g.UserId == userId).ToList();
            }

            public List<GroceryModel> GetNext15DaysGroceries()
            {
                DateTime today = DateTime.Now;
                DateTime next15Days = today.AddDays(15);

                return _context.Groceries
                    .Where(g => g.RequiredDate >= today && g.RequiredDate <= next15Days)
                    .ToList();
            }
        }
    }


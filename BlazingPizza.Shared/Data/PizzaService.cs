using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazingPizza.Shared.Data
{
    public class PizzaService
    {
        private static readonly Pizza[] SamplePizzas = new[]
    {
        new Pizza {PizzaId = 1, Name = "Margherita", Description = "", Vegetarian = false, Vegan = false, Price = 14 },
        new Pizza {PizzaId = 1, Name = "Hawaiian", Description = "", Vegetarian = false, Vegan = false, Price = 11 },
        new Pizza {PizzaId = 1, Name = "Fiorentina", Description = "", Vegetarian = false, Vegan = false, Price = 10 },
        new Pizza { PizzaId = 1, Name = "Italiano", Description = "", Vegetarian = false, Vegan = false, Price = 12},
        new Pizza { PizzaId = 1, Name = "Pepperoni", Description = "", Vegetarian = false, Vegan = false, Price = 14},
    };

        public Task<Pizza[]> GetPizzasAsync()
        {
            return Task.FromResult(SamplePizzas);
        }
    }
}

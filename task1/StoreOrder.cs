

using System;
namespace ClassDemo;

public class StoreOrder :Order
{
    public override decimal CalculateTotal()
    {
        var total = products.Sum( product => product.Price * product.Quantity );

        var applyDiscount = ApplyDiscount(total);
        
        Total = applyDiscount;

        return applyDiscount;
    }

    public override decimal ApplyDiscount(decimal total)
    {
        return base.ApplyDiscount(total);
    }
}
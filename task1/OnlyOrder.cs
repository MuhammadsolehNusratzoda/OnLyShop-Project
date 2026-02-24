

using System;
namespace ClassDemo;
public class OnlyOrder : Order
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
        if(total >= 100)
        {
            return total - ( total * 0.15m );
        }

        return total;
    }
}
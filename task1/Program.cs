


using ClassDemo;

var onlyOrder = new OnlyOrder();

onlyOrder.OrderNumber = 101;

onlyOrder.products = new List<Product>()
{
    new(50,3),

    new(100,2),

    new(90,6)
};

onlyOrder.CalculateTotal();

onlyOrder.PrintOrderInfo();

var storeOrder = new StoreOrder();

storeOrder.OrderNumber = 102;

storeOrder.products = new List<Product>()
{
    new(50,3),

    new(100,2),
    
    new(90,6)
};

storeOrder.CalculateTotal();

storeOrder.PrintOrderInfo();
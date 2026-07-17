using Microsoft.AspNetCore.Mvc;
using StoreApp.Data;

namespace StoreApp.Controllers;

// Base route for every action you add below: api/customers
public class CustomersController : ControllerBase
{
    private readonly StoreContext _context;

    public CustomersController(StoreContext context)
    {
        _context = context;
    }

    // TODO 4 — GET api/customers/{id}/orders
    // Return all orders placed by the given customer. Each order should include
    // its items, shaped like:
    // {
    //   orderId, orderDate, total,
    //   items: [ { productId, productName, quantity, unitPrice, lineTotal } ]
    // }
    // `total` is the sum of (quantity * unitPrice) across the order's items.
    // Return 404 Not Found if the customer doesn't exist.


    // TODO 5 — GET api/customers/top-spenders?count=N
    // Return the top N customers ranked by total amount spent across ALL their
    // orders, descending. Default N to 3 if `count` isn't provided.
    // Response shape: [ { customerId, customerName, totalSpent } ]
}

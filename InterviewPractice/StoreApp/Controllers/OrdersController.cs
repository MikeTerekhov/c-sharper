using Microsoft.AspNetCore.Mvc;
using StoreApp.Data;

namespace StoreApp.Controllers;

// Base route for every action you add below: api/orders
public class OrdersController : ControllerBase
{
    private readonly StoreContext _context;

    public OrdersController(StoreContext context)
    {
        _context = context;
    }

    // TODO 6 — GET api/orders/{id}/total
    // Return the total cost of the order: sum of (quantity * unitPrice) across its items.
    // Response shape: { orderId, total }
    // Return 404 Not Found if the order doesn't exist.


    // TODO 7 — POST api/orders
    // Request body: { customerId, orderDate, items: [ { productId, quantity } ] }
    // For each item, look up the PRODUCT'S CURRENT PRICE in the database and use that
    // as the unit price — do not trust a client-supplied price (there isn't one).
    // Validate: customerId must exist, every productId must exist, every quantity must
    // be > 0. Return 400 Bad Request with a message if invalid.
    // On success, save the order with its items and return 201 Created with the
    // created order, including its computed total.


    // TODO 8 — GET api/orders/report/monthly
    // Group ALL orders by year + month of OrderDate, summing the revenue
    // (sum of quantity * unitPrice across each order's items) for each month.
    // Response shape: [ { year, month, totalRevenue } ], ordered chronologically
    // (oldest month first).
}

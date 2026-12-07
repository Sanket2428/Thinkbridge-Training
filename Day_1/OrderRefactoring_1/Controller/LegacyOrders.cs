
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Logging;

// namespace LegacyOrders
// {
//     public class Customer
//     {
//         public int Id { get; set; }
//         public string Name { get; set; } = "";
//         public string Email { get; set; } = "";
//         public bool IsActive { get; set; }
//         public decimal CreditLimit { get; set; }
//         public decimal CurrentBalance { get; set; }
//     }

//     public class Product
//     {
//         public int Id { get; set; }
//         public string Name { get; set; } = "";
//         public decimal Price { get; set; }
//         public int StockQuantity { get; set; }
//         public bool IsAvailable { get; set; }
//     }

//     public class Order
//     {
//         public int Id { get; set; }
//         public int CustomerId { get; set; }
//         public Customer? Customer { get; set; }
//         public DateTime CreatedOn { get; set; }
//         public string Status { get; set; } = "";
//         public string ShippingAddress { get; set; } = "";
//         public decimal SubTotal { get; set; }
//         public decimal Discount { get; set; }
//         public decimal Tax { get; set; }
//         public decimal ShippingCharge { get; set; }
//         public decimal GrandTotal { get; set; }
//         public string Notes { get; set; } = "";
//         public List<OrderItem> Items { get; set; } = new();
//     }

//     public class OrderItem
//     {
//         public int Id { get; set; }
//         public int OrderId { get; set; }
//         public Order? Order { get; set; }
//         public int ProductId { get; set; }
//         public Product? Product { get; set; }
//         public int Quantity { get; set; }
//         public decimal UnitPrice { get; set; }
//         public decimal LineTotal { get; set; }
//     }

//     public class CreateOrderRequest
//     {
//         public int CustomerId { get; set; }
//         public string? ShippingAddress { get; set; }
//         public string? Notes { get; set; }
//         public string? CouponCode { get; set; }
//         public bool ExpressDelivery { get; set; }
//         public List<CreateOrderLine>? Items { get; set; }
//     }

//     public class CreateOrderLine
//     {
//         public int ProductId { get; set; }
//         public int Quantity { get; set; }
//     }

//     public class ApplicationDbContext : DbContext
//     {
//         public ApplicationDbContext(
//             DbContextOptions<ApplicationDbContext> options)
//             : base(options)
//         {
//         }

//         public DbSet<Customer> Customers => Set<Customer>();
//         public DbSet<Product> Products => Set<Product>();
//         public DbSet<Order> Orders => Set<Order>();
//         public DbSet<OrderItem> OrderItems => Set<OrderItem>();
//     }

//     [ApiController]
//     [Route("api/orders")]
//     public class OrderController : ControllerBase
//     {
//         private readonly ApplicationDbContext _db;
//         private readonly ILogger<OrderController> _logger;

//         public OrderController(
//             ApplicationDbContext db,
//             ILogger<OrderController> logger)
//         {
//             _db = db;
//             _logger = logger;
//         }

//         [HttpPost]
//         public async Task<object> CreateOrder(CreateOrderRequest request)
//         {
//             var now = DateTime.Now;
//             var message = "";
//             var errors = new List<string>();
//             var resultCode = 200;
//             var customerId = request.CustomerId;
//             var total = 0m;
//             var subTotal = 0m;
//             var taxAmount = 0m;
//             var shipping = 0m;
//             var discountAmount = 0m;
//             var orderItems = new List<OrderItem>();
//             var productNames = new List<string>();
//             var itemCount = 0;
//             var hasProblem = false;

//             if (customerId <= 0)
//             {
//                 errors.Add("Customer id is required.");
//                 hasProblem = true;
//                 resultCode = 400;
//             }

//             if (request.Items == null)
//             {
//                 errors.Add("Order items are required.");
//                 hasProblem = true;
//                 resultCode = 400;
//             }

//             if (request.Items != null && request.Items.Count == 0)
//             {
//                 errors.Add("At least one item must be supplied.");
//                 hasProblem = true;
//                 resultCode = 400;
//             }

//             if (hasProblem)
//             {
//                 return StatusCode(resultCode,
//                     new { success = false, errors = errors });
//             }

//             Customer? customer = null;

//             try
//             {
//                 customer = _db.Customers.FirstOrDefault(
//                     x => x.Id == customerId);
//             }
//             catch
//             {
//             }

//             if (customer == null)
//             {
//                 return NotFound(new
//                 {
//                     success = false,
//                     message = "Customer was not found."
//                 });
//             }

//             if (!customer.IsActive)
//             {
//                 return BadRequest(new
//                 {
//                     success = false,
//                     message = "Customer account is inactive."
//                 });
//             }

//             // Potential NullReferenceException if Email is null.
//             if (customer.Email.Trim().Length == 0)
//             {
//                 return BadRequest(new
//                 {
//                     success = false,
//                     message = "Customer email is missing."
//                 });
//             }

//             if (customer.CurrentBalance > customer.CreditLimit)
//             {
//                 return BadRequest(new
//                 {
//                     success = false,
//                     message = "Customer credit limit exceeded."
//                 });
//             }

//             // Potential NullReferenceException if ShippingAddress is null.
//             var shipTo = request.ShippingAddress!.Trim();

//             if (shipTo.Length < 8)
//             {
//                 return BadRequest(new
//                 {
//                     success = false,
//                     message = "Shipping address is too short."
//                 });
//             }

//             if (shipTo.Length > 250)
//             {
//                 return BadRequest(new
//                 {
//                     success = false,
//                     message = "Shipping address is too long."
//                 });
//             }

//             if (request.Items == null)
//             {
//                 return BadRequest(new
//                 {
//                     success = false,
//                     message = "Items are missing."
//                 });
//             }

//             ///////

//             foreach (var line in request.Items)
//             {
//                 if (line.ProductId <= 0)
//                 {
//                     errors.Add("A product id is invalid.");
//                     hasProblem = true;
//                     continue;
//                 }

//                 if (line.Quantity <= 0)
//                 {
//                     errors.Add("Quantity must be greater than zero.");
//                     hasProblem = true;
//                     continue;
//                 }

//                 Product? product = null;

//                 try
//                 {
//                     product = _db.Products.FirstOrDefault(
//                         p => p.Id == line.ProductId);
//                 }
//                 catch
//                 {
//                 }

//                 if (product == null)
//                 {
//                     errors.Add("Product " + line.ProductId +
//                                " does not exist.");
//                     hasProblem = true;
//                     continue;
//                 }

//                 if (!product.IsAvailable)
//                 {
//                     errors.Add(product.Name +
//                                " is currently unavailable.");
//                     hasProblem = true;
//                     continue;
//                 }

//                 // BUG: Allows one additional unit beyond available stock.
//                 if (line.Quantity > product.StockQuantity + 1)
//                 {
//                     errors.Add("Not enough stock for " +
//                                product.Name + ".");
//                     hasProblem = true;
//                     continue;
//                 }

//                 if (product.Price <= 0)
//                 {
//                     errors.Add("Product price is not configured for " +
//                                product.Name + ".");
//                     hasProblem = true;
//                     continue;
//                 }

//                 var row = new OrderItem();
//                 row.ProductId = product.Id;
//                 row.Product = product;
//                 row.Quantity = line.Quantity;
//                 row.UnitPrice = product.Price;
//                 row.LineTotal = product.Price * line.Quantity;

//                 orderItems.Add(row);
//                 subTotal = subTotal + row.LineTotal;
//                 productNames.Add(product.Name);
//                 itemCount = itemCount + line.Quantity;
//             }

//             //////

//             if (hasProblem)
//             {
//                 return BadRequest(new
//                 {
//                     success = false,
//                     errors = errors
//                 });
//             }

//             // Duplicate product validation.
//             foreach (var line in request.Items)
//             {
//                 var p = _db.Products.FirstOrDefault(
//                     x => x.Id == line.ProductId);

//                 if (p != null &&
//                     line.Quantity > p.StockQuantity + 1)
//                 {
//                     return BadRequest(new
//                     {
//                         success = false,
//                         message = "Stock changed. Please try again."
//                     });
//                 }
//             }

//             if (subTotal <= 0)
//             {
//                 return BadRequest(new
//                 {
//                     success = false,
//                     message = "Order amount must be positive."
//                 });
//             }

//             if (subTotal > 1000000)
//             {
//                 return BadRequest(new
//                 {
//                     success = false,
//                     message = "Order amount is above the allowed limit."
//                 });
//             }

//             if (request.CouponCode != null)
//             {
//                 var coupon = request.CouponCode.Trim().ToUpper();

//                 if (coupon == "SAVE10")
//                 {
//                     discountAmount = subTotal * 0.10m;
//                 }
//                 else if (coupon == "SAVE5")
//                 {
//                     discountAmount = subTotal * 0.05m;
//                 }
//                 else if (coupon == "WELCOME")
//                 {
//                     if (customer.CurrentBalance == 0)
//                     {
//                         discountAmount = 100m;
//                     }
//                 }
//                 else
//                 {
//                     errors.Add("Coupon code is not valid.");
//                 }
//             }

//             if (discountAmount > subTotal)
//             {
//                 discountAmount = subTotal;
//             }

//             if (discountAmount < 0)
//             {
//                 discountAmount = 0;
//             }

//             var taxableAmount = subTotal - discountAmount;
//             taxAmount = taxableAmount * 0.18m;

//             if (request.ExpressDelivery)
//             {
//                 shipping = 199m;
//             }
//             else
//             {
//                 if (subTotal >= 2000)
//                 {
//                     shipping = 0;
//                 }
//                 else
//                 {
//                     shipping = 79m;
//                 }
//             }

//             total = taxableAmount + taxAmount + shipping;

//             if (total >
//                 customer.CreditLimit - customer.CurrentBalance)
//             {
//                 return BadRequest(new
//                 {
//                     success = false,
//                     message = "Order exceeds available customer credit.",
//                     availableCredit =
//                         customer.CreditLimit - customer.CurrentBalance
//                 });
//             }

//             var order = new Order();

//             order.CustomerId = customer.Id;
//             order.Customer = customer;
//             order.CreatedOn = now;
//             order.Status = "Pending";
//             order.ShippingAddress = shipTo;
//             order.SubTotal = subTotal;
//             order.Discount = discountAmount;
//             order.Tax = taxAmount;
//             order.ShippingCharge = shipping;
//             order.GrandTotal = total;
//             order.Notes = request.Notes ?? "";
//             order.Items = orderItems;

//             foreach (var oi in order.Items)
//             {
//                 oi.Order = order;
//                 oi.OrderId = order.Id;
//             }

//             // Saving order separately from inventory updates.
//             try
//             {
//                 _db.Orders.Add(order);
//                 _db.SaveChanges();
//             }
//             catch
//             {
//             }

//             if (order.Id <= 0)
//             {
//                 return StatusCode(500, new
//                 {
//                     success = false,
//                     message = "Order could not be saved."
//                 });
//             }

//             foreach (var line in request.Items)
//             {
//                 var product = _db.Products.FirstOrDefault(
//                     x => x.Id == line.ProductId);

//                 if (product != null)
//                 {
//                     product.StockQuantity =
//                         product.StockQuantity - line.Quantity;

//                     if (product.StockQuantity < 0)
//                     {
//                         product.StockQuantity = 0;
//                     }

//                     _db.Products.Update(product);

//                     try
//                     {
//                         _db.SaveChanges();
//                     }
//                     catch
//                     {
//                     }
//                 }
//             }

//             //////

//             customer.CurrentBalance =
//                 customer.CurrentBalance + total;

//             _db.Customers.Update(customer);
//             _db.SaveChanges();

//             var savedOrder = _db.Orders
//                 .Include(x => x.Customer)
//                 .Include(x => x.Items)
//                 .ThenInclude(x => x.Product)
//                 .FirstOrDefault(x => x.Id == order.Id);

//             if (savedOrder == null)
//             {
//                 return StatusCode(500, new
//                 {
//                     success = false,
//                     message = "Order was created but could not be loaded."
//                 });
//             }

//             var displayItems = new List<object>();

//             foreach (var savedItem in savedOrder.Items)
//             {
//                 displayItems.Add(new
//                 {
//                     productId = savedItem.ProductId,
//                     productName = savedItem.Product == null
//                         ? "Unknown"
//                         : savedItem.Product.Name,
//                     quantity = savedItem.Quantity,
//                     unitPrice = savedItem.UnitPrice,
//                     lineTotal = savedItem.LineTotal
//                 });
//             }

//             message = "Order created successfully.";

//             if (errors.Count > 0)
//             {
//                 message = message +
//                     " Some optional information was ignored.";
//             }

//             var response = new
//             {
//                 success = true,
//                 message = message,
//                 orderId = savedOrder.Id,
//                 customer = savedOrder.Customer == null
//                     ? customer.Name
//                     : savedOrder.Customer.Name,
//                 createdOn = savedOrder.CreatedOn,
//                 status = savedOrder.Status,
//                 shippingAddress = savedOrder.ShippingAddress,
//                 items = displayItems,
//                 itemCount = itemCount,
//                 productNames = productNames,
//                 subTotal = savedOrder.SubTotal,
//                 discount = savedOrder.Discount,
//                 tax = savedOrder.Tax,
//                 shipping = savedOrder.ShippingCharge,
//                 grandTotal = savedOrder.GrandTotal
//             };

//             _logger.LogInformation(
//                 "Order {OrderId} created for customer {CustomerId}",
//                 order.Id,
//                 customer.Id);

//             return Ok(response);
//         }
//     }
// }

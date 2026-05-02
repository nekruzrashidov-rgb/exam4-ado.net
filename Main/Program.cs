using Domain.Models;
using Infrastructure.Services;



//Customer


// var customer = new CustomerService();

// var cus1 = new Customers
// {
//     Id = 1,
//     FullName = "Nekruz Rashidov"
// };


// var cus2 = new Customers
// {
//     Id = 2,
//     FullName = "Ardasher Akmalzoda"
// };


// var cus3 = new Customers
// {
//     Id = 3,
//     FullName = "Furqon Xairidinzoda"
// };


// var cus4 = new Customers
// {
//     Id = 4,
//     FullName = "Ahmad Dodixudoev"
// };

// await customer.AddCustomer(cus1);
// await customer.AddCustomer(cus2);
// await customer.AddCustomer(cus3);
// await customer.AddCustomer(cus4);

// var getCustomer = await customer.GetCustomers();

// foreach(var c in getCustomer)
// {
//     System.Console.WriteLine($"Id : {c.Id}\tFull Name: {c.FullName}");
// }



// var cus5 = new Customers
// {
//     Id = 3,
//     FullName = "Iskandarzoda Hadyatulo"
// };



// await customer.UpdateCustomer(cus5);
// var getCustomer = await customer.GetCustomers();



// foreach(var c in getCustomer)
// {
//     System.Console.WriteLine($"Id : {c.Id}\tFull Name: {c.FullName}");
// }


// await customer.DeleteCustomer(2);
// var getCustomer = await customer.GetCustomers();

// foreach(var c in getCustomer)
// {
//     System.Console.WriteLine($"Id : {c.Id}\tFull Name: {c.FullName}");
// }







//Order

// var order = new OrderService();

// var or2 = new Orders
// {
//     Id = 2,
//     CustomerId = 2,
//     Amount = 99.9m,
// };

// var or3 = new Orders
// {
//     Id = 1,
//     CustomerId = 1,
//     Amount = 15.9m,
// };

// await order.AddOrder(or2);
// await order.AddOrder(or3);

// var getOrder = await order.GetOrders();
// foreach (var item in getOrder)
// {
//     System.Console.WriteLine($"Id: {item.Id}\tCustomerId: {item.CustomerId}\tAmount: {item.Amount}\tCreatedAt: {item.CreatedAt}");
// }


// await order.UpdateOrder(or3);
// var getOrder = await order.GetOrders();
// foreach (var item in getOrder)
// {
//     System.Console.WriteLine($"Id: {item.Id}\tCustomerId: {item.CustomerId}\tAmount: {item.Amount}\tCreatedAt: {item.CreatedAt}");
// }

// await order.DeleteOrder(1);
// var getOrder = await order.GetOrders();
// foreach (var item in getOrder)
// {
//     System.Console.WriteLine($"Id: {item.Id}\tCustomerId: {item.CustomerId}\tAmount: {item.Amount}\tCreatedAt: {item.CreatedAt}");
// }


var tasks = new TaskService();

// var getOrder = await tasks.GetAllOrders();
// foreach (var item in getOrder)
// {
//     System.Console.WriteLine($"{item.Id}, {}");
// }



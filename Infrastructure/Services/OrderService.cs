namespace Infrastructure.Services;
using Dapper;
using Domain.Models;
using Infrastructure.Data;
public class OrderService
{
    private readonly DataContext context = new(); 

    public async Task AddOrder(Orders order)
    {
        using var connection = context.GetConnection();
        connection.Open();

        if (order.Id <= 0)
        {
            System.Console.WriteLine("Id must greater then 0!");
            return;
        }


        if (order.CustomerId <= 0)
        {
            System.Console.WriteLine("CustomerId must greater then 0!");
            return;
        }


        if (order.Amount <= 0)
        {
            System.Console.WriteLine("Amount must greater then 0!");
            return;
        }

        const string checkSql = "select * from Orders where Id = @Id ";
        var existingOrders = connection.QueryFirstOrDefault<Orders>(checkSql, new { Id = order.Id});

        if (existingOrders != null)
        {
            System.Console.WriteLine("Order already exists!");
            return;
        }
    
        const string sql = "insert into Orders (CustomerId, Amount, CreatedAt) values (@CustomerId, @Amount, @CreatedAt)";
        connection.Execute(sql, order);    
    }


    public async Task<List<Orders>> GetOrders()
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "select * from Orders";
        return (await connection.QueryAsync<Orders>(sql)).ToList();
    }

    public async Task UpdateOrder(Orders order)
    {
        using var connection = context.GetConnection();
        connection.Open();

        
        if (order.Id <= 0)
        {
            System.Console.WriteLine("Id must greater then 0!");
            return;
        }


        if (order.CustomerId <= 0)
        {
            System.Console.WriteLine("CustomerId must greater then 0!");
            return;
        }


        if (order.Amount <= 0)
        {
            System.Console.WriteLine("Amount must greater then 0!");
            return;
        }

        const string checkSql = "select * from Orders where Id = @Id ";
        var existingOrders = connection.QueryFirstOrDefault<Orders>(checkSql, new { Id = order.Id});


        if (existingOrders != null)
        {
            System.Console.WriteLine("Order already exists!");
            return;
        }
    
        const string sql = "update Orders set CustomerId = @CustomerId, Amount = @Amount, CreatedAt = @CreatedAta where Id = @Id";
        await connection.ExecuteAsync(sql, order);
        }
    

     public async Task DeleteOrder(int OrderId)
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "delete from Orders where Id = @Id";
        await connection.ExecuteAsync(sql, new { Id = OrderId });
    }

   

   

}

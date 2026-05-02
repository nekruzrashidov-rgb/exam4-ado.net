namespace Infrastructure.Services;
using Domain.Models;
using Infrastructure.Data;
using Dapper;
using System.Data;
using Npgsql;


public class TaskService
{   
    private readonly DataContext context = new(); 

    public async Task GetAllOrders()
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = @"select o.Id, c.FullName, o.Amount, o.CreatedAt from Orders o
                            join Customers c on o.customerId = c.Id
                            group by o.Id, c.FullName, o.Amount ";

        var a = <decimal>        

    }

    public async Task GetSum()
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "select sum(Amount) from Orders";


    }
    
}

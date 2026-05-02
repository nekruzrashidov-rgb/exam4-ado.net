namespace Infrastructure.Services;
using Dapper;
using Domain.Models;
using Infrastructure.Data;
public class CustomerService
{
    private readonly DataContext context = new(); 


    public async Task AddCustomer(Customers customer)
    {
        using var connection = context.GetConnection();
        connection.Open();

        if (string.IsNullOrWhiteSpace(customer.FullName))
        {
            System.Console.WriteLine("FullName must not null!");
            return;
        }

        const string checkSql = "select * from Customers where Id = @Id ";
        var existingCustomers = connection.QueryFirstOrDefault<Customers>(checkSql, new { Id = customer.Id});

        if (existingCustomers != null)
        {
            System.Console.WriteLine("Customer already exists!");
            return;
        }
    
        const string sql = "insert into Customers (FullName) values (@FullName)";
        connection.Execute(sql, customer);    
    }


    public async Task<List<Customers>> GetCustomers()
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "select * from Customers";
        return (await connection.QueryAsync<Customers>(sql)).ToList();
    }

    public async Task UpdateCustomer(Customers customer)
    {
        using var connection = context.GetConnection();
        connection.Open();

        
        if (string.IsNullOrWhiteSpace(customer.FullName))
        {
            System.Console.WriteLine("FullName must not null!");
            return;
        }

        const string checkSql = "select * from Customers where FullName = @FullName and Id != @Id";
        var existingCustomers = connection.QueryFirstOrDefault<Customers>(checkSql, new { Id = customer.Id});

        if (existingCustomers != null)
        {
            System.Console.WriteLine("Customer already exists!");
            return;
        }

        const string sql = "update Customers set FullName = @FullName where Id = @Id";
        await connection.ExecuteAsync(sql, customer);
        }
    

     public async Task DeleteCustomer(int CustomerId)
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "delete from Customers where Id = @Id";
        await connection.ExecuteAsync(sql, new { Id = CustomerId });
    }

   

   

}

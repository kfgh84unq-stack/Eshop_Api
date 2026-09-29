using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Shop.Infrastructur.Persistent.Dapper;

public class DapperContext
{
    private readonly string _connentionString;

    public DapperContext(string connentionString)
    {
        _connentionString = connentionString;
    }

    public IDbConnection CreateConnection() => new SqlConnection(_connentionString);

    public string Inventories => "[seller].Inventories";
    public string OrderItems => "[order].Items";
    public string Product => "[product].Products";
    public string Seller => "[seller].Sellers";

}

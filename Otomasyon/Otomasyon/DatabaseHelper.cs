using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Collections;
using System.Diagnostics;
using System.Windows.Forms;
using System.Data.Odbc;
using System.Data.OleDb;
namespace Otomasyon
{
    public class DatabaseHelper
    {
        private string connectionString;
        public DatabaseHelper()
        {
            // App.config veya Web.config dosyasından bağlantı dizesini alır //Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\Edip\\OneDrive\\Masaüstü\\denebaglan.accdb"
            connectionString = "DSN=RetailSales;";
        }
        //kullancı register et. 
        public void Register_User(User user)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string querry = "INSERT INTO Users " +
                    "(usename,password,date_register) " +
                    "VALUES(@usename,@password,@dateReg)";
                using (SqlCommand command = new SqlCommand(querry, conn))
                {
                    command.Parameters.AddWithValue("@usename",user.username );
                    command.Parameters.AddWithValue("@password", user.password);
                    command.Parameters.AddWithValue("@dateReg", user.dateReg);
                    try { command.ExecuteNonQuery(); } catch 
                    {
                        throw new ArgumentException("Bu kullanıcı adı daha önce kullanılmış");
                     
                    }
                    
                    MessageBox.Show("Register Successfully!", "Infırmation Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                conn.Close();                
            }
        }
        //kulalncıyı doğrula
        public List<User> ValidateUser(User user)
        {
            List<User> users = new List<User>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            User user1 = new User
                            {
                                username = reader.GetString(2),
                                password = reader.GetString(3),
                            };    
                            users.Add(user1);
                            
                        }                      
                    }
                    
                }
            }
            return users;
        }

        //ürünleri product listesine ekler
        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                string query = "SELECT Kimlik,ProductCode,ProductName,CategoryID, Plu, UnitTypeID, PurchasePrice, SalesPrice FROM Product";
                using (OdbcCommand command = new OdbcCommand(query, connection))
                {
                    connection.Open();
                    using (OdbcDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                ID = reader.GetInt32(0),
                                ProductCode = reader.GetInt32(1),
                                ProductName = reader.GetString(2),
                                CategoryID = reader.GetInt32(3),
                                Plu = reader.GetInt32(4),
                                UnitTypeID = reader.GetInt32(5),
                                PurchasePrice = reader.GetDecimal(6),
                                SalesPrice = reader.GetDecimal(7),
                                
                            };
                            products.Add(product);
                        }
                    }
                }
            }

            return products;
        }
        //ürünleri stoklarıyla beraber ProductWithStock Listesine ekler
        public List<ProductWithStock> GetProductWithStok()
        {
            List<ProductWithStock> productsWithStock = new List<ProductWithStock>();

            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                string query = "select * from Product INNER JOIN Stock ON Product.Kimlik = Stock.ProductID";
                using (OdbcCommand command = new OdbcCommand(query, connection))
                {
                    connection.Open();
                    using (OdbcDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProductWithStock products = new ProductWithStock
                            {
                                ID = reader.GetInt32(0),
                                ProductCode = reader.GetInt32(1),
                                ProductName = reader.GetString(2),
                                CategoryID = reader.GetInt32(3),
                                Plu = reader.GetInt32(4),
                                UnitTypeID = reader.GetInt32(5),
                                PurchasePrice = reader.GetDecimal(6),
                                SalesPrice = reader.GetDecimal(7),
                                StockID = reader.GetInt32(8),
                                Quantity =reader.GetFloat(9),
                                ProductID = reader.GetInt32(10),

                            };
                            productsWithStock.Add(products);
                        }
                    }
                }
            }

            return productsWithStock;
        }
        //filtreleme yapmak için sorgu 
        public List<ProductWithStock> Filter(string ProductName)
        {
            List<ProductWithStock> productsWithStock = new List<ProductWithStock>();

            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                
                string query = "select * from Product INNER JOIN Stock ON Product.Kimlik = Stock.ProductID where Product.ProductName LIKE ? ";
                using (OdbcCommand command = new OdbcCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductName", "%" + ProductName + "%");
                    connection.Open();
                    using (OdbcDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProductWithStock products = new ProductWithStock
                            {
                                
                                ID = reader.GetInt32(0),
                                ProductCode = reader.GetInt32(1),
                                ProductName = reader.GetString(2),
                                CategoryID = reader.GetInt32(3),
                                Plu = reader.GetInt32(4),
                                UnitTypeID = reader.GetInt32(5),
                                PurchasePrice = reader.GetDecimal(6),
                                SalesPrice = reader.GetDecimal(7),
                                StockID = reader.GetInt32(8),
                                Quantity = reader.GetFloat(9),
                                ProductID = reader.GetInt32(10),
                            };
                            productsWithStock.Add(products);
                        }
                    }
                }
            }

            return productsWithStock;
        }
        //ürün ekler
        public int AddProduct(Product product)
        {
            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Product (ProductCode, ProductName, CategoryID, Plu, UnitTypeID, PurchasePrice,SalesPrice) VALUES (?, ?, ?, ?, ?, ?,?)";
                using (OdbcCommand command = new OdbcCommand(query, connection))
                {
                    
                    command.Parameters.AddWithValue("@ProductCode", product.ProductCode);
                    command.Parameters.AddWithValue("@ProductName", product.ProductName);
                    command.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                    command.Parameters.AddWithValue("@Plu", product.Plu);
                    command.Parameters.AddWithValue("@UnitTypeID", product.UnitTypeID);
                    command.Parameters.AddWithValue("@PurchasePrice", product.PurchasePrice);
                    command.Parameters.AddWithValue("@SalesPrice", product.SalesPrice);

                    string newquery = "SELECT SCOPE_IDENTITY";
                    using (OdbcCommand newcommand = new OdbcCommand(newquery, connection))
                    {
                        // Veri ekler veya günceller
                        int productID = Convert.ToInt32(newcommand.ExecuteScalar());
                        return productID;
                    }
                       
                    
                }
            }
        }
        //ürün güncellemeden önce plu numarası var mı bakar 
        public bool IsProductExistsByPLU(int plu)
        {
            string query = "SELECT COUNT(*) FROM Product WHERE Plu = ?";
            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                using (OdbcCommand command = new OdbcCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Plu", plu);
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }
        //ürün günceller
        public void UpdateProduct(Product product, float stokMiktar)
        {
            string query = "UPDATE Product SET " +
                           "ProductName = @ProductName, " +
                           "CategoryID = @CategoryID, " +
                           "Plu = @Plu, " +
                           "UnitTypeID = @UnitTypeID, " +
                           "PurchasePrice = @PurchasePrice, " +
                           "SalesPrice = @SalesPrice " +
                           "WHERE Plu = @Plu; ";
                          

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductName", product.ProductName);
                    command.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                    command.Parameters.AddWithValue("@Plu", product.Plu);
                    command.Parameters.AddWithValue("@UnitTypeID", product.UnitTypeID);
                    command.Parameters.AddWithValue("@PurchasePrice", product.PurchasePrice);
                    command.Parameters.AddWithValue("@SalesPrice", product.SalesPrice);
                    command.Parameters.AddWithValue("@Kimlik", product.ID);
                   

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        //stok miktarı ve urunID ekler
        public int AddStok(float Quantity, int ProductID)
        {
            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                string query = "INSERT INTO Stock (Quantity,ProductID) values(?,?)";
                using (OdbcCommand command = new OdbcCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Miktar", Quantity);
                    command.Parameters.AddWithValue("@UrunId", ProductID);
                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
        }
        //IsProductExists
        public bool IsProductExists(string productName)
        {
            string query = "SELECT COUNT(*) FROM Product WHERE ProductName = ?";
            using (OdbcConnection connection = new OdbcConnection(connectionString))
            {
                using (OdbcCommand command = new OdbcCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductName", productName);
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }
        //Ürün ID'sini getir
        public int GetProductID(int Plu)
        {
            string query = "SELECT Kimlik FROM Product WHERE Plu = ?;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Plu", Plu);

                    connection.Open();
                    int productID = Convert.ToInt32(command.ExecuteScalar());
                    
                    return productID;
                }
            }
        }
        //productID'ye göre stok siler
        public void DeleteStockByProductID(int UrunId)
        {
            string query = "DELETE FROM Stok WHERE UrunId = @UrunId;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UrunId", UrunId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        //ürün siler
        public void DeleteProductByPLU(int Plu)
        {
            string query1 = "DELETE FROM Product WHERE Plu = @Plu";
            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query1, connection))
                {
                  
                    command.Parameters.AddWithValue("@Plu", Plu);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        //plu'ya göre ürün getir
        public Product GetProductByPLU(int Plu)
        {
            string query = "SELECT * FROM Product WHERE Plu = @Plu;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Plu", Plu);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Product
                            {
                                ID = Convert.ToInt32(reader["Kimlik"]),
                                ProductName = reader["ProductName"].ToString(),
                                CategoryID = Convert.ToInt32(reader["CategoryID"]),
                                PurchasePrice = Convert.ToDecimal(reader["PurchasePrice"]),
                                SalesPrice = Convert.ToDecimal(reader["SalesPrice"]),
                                UnitTypeID = Convert.ToInt32(reader["UnitTypeID"]),
                                Plu = Convert.ToInt32(reader["Plu"])
                                // Diğer alanları doldur
                            };
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }
    }
}

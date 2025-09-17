using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otomasyon
{
    public class BusinessLogic
    {
        private DatabaseHelper dbHelper = new DatabaseHelper();
       
        //user ekler
        public void Add_User(User user)
        {
            if (string.IsNullOrWhiteSpace(user.username))
            {
                throw new ArgumentException("kullanıcı ismi boş olamaz!");
            }
            
            dbHelper.Register_User(user);
        }
        //Validate User

        //product listesini döndür
        public List<Product> GetAllProducts()
        {
            return dbHelper.GetAllProducts();
        }
        //ürünleri stoklarla beraber getirir 
        public List<ProductWithStock> GetProductWithStok()
        {
            return dbHelper.GetProductWithStok();
        }

        public List<ProductWithStock> WhenTextChanged(string ProductName)
        {
            return dbHelper.Filter(ProductName);
        }

        //ürün ekler
        public void AddProduct(Product product, float stokMiktar)
        {
            // İş kurallarını kontrol edebilir ve gerektiğinde verileri doğrulayabilirsiniz
            if (dbHelper.IsProductExistsByPLU(product.Plu))
            {
                throw new Exception("Bu Plu'da bir ürün zaten mevcut.");
            }
            if (dbHelper.IsProductExists(product.ProductName))
            {
                throw new Exception("Bu isimde bir ürün zaten mevcut.");
            }
            if (product.PurchasePrice <= 0)
            {
                throw new ArgumentException("Alış fiyatı sıfırdan büyük olmalıdır!");
            }
            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                throw new ArgumentException("Ürün ismi boş olamaz!");
            }
            // Yeni stok kaydı ekle ve yeni product'yi al
            int productId = dbHelper.AddProduct(product);
            dbHelper.AddStok(stokMiktar, productId);
        }
        
        //ürün günceller
        public void UpdateProduct(Product product, float stokMiktar)
        {
            if (!dbHelper.IsProductExistsByPLU(product.Plu))
            {
                throw new Exception("Bu PLU ile bir ürün bulunamadı.");
            }
            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                throw new ArgumentException("Ürün ismi boş olamaz!");
            }

            if (product.PurchasePrice <= 0)
            {
                throw new ArgumentException("Alış fiyatı sıfırdan büyük olmalıdır!");
            }

            // Ürün güncelleme işlemi yapılır.
            dbHelper.UpdateProduct(product, stokMiktar);
        }
        
    
        //ürün siler
        public void DeleteProductByPLU(int plu)
        {

            if (!dbHelper.IsProductExistsByPLU(plu))
            {
                throw new Exception("Bu PLU ile bir ürün bulunamadı.");
            }
            int productId = dbHelper.GetProductID(plu);
            dbHelper.DeleteStockByProductID(productId);
            dbHelper.DeleteProductByPLU(plu);
        }

        //plu'A GÖRE ÜRÜNLERİ GETİRİR
        public Product GetProductByPLU(int plu)
        {
            return dbHelper.GetProductByPLU(plu);
        }

    }
}

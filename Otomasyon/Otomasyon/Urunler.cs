using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otomasyon
{
    public partial class Urunler : UserControl
    {
        private BusinessLogic businessLogic = new BusinessLogic();
        List<ProductWithStock> product = new List<ProductWithStock>();

        public Urunler()
        {
            InitializeComponent();
          
            LoadProducts();
            

        }
        //ürün yükle
        private void LoadProducts()
        {
            product = businessLogic.GetProductWithStok();
            dataGridView1.DataSource = product;

        }

        //ürün ekleme butonu
        private void button1_Click(object sender, EventArgs e)
        {
            // Kullanıcıdan alınması gereken değerler
            
            try
            {
                string ProductName = textBox1.Text;
                decimal PurchasePrice = decimal.Parse(textBox3.Text);
                decimal SalesPrice = decimal.Parse(textBox4.Text);
                int Plu = int.Parse(textBox2.Text);
                float stokMiktar = float.Parse(textBox5.Text);
                int CategoryID = 0;
                int UnitTypeID = 0;

                if (comboBox1.SelectedItem == "paket")
                {
                    CategoryID = 1;
                    UnitTypeID = 1;
                }
                else if (comboBox1.SelectedItem == "dökmelik")
                {
                    CategoryID = 2;
                    UnitTypeID = 2;
                }
                else
                {
                    MessageBox.Show("Ürün cinsini Kontrol ediniz.");
                }
                Product product = new Product
                {
                    ProductName = ProductName,
                    PurchasePrice = PurchasePrice,
                    SalesPrice = SalesPrice,
                    CategoryID = CategoryID,
                    UnitTypeID = UnitTypeID,
                    Plu = Plu
                };
                businessLogic.AddProduct(product, stokMiktar);
                LoadProducts();
                MessageBox.Show("Ürün başarıyla eklendi.");
            }
            catch (ArgumentException ex)
            {

                MessageBox.Show("Hata: " + ex.Message);
            }
            catch (FormatException ex)
            {

                MessageBox.Show("Girdiğiniz değer doğru formatta değil: " + ex.Message);
            }
       
            catch (Exception ex)
            {

                MessageBox.Show("Bilinmeyen bir hata oluştu: " + ex.Message);
            }

      
        }
        //filtreleme için
        private void txtPLU_TextChanged(object sender, EventArgs e)
        {
            
            try
            {
                int plu = int.Parse(textBox6.Text.Trim());

                if (!string.IsNullOrEmpty(plu.ToString()))
                {
                    Product product = businessLogic.GetProductByPLU(plu);
                    if (product != null)
                    {
                        textBox2.Text = product.Plu.ToString();
                        textBox1.Text = product.ProductName;
                        textBox3.Text = product.PurchasePrice.ToString();
                        textBox4.Text = product.SalesPrice.ToString();
                        int item = product.CategoryID;
                        if (item == 1)
                        {
                            comboBox1.SelectedItem = "paket";
                        }
                        else if(item == 2){
                            comboBox1.SelectedItem = "dökmelik";
                        }
                    }
                    else
                    {
                        // Ürün bulunamazsa alanları temizle
                        textBox2.Text = "";
                        textBox1.Text = "";
                        textBox3.Text = "";
                        textBox4.Text = "";
                        comboBox1.SelectedIndex = -1;
                    }
                }
                else
                {
                     // TextBox boşsa alanları temizle
                }
            }
            catch (Exception ex)
            {
                
            }
        }

        //ürün güncelle butonu
        private void button2_Click(object sender, EventArgs e)
        {


            try
            {
                int Plu = int.Parse(textBox2.Text);
                string ProductName = textBox1.Text;
                decimal PurchasePrice = decimal.Parse(textBox3.Text);
                decimal SalesPrice = decimal.Parse(textBox4.Text);
                
                float stokMiktar = float.Parse(textBox5.Text);
                int CategoryID = 0;
                int UnitTypeID = 0;

                if (comboBox1.SelectedItem == "paket")
                {
                    CategoryID = 1;
                    UnitTypeID = 1;
                }
                else if (comboBox1.SelectedItem == "dökmelik")
                {
                    CategoryID = 2;
                    UnitTypeID = 2;
                }
                else
                {
                    MessageBox.Show("Ürün cinsini Kontrol ediniz.");
                }
                Product product = new Product
                {
                    ProductName = ProductName,
                    PurchasePrice = PurchasePrice,
                    SalesPrice = SalesPrice,
                    CategoryID = CategoryID,
                    UnitTypeID = UnitTypeID,
                    Plu = Plu
                };
                businessLogic.UpdateProduct(product, stokMiktar);
                LoadProducts();
                MessageBox.Show("Ürün başarıyla güncellendi.");
            }
            catch (ArgumentException ex)
            {

                MessageBox.Show("Hata: " + ex.Message);
            }
            catch (FormatException ex)
            {

                MessageBox.Show("Girdiğiniz değer doğru formatta değil: " + ex.Message);
            }

            catch (Exception ex)
            {

                MessageBox.Show("Bilinmeyen bir hata oluştu: " + ex.Message);
            }
        }

        //ürün siler
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                int plu =int.Parse(textBox7.Text);
                businessLogic.DeleteProductByPLU(plu);
                LoadProducts();
                MessageBox.Show("Ürün başarıyla silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void textChanged(object sender, EventArgs e)
        {
             product = businessLogic.WhenTextChanged(textBox8.Text.ToString());
             dataGridView1.DataSource = product;
            
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void MauseDown(object sender, MouseEventArgs e)
        {
            textBox6.Text = "";
        }


        private void MauseDownDelete(object sender, MouseEventArgs e)
        {
            textBox7.Text = "";
        }

   
    }
}

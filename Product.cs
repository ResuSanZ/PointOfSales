using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
public class Product
{
    public int ProductID { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }
    public byte[] ImageData { get; set; }  // Store image as byte array

    public Product(int id, string name, double price, int stock, byte[] imageData)
    {
        ProductID = id;
        Name = name;
        Price = price;
        Stock = stock;
        ImageData = imageData;
    }

    // Convert byte array to Image
    public Image GetImage()
    {
        if (ImageData == null || ImageData.Length == 0)
            return null;

        using (var ms = new MemoryStream(ImageData))
        {
            return Image.FromStream(ms);
        }
    }
}

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class AddProductForm : Form
    {
        private string _imageFile;
        private bool _editMode = false;
        private int _productId;

        public AddProductForm()     // Create new product form
        {
            InitializeComponent();

            this.DialogResult = DialogResult.Cancel;
        }
        public AddProductForm(ProductInfo product)  // Edit existing product form
        {
            InitializeComponent();

            _editMode = true;
            _productId = product.ID;

            nameTextBox.Text = product.Name;
            authorTextBox.Text = product.Author;
            priceNumericUpDown.Value = (decimal)product.Price;
            amountNumericUpDown.Value = (decimal)product.Amount;
            pagesNumericUpDown.Value = (decimal)product.Pages;
            yearNumericUpDown.Value = (decimal)product.Year;
            languageTextBox.Text = product.Language;
            isbnNumericUpDown.Value = (decimal)product.ISBN;
            descriptionTextBox.Text = product.Description;
            //productPictureBox.Image = ByteToImage(product.Picture);
            productPictureBox.Image = product.Picture == null ? null : ByteToImage(product.Picture);

            this.DialogResult = DialogResult.Cancel;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            ProductInfo book = new ProductInfo();

            book.ID = _productId;
            book.Name = nameTextBox.Text;
            book.Author = authorTextBox.Text;
            book.Price = Convert.ToDouble(priceNumericUpDown.Value);
            book.Amount = Convert.ToInt32(amountNumericUpDown.Value);
            book.Pages = Convert.ToInt32(pagesNumericUpDown.Value);
            book.Year = Convert.ToInt32(yearNumericUpDown.Value);
            book.Language = languageTextBox.Text;
            book.ISBN = Convert.ToInt64(isbnNumericUpDown.Value);
            book.Description = descriptionTextBox.Text;

            Image picture = productPictureBox.Image;
            book.Picture = picture == null ? null : ImageToByte(picture, System.Drawing.Imaging.ImageFormat.Jpeg);



            if (_editMode == true)
            {
                CreateProduct updateBook = new CreateProduct(book, "update");
                updateBook.Execute();
                MessageBox.Show("Knygos įrašas pakeistas");
            }
            else
            {
                CreateProduct insertBook = new CreateProduct(book, "create");
                insertBook.Execute();
                MessageBox.Show("Naujos knygos įrašas sukurtas");
            }

            this.DialogResult = DialogResult.OK;
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrEmpty(nameTextBox.Text))
            {
                MessageBox.Show("Būtina įvesti pavadinimą");
                return false;
            }

            if (string.IsNullOrEmpty(authorTextBox.Text))
            {
                MessageBox.Show("Būtina įvesti autorių");
                return false;
            }

            return true;
        }

        private void removePictureButton_Click(object sender, EventArgs e)
        {
            productPictureBox.Image = null;
            _imageFile = null;
        }

        private void addPictureButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog f = new OpenFileDialog();

            if (f.ShowDialog() == DialogResult.OK)
            {
                productPictureBox.Image = Image.FromFile(f.FileName);
                _imageFile = f.FileName;
                MessageBox.Show(_imageFile);
            }
        }

        public byte[] ImageToByte(Image image, System.Drawing.Imaging.ImageFormat format)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                // Convert Image to byte[]
                image.Save(ms, format);
                byte[] imageBytes = ms.ToArray();
                return imageBytes;
            }
        }
        public Image ByteToImage(byte[] imageBytes)
        {
            // Convert byte[] to Image
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            ms.Write(imageBytes, 0, imageBytes.Length);
            Image image = new Bitmap(ms);
            return image;
        }
    }
}
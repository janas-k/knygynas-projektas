using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class UCAdminProducts : UserControl
    {
        private List<ProductInfo> _productGridData;

        public UCAdminProducts()
        {
            InitializeComponent();

            try
            {
                DataGridViewImageColumn imgCol = (DataGridViewImageColumn)productsDataGridView.Columns["pictureDataGridViewImageColumn"];
                imgCol.ImageLayout = DataGridViewImageCellLayout.Stretch;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error casting column to image column: " + ex.Message);
            }

            RefreshProductTable();
        }

        public void RefreshProductTable()
        {
            ReadProductTable products = new ReadProductTable();
            _productGridData = products.Read();

            productsDataGridView.DataSource = _productGridData;
        }



        private void addProductButton_Click(object sender, EventArgs e)
        {
            AddProductForm form = new AddProductForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshProductTable();
            }
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string searchPattern = searchTextBox.Text;
            searchPattern = searchPattern.ToLower();

            if (searchPattern == "")
            {
                RefreshProductTable();
                return;
            }

            SearchProductTable products = new SearchProductTable(searchPattern);
            List<ProductInfo> productsFromDB = products.Read();

            productsDataGridView.DataSource = productsFromDB;
        }

        private void editProductButton_Click(object sender, EventArgs e)
        {
            if (productsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nepasirinkta jokia knyga");
                return;
            }

            int index = productsDataGridView.SelectedRows[0].Index;
            ProductInfo selectedProduct = _productGridData[index];

            AddProductForm form = new AddProductForm(selectedProduct);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshProductTable();
            }
        }

        private void removeProductButton_Click(object sender, EventArgs e)
        {
            if (productsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nepasirinkta jokia knyga");
                return;
            }

            string? selectedUserName = productsDataGridView.SelectedRows[0].Cells[2].Value.ToString();

            if (MessageBox.Show($"Pašalinti knygą \"{selectedUserName}\" ?", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                string? selectedIDString = productsDataGridView.SelectedRows[0].Cells[0].Value.ToString();
                int selectedID = Convert.ToInt32(selectedIDString);

                DeleteProduct userToDelete = new DeleteProduct(selectedID);
                userToDelete.Execute();

                RefreshProductTable();
            }
        }

        private void productsDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            productsDataGridView.ClearSelection();
        }
    }
}

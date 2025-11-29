using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace RestaurantManagement
{
    public enum TableStatus
    {
        Trống = 0, //Available
        CóNgười = 1, //Busy
        ĐặtTrước = 2 //Reserved
    }

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadTables();
        }

        private void LoadTables()
        {
            string connectionString = "server=.;database=RestaurantManagement;Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);

            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            sqlCommand.CommandText = "Select ID, Name, Status from [Table] order by ID";

            sqlConnection.Open();

            SqlDataReader reader = sqlCommand.ExecuteReader();

            this.DisplayTable(reader);

            sqlConnection.Close();
        }

        private void DisplayTable(SqlDataReader reader)
        {
            flpnTable.Controls.Clear();

            while (reader.Read())
            {
                int tableID = Convert.ToInt32(reader["ID"]);
                string tableName = reader["Name"].ToString();
                int statusInt = Convert.ToInt32(reader["Status"]);
                TableStatus status = (TableStatus)statusInt;

                UserControl ucTable = null;

                switch (status)
                {
                    case TableStatus.Trống:
                        ucTable = new ucTableAvailable();
                        break;
                    case TableStatus.CóNgười:
                        ucTable = new ucTableBusy();
                        break;
                    case TableStatus.ĐặtTrước:
                        ucTable = new ucTableReserved();
                        break;
                    default:
                        ucTable = new ucTableAvailable();
                        break;
                }

                if (ucTable != null)
                {
                    ucTable.Click += UcTable_Click;

                    if (ucTable is ucTableAvailable ucA)
                    {
                        ucA.TableID = tableID;
                        ucA.TableName = tableName;
                    }
                    else if (ucTable is ucTableBusy ucB)
                    {
                        ucB.TableID = tableID;
                        ucB.TableName = tableName;
                    }
                    else if (ucTable is ucTableReserved ucR)
                    {
                        ucR.TableID = tableID;
                        ucR.TableName = tableName;
                    }

                    flpnTable.Controls.Add(ucTable);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string connectionString = "server=.;database=RestaurantManagement;Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);

            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            int typeValue;
            if (txtStatus.Text == "Trống")
                typeValue = 0;
            else if (txtStatus.Text == "Có người")
                typeValue = 1;
            else if (txtStatus.Text == "Đặt trước")
                typeValue = 2;
            else
            {
                MessageBox.Show("Trạng thái không hợp lệ, chỉ có thể là Trống - Có người - Đặt trước");
                return;
            }

            sqlCommand.CommandText = "Insert into [Table] (Name, Status) values (N'" + txtName.Text + "', " + typeValue + ")";

            sqlConnection.Open();

            int numOfRowsEffected = sqlCommand.ExecuteNonQuery();

            sqlConnection.Close();

            if (numOfRowsEffected == 1)
            {
                MessageBox.Show("Thêm bàn thành công");
                LoadTables();

                txtName.Text = "";
                txtStatus.Text = "";
            }
            else
            {
                MessageBox.Show("Có lỗi khi thêm");
            }
        }

        private void UcTable_Click(object sender, EventArgs e)
        {
            UserControl clickedControl = null;

            if (sender is PictureBox pictureBox)
            {
                // Nếu click vào PictureBox, UserControl chứa nó là Parent
                clickedControl = (UserControl)pictureBox.Parent;
            }
            else if (sender is TextBox textBox)
            {
                // Nếu click vào TextBox, UserControl chứa nó là Parent
                clickedControl = (UserControl)textBox.Parent;
            }
            else if (sender is UserControl userControl)
            {
                // Nếu click trực tiếp vào UserControl (dù không thể trong trường hợp này)
                clickedControl = userControl;
            }

            // Lấy thông tin bàn và hiển thị lên ô nhập liệu
            if (clickedControl != null)
            {
                int tableID = -1;
                string tableName = "";
                int tableStatus = -1; // Để lưu giá trị số của TableStatus

                if (clickedControl is ucTableAvailable ucA)
                {
                    tableID = ucA.TableID;
                    tableName = ucA.TableName;
                    tableStatus = (int)TableStatus.Trống; // 0
                }
                else if (clickedControl is ucTableBusy ucB)
                {
                    tableID = ucB.TableID;
                    tableName = ucB.TableName;
                    tableStatus = (int)TableStatus.CóNgười; // 1
                }
                else if (clickedControl is ucTableReserved ucR)
                {
                    tableID = ucR.TableID;
                    tableName = ucR.TableName;
                    tableStatus = (int)TableStatus.ĐặtTrước; // 2
                }

                // Hiển thị thông tin lên TextBox của Form1
                if (tableID != -1)
                {
                    txtID.Text = tableID.ToString();
                    txtName.Text = tableName;
                    if ((int)tableStatus == 0)
                        txtStatus.Text = "Trống";
                    else if ((int)tableStatus == 1)
                        txtStatus.Text = "Có người";
                    else if ((int)tableStatus == 2)
                        txtStatus.Text = "Đặt trước";

                    LoadBill(tableID);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string connectionString = "server=.;database=RestaurantManagement;Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);

            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            int typeValue;
            if (txtStatus.Text == "Trống")
                typeValue = 0;
            else if (txtStatus.Text == "Có người")
                typeValue = 1;
            else if (txtStatus.Text == "Đặt trước")
                typeValue = 2;
            else
            {
                MessageBox.Show("Trạng thái không hợp lệ, chỉ có thể là Trống - Có người - Đặt trước");
                return;
            }

            sqlCommand.CommandText = "Update [Table] set Name = N'" + txtName.Text + "', Status = " + typeValue + " where ID = " + txtID.Text;

            sqlConnection.Open();

            int numOfRowsEffected = sqlCommand.ExecuteNonQuery();

            sqlConnection.Close();

            if (numOfRowsEffected == 1)
            {
                MessageBox.Show("Cập nhật thành công");
                LoadTables();

                txtID.Text = "";
                txtName.Text = "";
                txtStatus.Text = "";
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại");
            }
        }

        private void brnDelete_Click(object sender, EventArgs e)
        {
            string connectionString = "server=.;database=RestaurantManagement;Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);

            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            sqlCommand.CommandText = "Delete from [Table] where ID = " + txtID.Text;

            sqlConnection.Open();

            int numOfRowsEffected = sqlCommand.ExecuteNonQuery();

            sqlConnection.Close();

            if (numOfRowsEffected == 1)
            {
                MessageBox.Show("Xóa thành công");
                LoadTables();

                txtID.Text = "";
                txtName.Text = "";
                txtStatus.Text = "";
            }
            else
            {
                MessageBox.Show("Xóa thất bại");
            }
        }

        private void LoadBill(int tableID)
        {
            string connectionString = "server=.;database=RestaurantManagement;Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);

            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            sqlCommand.CommandText = "Select ID from Bills where TableID = " + tableID + " and Status = 0";

            sqlConnection.Open();

            object billIDObj = sqlCommand.ExecuteScalar();

            if (billIDObj == null || billIDObj == DBNull.Value) 
            {
                lvHoaDon.Items.Clear();
                sqlConnection.Close();
                return;
            }

            int billID = Convert.ToInt32(billIDObj);

            sqlCommand.CommandText = "Select f.Name, f.Unit, bd.Quantity, f.Price, bd.Quantity * f.Price as Amount " +
                                   "From Food f, BillDetails bd " +
                                   "Where f.ID = bd.FoodID and bd.InvoiceID = " + billID;

            SqlDataReader reader = sqlCommand.ExecuteReader();

            this.DisplayBills(reader);

            sqlConnection.Close();
        }

        private void DisplayBills(SqlDataReader reader)
        {
            lvHoaDon.Items.Clear();

            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader[0].ToString());

                lvHoaDon.Items.Add(item);

                item.SubItems.Add(reader[1].ToString());
                item.SubItems.Add(reader[2].ToString());
                item.SubItems.Add(reader[3].ToString());
                item.SubItems.Add(reader[4].ToString());
            }
        }
    }
}

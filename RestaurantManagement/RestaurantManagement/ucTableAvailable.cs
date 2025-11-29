using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class ucTableAvailable : UserControl
    {
        public int TableID { get; set; }

        public string TableName
        {
            get => txtTableName.Text;
            set => txtTableName.Text = value;
        }

        public ucTableAvailable()
        {
            InitializeComponent();

            this.pictureBox1.Click += (sender, e) => OnClick(e); 
            this.txtTableName.Click += (sender, e) => OnClick(e);

        }
    }
}

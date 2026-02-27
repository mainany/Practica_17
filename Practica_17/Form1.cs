using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Practica_17.BuilderBurger;
using Practica_17.FolderModel;

namespace Practica_17
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        ModelEF model = new ModelEF();

        private void LoadData(int n)
        {
            comboBoxBurger.SelectedIndex = n;
            dataGridView1.DataSource = model.Burgers.ToList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData(0);
        }
      
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            BurgerBuilder burgerBuilder = new BurgerBuilder();
            BurgerDirector burgerDirector = new BurgerDirector(burgerBuilder);

            int n = comboBoxBurger.SelectedIndex;
            if (comboBoxBurger.SelectedItem.ToString() == "Бургер стандартный")
                burgerDirector.BuildDefault();
            else
                burgerDirector.BuildWithBeacon();

            try
            {
                model.Burgers.Add(burgerBuilder.GetBurgers());
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);            
            }
            LoadData(n);
        }
    }
}

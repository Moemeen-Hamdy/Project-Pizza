using System;
using System.Windows.Forms;

namespace ProjectPizza
{
    public partial class frmOrder_Pizza : Form
    {
        public frmOrder_Pizza()
        {
            InitializeComponent();
            rbMeduim.Checked = true;

            rbThin_Crust.Checked = true;

            rbEat_In.Checked = true;
        }

        public float getSelectedSizePrice()
        {
            if (rbSmall.Checked)
                return Convert.ToSingle(rbSmall.Tag);
            else if (rbMeduim.Checked)
                return Convert.ToSingle(rbMeduim.Tag);
            else
                return Convert.ToSingle(rbLarg.Tag);

        }

        public float CalculateToppingPrice()
        {
            float ToppingPrice = 0;

            if (rbExtra_Chees.Checked)
            {
                ToppingPrice += Convert.ToSingle(rbExtra_Chees.Tag);
            }
            if (rbMushrooms.Checked)
            {
                ToppingPrice += Convert.ToSingle(rbMushrooms.Tag);
            }
            if (rbTomatoes.Checked)
            {
                ToppingPrice += Convert.ToSingle(rbTomatoes.Tag);
            }
            if (rbOnion.Checked)
            {
                ToppingPrice += Convert.ToSingle(rbOnion.Tag);
            }
            if (rbOlives.Checked)
            {
                ToppingPrice += Convert.ToSingle(rbOlives.Tag);
            }
            if (rbGreen_Peppers.Checked)
            {
                ToppingPrice += Convert.ToSingle(rbGreen_Peppers.Tag);
            }
            return ToppingPrice;
        }

        public float getSelectedCrustPrice()
        {
            if (rbThink_Crust.Checked)
            {
                return Convert.ToSingle(rbThink_Crust.Tag);
            }
            else
                return Convert.ToSingle(rbThin_Crust.Tag);

        }

        public float CalculateTotalPrice()
        {
            float totalPrice = 0;
            float RequiredPiz = (float)Convert.ToDouble(numericUpDown1.Value);
            if (RequiredPiz != 0)
                return totalPrice = RequiredPiz * (getSelectedSizePrice() + CalculateToppingPrice() + getSelectedCrustPrice());
            else
                return totalPrice;
           
        }

        public void UpdateTotalprice()
        {
            lblTotalPrice.Text = "$" + CalculateTotalPrice().ToString();
        }

        public string UpdateCrust()
        {
            UpdateTotalprice();

            if (rbThin_Crust.Checked)
            {
               return lblCurust.Text = "Thin Crust";
            }
            else
                return lblCurust.Text = "Think Crust";

        }

        public string UpdateSize()
        {
            UpdateTotalprice();
            string sSize = "";

            if (rbSmall.Checked)
            {
               return lblSize.Text = sSize = "Small";
                
            }
            if (rbMeduim.Checked)
            {
                return lblSize.Text = sSize = "Meduim";
                
            }
            if (rbLarg.Checked)
            {
                  return lblSize.Text = sSize = "Larg";
              
            }
            return sSize = "Meduim";

        }

        public string UpdateTopping()
        {
            UpdateTotalprice();

            byte Count = 0;
            string sTopping = "";
            if (rbExtra_Chees.Checked)
            {
                Count++;
                sTopping += " Extra Chees" + (Count % 2 == 0 ? ",\n" : ",");
            }
            if (rbMushrooms.Checked)
            {
                Count++;
                sTopping += " Mushrooms" + (Count % 2 == 0 ? ",\n" : ",");

            }
            if (rbTomatoes.Checked)
            {
                Count++;
                sTopping += " Tomatoes" + (Count % 2 == 0 ? ",\n" : ",");

            }
            if (rbOnion.Checked)
            {
                Count++;
                sTopping += " Onion" + (Count % 2 == 0 ? ",\n" : ",");

            }
            if (rbOlives.Checked)
            {
                Count++;
                sTopping += " Olives" + (Count % 2 == 0 ? ",\n" : ",");

            }
            if (rbGreen_Peppers.Checked)
            {
                Count++;
                sTopping += " Green Peppers" + (Count % 2 == 0 ? ",\n" : ",");

            }
            if (sTopping.StartsWith(","))
            {
                sTopping = sTopping.Substring(1, sTopping.Length - 1).Trim();
            }
            if (sTopping =="") 
            {
                 sTopping = "No Topping";
            }
            lblTopping.Text = sTopping;

            return sTopping;

        }

        public string UpdateWhereToEat()
        {

            if (rbEat_In.Checked)
            {
               return lblWhere.Text = "Eat In";
            }
            else
                return lblWhere.Text = "Take out";

        }

        void ResetForm()
        {
            gpToppings.Enabled = true;
            gbSize.Enabled = true;
            gbCrust_Type.Enabled = true;
            gbWhere_To_Eat.Enabled = true;

            rbMeduim.Checked = true;

            rbMushrooms.Checked = false;
            rbExtra_Chees.Checked = false;
            rbGreen_Peppers.Checked = false;
            rbOlives.Checked = false;
            rbOnion.Checked = false;
            rbTomatoes.Checked = false;

            rbThin_Crust.Checked = true;

            rbEat_In.Checked = true;

            bGet_Recept.Enabled = true;

        }
        private void bOrder_Pizza_Click(object sender, EventArgs e)
        {
            frmRecept frm = new frmRecept(this);
            frm.ShowDialog();

        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
            getSelectedSizePrice();

        }

        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
            getSelectedSizePrice();

        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
            getSelectedSizePrice();

        }

        private void rbThin_Crust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThink_Crust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();

        }

        private void rbExtra_Chees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();
        }

        private void rbMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();

        }

        private void rbTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();

        }

        private void rbOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();

        }

        private void rbOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();

        }

        private void rbGreen_Peppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();

        }

        private void rbEat_In_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTake_Out_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();

        }

        private void lblSize_Click(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void bReset_From_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

       

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            lblReq.Text = numericUpDown1.Value.ToString();
            lblTotalPrice.Text = CalculateTotalPrice().ToString();
        }
        public string UpdateRequiredPiz()
        { 
           return numericUpDown1.Value.ToString();

        }
        
    }
}

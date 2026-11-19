using System;
using System.Windows.Forms;

namespace ProjectPizza
{
    public partial class frmRecept : Form
    {
        frmOrder_Pizza _frmOrder_Pizza;

        DateTime date= DateTime.Now;

        public frmRecept(frmOrder_Pizza frmOrderPizza)
        {
            InitializeComponent();
            _frmOrder_Pizza = frmOrderPizza;
            lblSize.Text = _frmOrder_Pizza.UpdateSize();
            lblTopping.Text = _frmOrder_Pizza.UpdateTopping();
            lblCurust.Text = _frmOrder_Pizza.UpdateCrust();
            lblWhere.Text = _frmOrder_Pizza.UpdateWhereToEat();
            lblTotalPrice.Text = "$" + _frmOrder_Pizza.CalculateTotalPrice().ToString();
            lblTime.Text = date.ToString();
            lblReq.Text= _frmOrder_Pizza.UpdateRequiredPiz();

        }

        
    }
}

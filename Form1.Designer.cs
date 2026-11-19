namespace ProjectPizza
{
    partial class frmOrder_Pizza
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOrder_Pizza));
            this.lbTitel = new System.Windows.Forms.Label();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.rbMeduim = new System.Windows.Forms.RadioButton();
            this.rbLarg = new System.Windows.Forms.RadioButton();
            this.rbThin_Crust = new System.Windows.Forms.RadioButton();
            this.rbThink_Crust = new System.Windows.Forms.RadioButton();
            this.rbEat_In = new System.Windows.Forms.RadioButton();
            this.rbTake_Out = new System.Windows.Forms.RadioButton();
            this.gbSize = new System.Windows.Forms.GroupBox();
            this.gbCrust_Type = new System.Windows.Forms.GroupBox();
            this.gbWhere_To_Eat = new System.Windows.Forms.GroupBox();
            this.rbExtra_Chees = new System.Windows.Forms.CheckBox();
            this.rbMushrooms = new System.Windows.Forms.CheckBox();
            this.rbTomatoes = new System.Windows.Forms.CheckBox();
            this.rbGreen_Peppers = new System.Windows.Forms.CheckBox();
            this.rbOlives = new System.Windows.Forms.CheckBox();
            this.rbOnion = new System.Windows.Forms.CheckBox();
            this.gpToppings = new System.Windows.Forms.GroupBox();
            this.bGet_Recept = new System.Windows.Forms.Button();
            this.bReset_From = new System.Windows.Forms.Button();
            this.lbTotal_Price = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lbSize = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lpToppeng = new System.Windows.Forms.Label();
            this.lbCrust = new System.Windows.Forms.Label();
            this.lbWhere_To_Eat = new System.Windows.Forms.Label();
            this.lblWhere = new System.Windows.Forms.Label();
            this.lblCurust = new System.Windows.Forms.Label();
            this.lblTopping = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblReq = new System.Windows.Forms.Label();
            this.gbSize.SuspendLayout();
            this.gbCrust_Type.SuspendLayout();
            this.gbWhere_To_Eat.SuspendLayout();
            this.gpToppings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTitel
            // 
            this.lbTitel.AutoSize = true;
            this.lbTitel.BackColor = System.Drawing.Color.Transparent;
            this.lbTitel.Font = new System.Drawing.Font("Snap ITC", 28.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitel.ForeColor = System.Drawing.Color.DarkRed;
            this.lbTitel.Location = new System.Drawing.Point(101, 9);
            this.lbTitel.Name = "lbTitel";
            this.lbTitel.Size = new System.Drawing.Size(573, 61);
            this.lbTitel.TabIndex = 0;
            this.lbTitel.Text = "MAKE YOUR PIZZA";
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Location = new System.Drawing.Point(6, 27);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(62, 22);
            this.rbSmall.TabIndex = 1;
            this.rbSmall.TabStop = true;
            this.rbSmall.Tag = "30";
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // rbMeduim
            // 
            this.rbMeduim.AutoSize = true;
            this.rbMeduim.Location = new System.Drawing.Point(6, 54);
            this.rbMeduim.Name = "rbMeduim";
            this.rbMeduim.Size = new System.Drawing.Size(80, 22);
            this.rbMeduim.TabIndex = 2;
            this.rbMeduim.TabStop = true;
            this.rbMeduim.Tag = "40";
            this.rbMeduim.Text = "Meduim";
            this.rbMeduim.UseVisualStyleBackColor = true;
            this.rbMeduim.CheckedChanged += new System.EventHandler(this.rbMeduim_CheckedChanged);
            // 
            // rbLarg
            // 
            this.rbLarg.AutoSize = true;
            this.rbLarg.Location = new System.Drawing.Point(6, 81);
            this.rbLarg.Name = "rbLarg";
            this.rbLarg.Size = new System.Drawing.Size(57, 22);
            this.rbLarg.TabIndex = 3;
            this.rbLarg.TabStop = true;
            this.rbLarg.Tag = "50";
            this.rbLarg.Text = "Larg";
            this.rbLarg.UseVisualStyleBackColor = true;
            this.rbLarg.CheckedChanged += new System.EventHandler(this.rbLarg_CheckedChanged);
            // 
            // rbThin_Crust
            // 
            this.rbThin_Crust.AutoSize = true;
            this.rbThin_Crust.Location = new System.Drawing.Point(6, 27);
            this.rbThin_Crust.Name = "rbThin_Crust";
            this.rbThin_Crust.Size = new System.Drawing.Size(96, 22);
            this.rbThin_Crust.TabIndex = 4;
            this.rbThin_Crust.TabStop = true;
            this.rbThin_Crust.Text = "Thin Crust";
            this.rbThin_Crust.UseVisualStyleBackColor = true;
            this.rbThin_Crust.CheckedChanged += new System.EventHandler(this.rbThin_Crust_CheckedChanged);
            // 
            // rbThink_Crust
            // 
            this.rbThink_Crust.AutoSize = true;
            this.rbThink_Crust.Location = new System.Drawing.Point(6, 55);
            this.rbThink_Crust.Name = "rbThink_Crust";
            this.rbThink_Crust.Size = new System.Drawing.Size(103, 22);
            this.rbThink_Crust.TabIndex = 5;
            this.rbThink_Crust.TabStop = true;
            this.rbThink_Crust.Tag = "10";
            this.rbThink_Crust.Text = "Think Crust";
            this.rbThink_Crust.UseVisualStyleBackColor = true;
            this.rbThink_Crust.CheckedChanged += new System.EventHandler(this.rbThink_Crust_CheckedChanged);
            // 
            // rbEat_In
            // 
            this.rbEat_In.AutoSize = true;
            this.rbEat_In.Location = new System.Drawing.Point(6, 27);
            this.rbEat_In.Name = "rbEat_In";
            this.rbEat_In.Size = new System.Drawing.Size(69, 22);
            this.rbEat_In.TabIndex = 6;
            this.rbEat_In.TabStop = true;
            this.rbEat_In.Text = "Eat In";
            this.rbEat_In.UseVisualStyleBackColor = true;
            this.rbEat_In.CheckedChanged += new System.EventHandler(this.rbEat_In_CheckedChanged);
            // 
            // rbTake_Out
            // 
            this.rbTake_Out.AutoSize = true;
            this.rbTake_Out.Location = new System.Drawing.Point(138, 27);
            this.rbTake_Out.Name = "rbTake_Out";
            this.rbTake_Out.Size = new System.Drawing.Size(91, 22);
            this.rbTake_Out.TabIndex = 7;
            this.rbTake_Out.TabStop = true;
            this.rbTake_Out.Text = "Take Out";
            this.rbTake_Out.UseVisualStyleBackColor = true;
            this.rbTake_Out.CheckedChanged += new System.EventHandler(this.rbTake_Out_CheckedChanged);
            // 
            // gbSize
            // 
            this.gbSize.BackColor = System.Drawing.Color.Transparent;
            this.gbSize.Controls.Add(this.rbSmall);
            this.gbSize.Controls.Add(this.rbMeduim);
            this.gbSize.Controls.Add(this.rbLarg);
            this.gbSize.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSize.Location = new System.Drawing.Point(33, 108);
            this.gbSize.Name = "gbSize";
            this.gbSize.Size = new System.Drawing.Size(90, 124);
            this.gbSize.TabIndex = 8;
            this.gbSize.TabStop = false;
            this.gbSize.Text = "Size";
            // 
            // gbCrust_Type
            // 
            this.gbCrust_Type.BackColor = System.Drawing.Color.Transparent;
            this.gbCrust_Type.Controls.Add(this.rbThin_Crust);
            this.gbCrust_Type.Controls.Add(this.rbThink_Crust);
            this.gbCrust_Type.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCrust_Type.Location = new System.Drawing.Point(39, 251);
            this.gbCrust_Type.Name = "gbCrust_Type";
            this.gbCrust_Type.Size = new System.Drawing.Size(135, 100);
            this.gbCrust_Type.TabIndex = 9;
            this.gbCrust_Type.TabStop = false;
            this.gbCrust_Type.Text = "Crust Type";
            // 
            // gbWhere_To_Eat
            // 
            this.gbWhere_To_Eat.BackColor = System.Drawing.Color.Transparent;
            this.gbWhere_To_Eat.Controls.Add(this.rbEat_In);
            this.gbWhere_To_Eat.Controls.Add(this.rbTake_Out);
            this.gbWhere_To_Eat.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbWhere_To_Eat.Location = new System.Drawing.Point(252, 251);
            this.gbWhere_To_Eat.Name = "gbWhere_To_Eat";
            this.gbWhere_To_Eat.Size = new System.Drawing.Size(277, 59);
            this.gbWhere_To_Eat.TabIndex = 10;
            this.gbWhere_To_Eat.TabStop = false;
            this.gbWhere_To_Eat.Text = "Where To Eat";
            // 
            // rbExtra_Chees
            // 
            this.rbExtra_Chees.AutoSize = true;
            this.rbExtra_Chees.Location = new System.Drawing.Point(6, 27);
            this.rbExtra_Chees.Name = "rbExtra_Chees";
            this.rbExtra_Chees.Size = new System.Drawing.Size(109, 22);
            this.rbExtra_Chees.TabIndex = 11;
            this.rbExtra_Chees.Tag = "5";
            this.rbExtra_Chees.Text = "Extra Chees";
            this.rbExtra_Chees.UseVisualStyleBackColor = true;
            this.rbExtra_Chees.CheckedChanged += new System.EventHandler(this.rbExtra_Chees_CheckedChanged);
            // 
            // rbMushrooms
            // 
            this.rbMushrooms.AutoSize = true;
            this.rbMushrooms.Location = new System.Drawing.Point(6, 56);
            this.rbMushrooms.Name = "rbMushrooms";
            this.rbMushrooms.Size = new System.Drawing.Size(106, 22);
            this.rbMushrooms.TabIndex = 12;
            this.rbMushrooms.Tag = "5";
            this.rbMushrooms.Text = "Mushrooms";
            this.rbMushrooms.UseVisualStyleBackColor = true;
            this.rbMushrooms.CheckedChanged += new System.EventHandler(this.rbMushrooms_CheckedChanged);
            // 
            // rbTomatoes
            // 
            this.rbTomatoes.AutoSize = true;
            this.rbTomatoes.Location = new System.Drawing.Point(6, 85);
            this.rbTomatoes.Name = "rbTomatoes";
            this.rbTomatoes.Size = new System.Drawing.Size(97, 22);
            this.rbTomatoes.TabIndex = 13;
            this.rbTomatoes.Tag = "5";
            this.rbTomatoes.Text = "Tomatoes";
            this.rbTomatoes.UseVisualStyleBackColor = true;
            this.rbTomatoes.CheckedChanged += new System.EventHandler(this.rbTomatoes_CheckedChanged);
            // 
            // rbGreen_Peppers
            // 
            this.rbGreen_Peppers.AutoSize = true;
            this.rbGreen_Peppers.Location = new System.Drawing.Point(138, 85);
            this.rbGreen_Peppers.Name = "rbGreen_Peppers";
            this.rbGreen_Peppers.Size = new System.Drawing.Size(126, 22);
            this.rbGreen_Peppers.TabIndex = 16;
            this.rbGreen_Peppers.Tag = "5";
            this.rbGreen_Peppers.Text = "Green Peppers";
            this.rbGreen_Peppers.UseVisualStyleBackColor = true;
            this.rbGreen_Peppers.CheckedChanged += new System.EventHandler(this.rbGreen_Peppers_CheckedChanged);
            // 
            // rbOlives
            // 
            this.rbOlives.AutoSize = true;
            this.rbOlives.Location = new System.Drawing.Point(138, 56);
            this.rbOlives.Name = "rbOlives";
            this.rbOlives.Size = new System.Drawing.Size(68, 22);
            this.rbOlives.TabIndex = 15;
            this.rbOlives.Tag = "5";
            this.rbOlives.Text = "Olives";
            this.rbOlives.UseVisualStyleBackColor = true;
            this.rbOlives.CheckedChanged += new System.EventHandler(this.rbOlives_CheckedChanged);
            // 
            // rbOnion
            // 
            this.rbOnion.AutoSize = true;
            this.rbOnion.Location = new System.Drawing.Point(138, 27);
            this.rbOnion.Name = "rbOnion";
            this.rbOnion.Size = new System.Drawing.Size(67, 22);
            this.rbOnion.TabIndex = 14;
            this.rbOnion.Tag = "5";
            this.rbOnion.Text = "Onion";
            this.rbOnion.UseVisualStyleBackColor = true;
            this.rbOnion.CheckedChanged += new System.EventHandler(this.rbOnion_CheckedChanged);
            // 
            // gpToppings
            // 
            this.gpToppings.BackColor = System.Drawing.Color.Transparent;
            this.gpToppings.Controls.Add(this.rbTomatoes);
            this.gpToppings.Controls.Add(this.rbGreen_Peppers);
            this.gpToppings.Controls.Add(this.rbMushrooms);
            this.gpToppings.Controls.Add(this.rbOlives);
            this.gpToppings.Controls.Add(this.rbExtra_Chees);
            this.gpToppings.Controls.Add(this.rbOnion);
            this.gpToppings.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.gpToppings.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpToppings.Location = new System.Drawing.Point(246, 105);
            this.gpToppings.Name = "gpToppings";
            this.gpToppings.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.gpToppings.Size = new System.Drawing.Size(277, 124);
            this.gpToppings.TabIndex = 17;
            this.gpToppings.TabStop = false;
            this.gpToppings.Text = "Toppings";
            // 
            // bGet_Recept
            // 
            this.bGet_Recept.BackColor = System.Drawing.Color.Transparent;
            this.bGet_Recept.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bGet_Recept.Location = new System.Drawing.Point(246, 383);
            this.bGet_Recept.Name = "bGet_Recept";
            this.bGet_Recept.Size = new System.Drawing.Size(102, 32);
            this.bGet_Recept.TabIndex = 18;
            this.bGet_Recept.Text = "Get Recept ";
            this.bGet_Recept.UseVisualStyleBackColor = false;
            this.bGet_Recept.Click += new System.EventHandler(this.bOrder_Pizza_Click);
            // 
            // bReset_From
            // 
            this.bReset_From.BackColor = System.Drawing.Color.Transparent;
            this.bReset_From.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bReset_From.Location = new System.Drawing.Point(421, 383);
            this.bReset_From.Name = "bReset_From";
            this.bReset_From.Size = new System.Drawing.Size(102, 32);
            this.bReset_From.TabIndex = 19;
            this.bReset_From.Text = "Reset From";
            this.bReset_From.UseVisualStyleBackColor = false;
            this.bReset_From.Click += new System.EventHandler(this.bReset_From_Click);
            // 
            // lbTotal_Price
            // 
            this.lbTotal_Price.AutoSize = true;
            this.lbTotal_Price.BackColor = System.Drawing.Color.Transparent;
            this.lbTotal_Price.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotal_Price.Location = new System.Drawing.Point(569, 374);
            this.lbTotal_Price.Name = "lbTotal_Price";
            this.lbTotal_Price.Size = new System.Drawing.Size(137, 24);
            this.lbTotal_Price.TabIndex = 20;
            this.lbTotal_Price.Text = "Total Psice : ";
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalPrice.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPrice.ForeColor = System.Drawing.Color.Green;
            this.lblTotalPrice.Location = new System.Drawing.Point(699, 396);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(68, 45);
            this.lblTotalPrice.TabIndex = 26;
            this.lblTotalPrice.Text = "$0";
            // 
            // lbSize
            // 
            this.lbSize.AutoSize = true;
            this.lbSize.BackColor = System.Drawing.Color.Transparent;
            this.lbSize.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSize.Location = new System.Drawing.Point(569, 105);
            this.lbSize.Name = "lbSize";
            this.lbSize.Size = new System.Drawing.Size(58, 22);
            this.lbSize.TabIndex = 21;
            this.lbSize.Text = "Size :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(567, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(152, 22);
            this.label4.TabIndex = 22;
            this.label4.Text = "Order Sammary";
            // 
            // lpToppeng
            // 
            this.lpToppeng.AutoSize = true;
            this.lpToppeng.BackColor = System.Drawing.Color.Transparent;
            this.lpToppeng.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lpToppeng.Location = new System.Drawing.Point(571, 137);
            this.lpToppeng.Name = "lpToppeng";
            this.lpToppeng.Size = new System.Drawing.Size(105, 22);
            this.lpToppeng.TabIndex = 23;
            this.lpToppeng.Text = "Toppeng : ";
            // 
            // lbCrust
            // 
            this.lbCrust.AutoSize = true;
            this.lbCrust.BackColor = System.Drawing.Color.Transparent;
            this.lbCrust.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCrust.Location = new System.Drawing.Point(570, 304);
            this.lbCrust.Name = "lbCrust";
            this.lbCrust.Size = new System.Drawing.Size(123, 22);
            this.lbCrust.TabIndex = 24;
            this.lbCrust.Text = "Crust Type : ";
            // 
            // lbWhere_To_Eat
            // 
            this.lbWhere_To_Eat.AutoSize = true;
            this.lbWhere_To_Eat.BackColor = System.Drawing.Color.Transparent;
            this.lbWhere_To_Eat.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbWhere_To_Eat.Location = new System.Drawing.Point(571, 340);
            this.lbWhere_To_Eat.Name = "lbWhere_To_Eat";
            this.lbWhere_To_Eat.Size = new System.Drawing.Size(144, 22);
            this.lbWhere_To_Eat.TabIndex = 25;
            this.lbWhere_To_Eat.Text = "Where To Eat :";
            // 
            // lblWhere
            // 
            this.lblWhere.AutoSize = true;
            this.lblWhere.BackColor = System.Drawing.Color.Transparent;
            this.lblWhere.Location = new System.Drawing.Point(721, 344);
            this.lblWhere.Name = "lblWhere";
            this.lblWhere.Size = new System.Drawing.Size(12, 17);
            this.lblWhere.TabIndex = 27;
            this.lblWhere.Text = " ";
            // 
            // lblCurust
            // 
            this.lblCurust.AutoSize = true;
            this.lblCurust.BackColor = System.Drawing.Color.Transparent;
            this.lblCurust.Location = new System.Drawing.Point(694, 309);
            this.lblCurust.Name = "lblCurust";
            this.lblCurust.Size = new System.Drawing.Size(12, 17);
            this.lblCurust.TabIndex = 28;
            this.lblCurust.Text = " ";
            // 
            // lblTopping
            // 
            this.lblTopping.AutoSize = true;
            this.lblTopping.BackColor = System.Drawing.Color.Transparent;
            this.lblTopping.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTopping.Location = new System.Drawing.Point(585, 180);
            this.lblTopping.Name = "lblTopping";
            this.lblTopping.Size = new System.Drawing.Size(27, 16);
            this.lblTopping.TabIndex = 29;
            this.lblTopping.Text = "     ";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.BackColor = System.Drawing.Color.Transparent;
            this.lblSize.Location = new System.Drawing.Point(634, 108);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(0, 17);
            this.lblSize.TabIndex = 30;
            this.lblSize.Click += new System.EventHandler(this.lblSize_Click);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Font = new System.Drawing.Font("Tahoma", 10F);
            this.numericUpDown1.Location = new System.Drawing.Point(125, 385);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(58, 28);
            this.numericUpDown1.TabIndex = 31;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10F);
            this.label1.Location = new System.Drawing.Point(43, 387);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 21);
            this.label1.TabIndex = 32;
            this.label1.Text = "Required";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(571, 267);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 22);
            this.label2.TabIndex = 33;
            this.label2.Text = "Required Pizza :";
            // 
            // lblReq
            // 
            this.lblReq.AutoSize = true;
            this.lblReq.BackColor = System.Drawing.Color.Transparent;
            this.lblReq.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblReq.Location = new System.Drawing.Point(729, 268);
            this.lblReq.Name = "lblReq";
            this.lblReq.Size = new System.Drawing.Size(19, 21);
            this.lblReq.TabIndex = 34;
            this.lblReq.Text = "0";
            // 
            // frmOrder_Pizza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.BackgroundImage = global::ProjectPizza.Properties.Resources._1790266689262;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(825, 450);
            this.Controls.Add(this.lblReq);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.lblTopping);
            this.Controls.Add(this.lblCurust);
            this.Controls.Add(this.lblWhere);
            this.Controls.Add(this.lblTotalPrice);
            this.Controls.Add(this.lbWhere_To_Eat);
            this.Controls.Add(this.lbCrust);
            this.Controls.Add(this.lpToppeng);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbSize);
            this.Controls.Add(this.lbTotal_Price);
            this.Controls.Add(this.bReset_From);
            this.Controls.Add(this.bGet_Recept);
            this.Controls.Add(this.gpToppings);
            this.Controls.Add(this.gbWhere_To_Eat);
            this.Controls.Add(this.gbCrust_Type);
            this.Controls.Add(this.gbSize);
            this.Controls.Add(this.lbTitel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmOrder_Pizza";
            this.Text = "Pizza Order";
            this.gbSize.ResumeLayout(false);
            this.gbSize.PerformLayout();
            this.gbCrust_Type.ResumeLayout(false);
            this.gbCrust_Type.PerformLayout();
            this.gbWhere_To_Eat.ResumeLayout(false);
            this.gbWhere_To_Eat.PerformLayout();
            this.gpToppings.ResumeLayout(false);
            this.gpToppings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTitel;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.RadioButton rbMeduim;
        private System.Windows.Forms.RadioButton rbLarg;
        private System.Windows.Forms.RadioButton rbThin_Crust;
        private System.Windows.Forms.RadioButton rbThink_Crust;
        private System.Windows.Forms.RadioButton rbEat_In;
        private System.Windows.Forms.RadioButton rbTake_Out;
        private System.Windows.Forms.GroupBox gbSize;
        private System.Windows.Forms.GroupBox gbCrust_Type;
        private System.Windows.Forms.GroupBox gbWhere_To_Eat;
        private System.Windows.Forms.CheckBox rbExtra_Chees;
        private System.Windows.Forms.CheckBox rbMushrooms;
        private System.Windows.Forms.CheckBox rbTomatoes;
        private System.Windows.Forms.CheckBox rbGreen_Peppers;
        private System.Windows.Forms.CheckBox rbOlives;
        private System.Windows.Forms.CheckBox rbOnion;
        private System.Windows.Forms.Button bGet_Recept;
        private System.Windows.Forms.Button bReset_From;
        private System.Windows.Forms.Label lbTotal_Price;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.GroupBox gpToppings;
        private System.Windows.Forms.Label lbSize;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lpToppeng;
        private System.Windows.Forms.Label lbCrust;
        private System.Windows.Forms.Label lbWhere_To_Eat;
        private System.Windows.Forms.Label lblWhere;
        private System.Windows.Forms.Label lblCurust;
        private System.Windows.Forms.Label lblTopping;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblReq;
    }
}


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KuntaHoraBoard
{
    public partial class IncomeDlog : Form
    {
        /// <summary>
        /// Gets or sets the price of lumber.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int LumberPrice
        {
            get
            {
                return int.Parse(labelLumberPrice.Text);
            }
            set
            {
                labelLumberPrice.Text = value.ToString();
                CalculateIncome();
            }
        }

        /// <summary>
        /// Gets or sets the price of groceries.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int GroceryPrice
        {
            get
            {
                return int.Parse(labelGroceryPrice.Text);
            }
            set
            {
                labelGroceryPrice.Text = value.ToString();
                CalculateIncome();
            }
        }

        /// <summary>
        /// Gets or sets the price of taverns.
        /// </summary>

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TavernPrice
        {
            get
            {
                return int.Parse(labelTavernPrice.Text);
            }
            set
            {
                labelTavernPrice.Text = value.ToString();
                CalculateIncome();
            }
        }

        /// <summary>
        /// Gets or sets the price of ore.
        /// </summary>

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int OrePrice
        {
            get
            {
                return int.Parse(labelOrePrice.Text);
            }
            set
            {
                labelOrePrice.Text = value.ToString();
                CalculateIncome();
            }
        }

        /// <summary>
        /// Gets or sets the price of silver.
        /// </summary>

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SilverPrice
        {
            get
            {
                return int.Parse(labelSilverPrice.Text);
            }
            set
            {
                labelSilverPrice.Text = value.ToString();
                CalculateIncome();
            }
        }

        /// <summary>
        /// Gets or sets the price of permits.
        /// </summary>

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int PermitPrice
        {
            get
            {
                return int.Parse(labelPermitPrice.Text);
            }
            set
            {
                labelPermitPrice.Text = value.ToString();
                CalculateIncome();
            }
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="IncomeDlog"/> class.
        /// </summary>
        public IncomeDlog()
        {
            InitializeComponent();
        }

        public void ResetSliders()
        {
            trackBarLumber.Value = 0;
            trackBarGrocery.Value = 0;
            trackBarTavern.Value = 0;
            trackBarOre.Value = 0;
            trackBarSilver.Value = 0;
            trackBarPermits.Value = 0;
        }

        private void CalculateIncome()
        {
            int lumberTotal = trackBarLumber.Value * LumberPrice;
            int groceryTotal = trackBarGrocery.Value * GroceryPrice;
            int tavernTotal = trackBarTavern.Value * TavernPrice;
            int oreTotal = trackBarOre.Value * OrePrice;
            int silverTotal = trackBarSilver.Value * SilverPrice;
            int permitTotal = trackBarPermits.Value * PermitPrice;
            int total = lumberTotal + groceryTotal + tavernTotal + oreTotal + silverTotal + permitTotal;

            labelLumberTotal.Text = lumberTotal.ToString();
            labelGroceryTotal.Text = groceryTotal.ToString();
            labelTavernTotal.Text = tavernTotal.ToString();
            labelOreTotal.Text = oreTotal.ToString();
            labelSilverTotal.Text = silverTotal.ToString();
            labelPermitTotal.Text = permitTotal.ToString();
            labelTotalIncome.Text = total.ToString();
        }

        private void trackBarLumber_ValueChanged(object sender, EventArgs e)
        {
            labelLumberQty.Text = trackBarLumber.Value.ToString();
            CalculateIncome();
        }

        private void trackBarGrocery_ValueChanged(object sender, EventArgs e)
        {
            labelGroceryQty.Text = trackBarGrocery.Value.ToString();
            CalculateIncome();
        }

        private void trackBarTavern_ValueChanged(object sender, EventArgs e)
        {
            labelTavernQty.Text = trackBarTavern.Value.ToString();
            CalculateIncome();
        }

        private void trackBarOre_ValueChanged(object sender, EventArgs e)
        {
            labelOreQty.Text = trackBarOre.Value.ToString();
            CalculateIncome();
        }

        private void trackBarSilver_ValueChanged(object sender, EventArgs e)
        {
            labelSilverQty.Text = trackBarSilver.Value.ToString();
            CalculateIncome();
        }

        private void trackBarPermits_ValueChanged(object sender, EventArgs e)
        {
            labelPermitQty.Text = trackBarPermits.Value.ToString();
            CalculateIncome();
        }

        private void IncomeDlog_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }

        private void IncomeDlog_Deactivate(object sender, EventArgs e)
        {
            Hide();
        }
    }
}

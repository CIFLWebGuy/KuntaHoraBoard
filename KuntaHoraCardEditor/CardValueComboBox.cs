using KuntaHoraData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KuntaHoraCardEditor
{
    public partial class CardValueComboBox : UserControl
    {
        /// <summary>
        /// Gets or sets the index of the currently selected item.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public int SelectedIndex
        {
            get
            {
                return comboBox.SelectedIndex;
            }
            set
            {
                comboBox.SelectedIndex = value;
            }
        }

        /// <summary>
        /// Gets the text of the selected item.
        /// </summary>
        [Browsable(false)]
        public string SelectedText
        {
            get
            {
                return (comboBox.SelectedItem as ComboBoxItem)?.Text ?? "";
            }
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="CardValueComboBox" /> class.
        /// </summary>
        public CardValueComboBox()
        {
            InitializeComponent();

            // populate list box
            comboBox.Items.Add(new ComboBoxItem("(none)", Resources.Dash));
            comboBox.Items.Add(new ComboBoxItem("1", Resources.D1));
            comboBox.Items.Add(new ComboBoxItem("2", Resources.D2));
            comboBox.Items.Add(new ComboBoxItem("3", Resources.D3));
            comboBox.Items.Add(new ComboBoxItem("4", Resources.D4));
            comboBox.Items.Add(new ComboBoxItem("5", Resources.D5));
            comboBox.Items.Add(new ComboBoxItem("6", Resources.D6));
            comboBox.Items.Add(new ComboBoxItem("7", Resources.D7));
            comboBox.Items.Add(new ComboBoxItem("8", Resources.D8));
            comboBox.Items.Add(new ComboBoxItem("9", Resources.D9));
            comboBox.Items.Add(new ComboBoxItem("Locked 1", Resources.Locked1));
            comboBox.Items.Add(new ComboBoxItem("Locked 2", Resources.Locked2));
            comboBox.Items.Add(new ComboBoxItem("Locked 3", Resources.Locked3));
            comboBox.Items.Add(new ComboBoxItem("Locked 4", Resources.Locked4));
            comboBox.Items.Add(new ComboBoxItem("Locked 5", Resources.Locked5));
            comboBox.Items.Add(new ComboBoxItem("Locked 6", Resources.Locked6));
            comboBox.Items.Add(new ComboBoxItem("Locked 7", Resources.Locked7));
            comboBox.Items.Add(new ComboBoxItem("Locked 8", Resources.Locked8));
            comboBox.Items.Add(new ComboBoxItem("Locked 9", Resources.Locked9));
            comboBox.Items.Add(new ComboBoxItem("Forced", Resources.ForceBuilding));

            comboBox.SelectedIndex = 0;
            comboBox.DropDownHeight = 210;
        }

        /// <summary>
        /// Gets the commidity that is currently selected.
        /// </summary>
        /// <returns>A <see cref="Commodity"/> object that represents the current selection.</returns>
        public Commodity GetSelectedCommodity()
        {
            Commodity commodity = new Commodity();

            if (comboBox.SelectedIndex == 0)
            {
                return commodity;
            }

            if (comboBox.SelectedIndex > 0 && comboBox.SelectedIndex < 10)
            {
                commodity.Value = comboBox.SelectedIndex;
            }
            else if (comboBox.SelectedIndex > 9 && comboBox.SelectedIndex < 19)
            {
                commodity.Value = comboBox.SelectedIndex - 9;
                commodity.Locked = true;
            }
            else
            {
                commodity.Value = 0;
                commodity.ForceBuilding = true;
            }

            return commodity;
        }

        /// <summary>
        /// Selectes the specified commodity.
        /// </summary>
        /// <param name="commodity">The commodity to select.</param>
        public void SelectCommodity(Commodity commodity)
        {
            // validate the arguments.
            if (commodity.ForceBuilding && commodity.Locked)
                throw new ArgumentException("The specified commodity is invalid.");

            if(commodity.Locked)
            {
                if (commodity.Value < 1 || commodity.Value > 9)
                    throw new ArgumentException("Locked commodity value must be between 1 and 9.");
            }
            else
            {
                if (commodity.Value < 0 || commodity.Value > 9)
                    throw new ArgumentException("Commodity value must be between 0 and 9.");
            }

            int index = commodity.Value;

            if (commodity.Locked)
                index += 9;

            if(commodity.ForceBuilding)
                index = comboBox.Items.Count - 1;

            comboBox.SelectedIndex = index;
        }

        private void comboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= comboBox.Items.Count)
                return;

            e.DrawBackground();

            ComboBoxItem? item = comboBox.Items[e.Index] as ComboBoxItem;

            if (item != null)
            {
                Rectangle bounds = new Rectangle(e.Bounds.Left + 5, e.Bounds.Top + 5, 27, 32);
                e.Graphics.DrawImage(item.Image, bounds);
            }

            e.DrawFocusRectangle();
        }
    }
}

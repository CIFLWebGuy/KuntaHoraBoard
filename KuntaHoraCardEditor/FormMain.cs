using KuntaHoraData;

namespace KuntaHoraCardEditor
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void PopulatePopulationCard(int population)
        {
            PopulationCard card = CardData.GetPopulationCard(population);

            comboBoxLumber0.SelectCommodity(card.Lumber[0]);
            comboBoxLumber1.SelectCommodity(card.Lumber[1]);
            comboBoxLumber2.SelectCommodity(card.Lumber[2]);
            comboBoxLumber3.SelectCommodity(card.Lumber[3]);
            comboBoxLumber4.SelectCommodity(card.Lumber[4]);

            comboBoxGrocery0.SelectCommodity(card.Groceries[0]);
            comboBoxGrocery1.SelectCommodity(card.Groceries[1]);
            comboBoxGrocery2.SelectCommodity(card.Groceries[2]);
            comboBoxGrocery3.SelectCommodity(card.Groceries[3]);
            comboBoxGrocery4.SelectCommodity(card.Groceries[4]);

            comboBoxTavern0.SelectCommodity(card.Taverns[0]);
            comboBoxTavern1.SelectCommodity(card.Taverns[1]);
            comboBoxTavern2.SelectCommodity(card.Taverns[2]);
            comboBoxTavern3.SelectCommodity(card.Taverns[3]);
            comboBoxTavern4.SelectCommodity(card.Taverns[4]);
        }

        private void PopulateProductionCard(int production)
        {
            ProductionCard card = CardData.GetProductionCard(production);

            comboBoxOre0.SelectCommodity(card.Ore[0]);
            comboBoxOre1.SelectCommodity(card.Ore[1]);
            comboBoxOre2.SelectCommodity(card.Ore[2]);
            comboBoxOre3.SelectCommodity(card.Ore[3]);
            comboBoxOre4.SelectCommodity(card.Ore[4]);

            comboBoxSilver0.SelectCommodity(card.Silver[0]);
            comboBoxSilver1.SelectCommodity(card.Silver[1]);
            comboBoxSilver2.SelectCommodity(card.Silver[2]);
            comboBoxSilver3.SelectCommodity(card.Silver[3]);
            comboBoxSilver4.SelectCommodity(card.Silver[4]);

            comboBoxPermit0.SelectCommodity(card.Permits[0]);
            comboBoxPermit1.SelectCommodity(card.Permits[1]);
            comboBoxPermit2.SelectCommodity(card.Permits[2]);
            comboBoxPermit3.SelectCommodity(card.Permits[3]);
            comboBoxPermit4.SelectCommodity(card.Permits[4]);
        }

        private void SavePopulationCard(int population)
        {
            
        }

        private void SaveProductionCard(int production)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PopulatePopulationCard(0);
            PopulateProductionCard(0);
        }
    }
}

using KuntaHoraData;

namespace KuntaHoraCardEditor
{
    public partial class FormMain : Form
    {
        private CardValueComboBox[] comboBoxLumber;
        private CardValueComboBox[] comboBoxGrocery;
        private CardValueComboBox[] comboBoxTavern;
        private CardValueComboBox[] comboBoxOre;
        private CardValueComboBox[] comboBoxSilver;
        private CardValueComboBox[] comboBoxPermit;
        private int prevPopulation;
        private int prevProduction;

        public FormMain()
        {
            InitializeComponent();

            comboBoxLumber = [comboBoxLumber0, comboBoxLumber1, comboBoxLumber2, comboBoxLumber3, comboBoxLumber4];
            comboBoxGrocery = [comboBoxGrocery0, comboBoxGrocery1, comboBoxGrocery2, comboBoxGrocery3, comboBoxGrocery4];
            comboBoxTavern = [comboBoxTavern0, comboBoxTavern1, comboBoxTavern2, comboBoxTavern3, comboBoxTavern4];
            comboBoxOre = [comboBoxOre0, comboBoxOre1, comboBoxOre2, comboBoxOre3, comboBoxOre4];
            comboBoxSilver = [comboBoxSilver0, comboBoxSilver1, comboBoxSilver2, comboBoxSilver3, comboBoxSilver4];
            comboBoxPermit = [comboBoxPermit0, comboBoxPermit1, comboBoxPermit2, comboBoxPermit3, comboBoxPermit4];
        }

        private void PopulatePopulationCard(int population)
        {
            PopulationCard card = CardData.GetPopulationCard(population);

            for (int i = 0; i < 5; i++)
            {
                comboBoxLumber[i].SelectCommodity(card.Lumber[i]);
                comboBoxGrocery[i].SelectCommodity(card.Groceries[i]);
                comboBoxTavern[i].SelectCommodity(card.Taverns[i]);
            }
        }

        private void PopulateProductionCard(int production)
        {
            ProductionCard card = CardData.GetProductionCard(production);

            for (int i = 0; i < 5; i++)
            {
                comboBoxOre[i].SelectCommodity(card.Ore[i]);
                comboBoxSilver[i].SelectCommodity(card.Silver[i]);
                comboBoxPermit[i].SelectCommodity(card.Permits[i]);
            }
        }

        private void SavePopulationCard(int population)
        {
            PopulationCard card = new PopulationCard();
            card.TotalPopulation = population;

            for (int i = 0; i < 5; i++)
            {
                card.Lumber[i] = comboBoxLumber[i].GetSelectedCommodity();
                card.Groceries[i] = comboBoxGrocery[i].GetSelectedCommodity();
                card.Taverns[i] = comboBoxTavern[i].GetSelectedCommodity();
            }

            CardData.SavePopulationCard(card);
        }

        private void SaveProductionCard(int production)
        {
            ProductionCard card = new ProductionCard();
            card.TotalProduction = production;

            for (int i = 0; i < 5; i++)
            {
                card.Ore[i] = comboBoxOre[i].GetSelectedCommodity();
                card.Silver[i] = comboBoxSilver[i].GetSelectedCommodity();
                card.Permits[i] = comboBoxPermit[i].GetSelectedCommodity();
            }

            CardData.SaveProductionCard(card);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PopulatePopulationCard(0);
            PopulateProductionCard(0);

            prevPopulation = 0;
            prevProduction = 0;
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedIndex == 0)
            {
                SaveProductionCard((int)upDownProduction.Value);
            }
            else
            {
                SavePopulationCard((int)upDownPopulation.Value);
            }
        }

        private void upDownPopulation_ValueChanged(object sender, EventArgs e)
        {
            SavePopulationCard(prevPopulation);
            PopulatePopulationCard((int)upDownPopulation.Value);

            prevPopulation = (int)upDownPopulation.Value;
        }

        private void upDownProduction_ValueChanged(object sender, EventArgs e)
        {
            SaveProductionCard(prevProduction);
            PopulateProductionCard((int)upDownProduction.Value);

            prevProduction = (int)upDownProduction.Value;
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveProductionCard((int)upDownProduction.Value);
            SavePopulationCard((int)upDownPopulation.Value);
        }
    }
}

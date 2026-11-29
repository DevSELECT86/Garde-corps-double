using System;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;

namespace Garde_corps_doubles
{
    public partial class Form1 : Form
    {
        private TextBox[] champsNumeriques;

        public Form1()

        {

            InitializeComponent();
            AcceptButton = ACTION;

            // Regroupe les TextBox à vérifier
            champsNumeriques = new[] { textBoxA1, textBoxA2, textBoxA3, textBoxA4, textBoxA5, textBoxB5, textBoxB1, textBoxTOTAL, textBox8 };

            foreach (var tb in champsNumeriques)
                tb.TextChanged += (s, e) => VerifierChampsNumeriques();

            VerifierChampsNumeriques(); // Initialisation
        }

        private void VerifierChampsNumeriques()
        {
            ACTION.Enabled = champsNumeriques.All(tb => double.TryParse(tb.Text, out _));
        }

        private void ACTION_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Éventuellement initialiser des valeurs par défaut ici
        }

        private void ACTION_Click_1(object sender, EventArgs e)
        {

            // Parser les champs
            if (!double.TryParse(textBoxA1.Text, out double A1) ||
                !double.TryParse(textBoxA2.Text, out double A2) ||
                !double.TryParse(textBoxA3.Text, out double A3) ||
                !double.TryParse(textBoxA4.Text, out double A4) ||
                !double.TryParse(textBoxA5.Text, out double A5) ||
                !double.TryParse(textBoxB5.Text, out double B5) ||
                !double.TryParse(textBoxB1.Text, out double B1) ||
                !double.TryParse(textBox8.Text, out double TB8) ||
                !double.TryParse(textBoxTOTAL.Text, out double TOTAL))
            {
                MessageBox.Show("Veuillez entrer des valeurs numériques valides dans tous les champs.");
                return;
            }

            double meilleurEA = double.NaN;
            int meilleurNombre = -1;
            double ecartMin = double.MaxValue;

            for (int nombre = 4; nombre <= 100; nombre++)
            {
                double EA = (TOTAL - A1 - B1 - (A5 + B5) - A3 * A4 - nombre * A2) / (nombre + A4 + 2.0);

                if (EA > 0 && EA < TB8)
                {
                    double ecart = Math.Abs(EA - TB8);
                    if (ecart < ecartMin)
                    {
                        ecartMin = ecart;
                        meilleurEA = EA;
                        meilleurNombre = nombre;
                    }
                }
            }

            if (meilleurNombre != -1)
            {
                string eaStr = meilleurEA.ToString("F2", CultureInfo.CurrentCulture);
                var labelsEA = new[] { labelA7, labelA8, labelA9, labelA10, labelA11, labelA12, labelB8, labelB9, labelB10, labelB11, labelB12, labelB13, labelB14 };
                foreach (var lbl in labelsEA)
                    lbl.Text = eaStr;

                labelA1.Text = (meilleurEA + A1 + A2 / 2.0).ToString("F2", CultureInfo.CurrentCulture);
                labelA2.Text = labelA5.Text = labelB2.Text = labelB5.Text = labelB6.Text = (meilleurEA + A2).ToString("F2", CultureInfo.CurrentCulture);
                labelB7.Text = (meilleurEA + B1 + A2 / 2.0).ToString("F2", CultureInfo.CurrentCulture);
                label17.Text = meilleurNombre.ToString();

                if (A4 != 0)
                {
                    labelA3.Text = labelA4.Text = labelB3.Text = labelB4.Text = (meilleurEA + A3 / 2.0 + A2 / 2.0).ToString("F2", CultureInfo.CurrentCulture);
                }
                else
                {
                    labelA3.Text = labelA4.Text = (meilleurEA + A2).ToString("F2", CultureInfo.CurrentCulture);
                }

                if (double.TryParse(labelB8.Text, out double LB8) &&
                    double.TryParse(labelB14.Text, out double LB14))
                {
                    labelB1.Text = (LB8 + A2 / 2.0 + B5).ToString("F2", CultureInfo.CurrentCulture);
                    labelA6.Text = (LB14 + A2 / 2.0 + A5).ToString("F2", CultureInfo.CurrentCulture);
                }
                else
                {
                    MessageBox.Show("Erreur lors du calcul final : valeurs de labelB8 ou labelB14 invalides.");
                }
            }
            else
            {
                MessageBox.Show($"Aucune valeur entre barreau (jusqu'à {TB8}) valide trouvée dans l'intervalle spécifié.\r\nVeuillez vérifier les données saisies.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _2026._03._04_doga_OI
{
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private void BtnSzamolas_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(txtErkOra.Text) ||
					string.IsNullOrWhiteSpace(txtErkPerc.Text) ||
					string.IsNullOrWhiteSpace(txtTavOra.Text) ||
					string.IsNullOrWhiteSpace(txtTavPerc.Text))
				{
					throw new Exception("Minden mezőt ki kell tölteni!");
				}

				int erkOra = int.Parse(txtErkOra.Text);
				int erkPerc = int.Parse(txtErkPerc.Text);
				int tavOra = int.Parse(txtTavOra.Text);
				int tavPerc = int.Parse(txtTavPerc.Text);

				if (erkOra < 0 || erkOra > 23 ||
					tavOra < 0 || tavOra > 23)
					throw new Exception("Óra 0 és 23 között lehet!");

				if (erkPerc < 0 || erkPerc > 59 ||
					tavPerc < 0 || tavPerc > 59)
					throw new Exception("Perc 0 és 59 között lehet!");

				int erkezesPerc = erkOra * 60 + erkPerc;
				int tavozasPerc = tavOra * 60 + tavPerc;

				if (tavozasPerc < erkezesPerc)
					throw new Exception("A távozás nem lehet korábbi mint az érkezés!");

				if (!rbA.IsChecked.Value &&
					!rbB.IsChecked.Value &&
					!rbC.IsChecked.Value)
					throw new Exception("Válasszon zónát!");

				int osszPerc = tavozasPerc - erkezesPerc;

				int fizetosPerc = 0;
				if (osszPerc > 10)
					fizetosPerc = osszPerc - 10;

				int oradij = 0;
				string zona = "";

				if (rbA.IsChecked.Value)
				{
					oradij = 600;
					zona = "A";
				}
				else if (rbB.IsChecked.Value)
				{
					oradij = 450;
					zona = "B";
				}
				else
				{
					oradij = 300;
					zona = "C";
				}

				double alapdij = 0;

				if (fizetosPerc > 0)
				{
					if (cbKerekites.IsChecked.Value)
					{
						int orak = (int)Math.Ceiling(fizetosPerc / 60.0);
						alapdij = orak * oradij;
					}
					else
					{
						alapdij = fizetosPerc * (oradij / 60.0);
					}
				}

				double potdij = 0;
				if (cbPotdij.IsChecked.Value)
					potdij = 5000;

				double vegosszeg = alapdij + potdij;

				lblVegosszeg.Text = $"Fizetendő összeg: {vegosszeg:F0} Ft";

				txtReszletek.Text =
					$"Parkolási idő: {osszPerc} perc\n" +
					$"Zóna: {zona}\n" +
					$"Óradíj: {oradij} Ft\n" +
					$"Kedvezmény: 10 perc\n" +
					$"Pótdíj: {potdij} Ft\n" +
					$"Végösszeg: {vegosszeg:F0} Ft";
			}
			catch (FormatException)
			{
				MessageBox.Show("Csak számot lehet beírni!");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void BtnTorles_Click(object sender, RoutedEventArgs e)
		{
			txtErkOra.Text = "";
			txtErkPerc.Text = "";
			txtTavOra.Text = "";
			txtTavPerc.Text = "";

			rbA.IsChecked = false;
			rbB.IsChecked = false;
			rbC.IsChecked = false;

			cbPotdij.IsChecked = false;
			cbKerekites.IsChecked = false;

			lblVegosszeg.Text = "Fizetendő összeg: 0 Ft";
			txtReszletek.Text = "";
		}
	}
}
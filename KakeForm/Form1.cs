using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace KakeForm
{
    public partial class Form1 : Form
	{
		private ListBox trucksListBox, cargoListBox;
		private Button btnAddTruck, btnModifyTruck, btnDisplayTrucks;
		private Button btnAddCargo, btnMoveCargo, btnDisplayCargo;
		private TabControl tabControl1;
		private TabPage trucksTab, cargoTab;
        Manager m = new Manager();

		public Form1()
		{
			InitializeComponent();
			CreateControls();  // Creates ALL buttons + ListBoxes
			Form1_Load();
		}

		private void CreateControls()
		{
			// TabControl
			tabControl1 = new TabControl { Dock = DockStyle.Fill };
			trucksTab = new TabPage { Text = "Trucks" };
			cargoTab = new TabPage { Text = "Cargo" };
			tabControl1.TabPages.Add(trucksTab);
			tabControl1.TabPages.Add(cargoTab);
			this.Controls.Add(tabControl1);

			// Trucks tab controls
			trucksListBox = new ListBox { Location = new Point(12, 12), Size = new Size(300, 350) };
			trucksTab.Controls.Add(trucksListBox);

			btnAddTruck = new Button { Text = "Add Truck", Location = new Point(340, 12), Size = new Size(100, 30) };
			btnModifyTruck = new Button { Text = "Modify Truck", Location = new Point(340, 50), Size = new Size(100, 30) };
			btnDisplayTrucks = new Button { Text = "Refresh", Location = new Point(340, 88), Size = new Size(100, 30) };

			btnAddTruck.Click += btnAddTruck_Click;
			btnModifyTruck.Click += btnModifyTruck_Click;
			btnDisplayTrucks.Click += btnDisplayTrucks_Click;

			trucksTab.Controls.Add(btnAddTruck);
			trucksTab.Controls.Add(btnModifyTruck);
			trucksTab.Controls.Add(btnDisplayTrucks);

			// Cargo tab controls  
			cargoListBox = new ListBox { Location = new Point(12, 12), Size = new Size(300, 350) };
			cargoTab.Controls.Add(cargoListBox);

			btnAddCargo = new Button { Text = "Add Cargo", Location = new Point(340, 12), Size = new Size(100, 30) };
			btnMoveCargo = new Button { Text = "Move Cargo to Truck", Location = new Point(340, 50), Size = new Size(130, 30) };
			btnDisplayCargo = new Button { Text = "Refresh", Location = new Point(340, 88), Size = new Size(100, 30) };

			btnAddCargo.Click += btnAddCargo_Click;
			btnMoveCargo.Click += btnMoveCargo_Click;
			btnDisplayCargo.Click += btnDisplayCargo_Click;

			cargoTab.Controls.Add(btnAddCargo);
			cargoTab.Controls.Add(btnMoveCargo);
			cargoTab.Controls.Add(btnDisplayCargo);
		}

        private void Form1_Load() //(object sender, EventArgs e)
        {
            // Initialize data SAFELY here (not static constructor)
            Bank b = new Bank();
            b.CargoIni();
            b.TruckIni();
            RefreshTrucks();
            IniRefreshCargo();
        }

		// Trucks Tab
		private void btnAddTruck_Click(object sender, EventArgs e)
		{
			var addForm = new TruckAddForm();
			{
				if (addForm.ShowDialog() == DialogResult.OK)
				{
					// Create new truck from dialog data
					m.AddTruck(addForm.LicensePlate, addForm.Model, addForm.Type, addForm.MaxLoad);
					RefreshTrucks();
					SaveLoad.SaveToJson(Bank.TruckList, "TruckList.json");
				}
			}
		}

		private void btnModifyTruck_Click(object sender, EventArgs e)
		{
			if (trucksListBox.SelectedItem is Truck selectedTruck)
			{
				var modifyForm = new TruckModifyForm(selectedTruck);
				if (modifyForm.ShowDialog() == DialogResult.OK)
				{
					RefreshTrucks();  // Updates list with modified truck data
					SaveLoad.SaveToJson(Bank.TruckList, "TruckList.json");  // Persists changes
				}
			}
			else
			{
				MessageBox.Show("Please select a truck to modify.");
			}
		}


		private void btnDisplayTrucks_Click(object sender, EventArgs e)
        {
            RefreshTrucks();
        }

        private void RefreshTrucks()
        {
            // TODO: Populate trucksListBox from Bank.TruckList
            trucksListBox.Items.Clear();
            foreach (var truck in Bank.TruckList.Values)
            {
                trucksListBox.Items.Add(truck);
            }
        }

		// Cargo Tab  
		private void btnAddCargo_Click(object sender, EventArgs e)
		{
			var addForm = new CargoAddForm();
			if (addForm.ShowDialog() == DialogResult.OK)
			{
				Cargo newCargo = addForm.Cargo;
				RefreshCargo();
				SaveLoad.SaveToJson(Bank.CargoString, "CargoList.json");
			}
		}


		private void btnMoveCargo_Click(object sender, EventArgs e)
        {
            if (trucksListBox.SelectedIndex >= 0 && cargoListBox.SelectedIndex >= 0)
            {
                // Move selected cargo to selected truck
                MessageBox.Show("Cargo moved to truck");
            }
        }

        private void btnDisplayCargo_Click(object sender, EventArgs e)
        {
            RefreshCargo();
        }

		private void RefreshCargo()
		{
			cargoListBox.Items.Clear();
			foreach (var cargo in Bank.CargoList.Values)
			{
				cargoListBox.Items.Add(cargo);
			}
		}
		private void IniRefreshCargo()
		{
			cargoListBox.Items.Clear();
			foreach (var cargoBase in Bank.CargoString.Values)
			{
				Console.WriteLine(cargoBase[1]);
				string displayText = m.CreateCargo(cargoBase);
				cargoListBox.Items.Add(displayText);
			}
		}
	}
}
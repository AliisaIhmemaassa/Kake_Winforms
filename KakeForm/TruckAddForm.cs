using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static KakeForm.Truck;

namespace KakeForm
{
	public partial class TruckAddForm : Form
	{
		public string LicensePlate { get; private set; } = "";
		public string Model { get; private set; } = "";
		public Truck.TruckType Type { get; private set; }
		public int MaxLoad { get; private set; }

		public TruckAddForm()
		{
			CreateControls();
		}

		private TextBox txtLicensePlate, txtModel, txtMaxLoad;
		private ComboBox cmbType;
		private Button btnSave, btnCancel;
		private Label lblLicense, lblModel, lblType, lblMaxLoad;

		private void CreateControls()
		{
			this.Text = "Add New Truck";
			this.Size = new Size(350, 280);
			this.FormBorderStyle = FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.StartPosition = FormStartPosition.CenterParent;

			// License Plate
			lblLicense = new Label { Text = "License Plate:", Location = new Point(20, 20), Size = new Size(100, 20) };
			txtLicensePlate = new TextBox { Location = new Point(130, 18), Size = new Size(180, 25) };

			// Model
			lblModel = new Label { Text = "Model:", Location = new Point(20, 55), Size = new Size(100, 20) };
			txtModel = new TextBox { Location = new Point(130, 53), Size = new Size(180, 25) };

			// Type dropdown
			lblType = new Label { Text = "Type:", Location = new Point(20, 90), Size = new Size(100, 20) };
			cmbType = new ComboBox
			{
				Location = new Point(130, 88),
				Size = new Size(180, 25),
				DropDownStyle = ComboBoxStyle.DropDownList  // Prevents typing
			};
			cmbType.Items.AddRange(new[] { "Normal", "Fragile", "Thermal", "Hazard", "Explosive" });
			cmbType.SelectedIndex = 0;  // Default: Flatbed

			// Max Load (numbers only)
			lblMaxLoad = new Label { Text = "Max Load (kg):", Location = new Point(20, 125), Size = new Size(100, 20) };
			txtMaxLoad = new TextBox { Location = new Point(130, 123), Size = new Size(180, 25) };
			txtMaxLoad.KeyPress += TxtMaxLoad_KeyPress;  // Numbers only

			// Buttons
			btnSave = new Button { Text = "Save", Location = new Point(130, 170), Size = new Size(80, 30) };
			btnCancel = new Button { Text = "Cancel", Location = new Point(230, 170), Size = new Size(80, 30) };
			btnSave.Click += BtnSave_Click;
			btnCancel.Click += (s, e) => this.Close();

			// Add to form
			Controls.AddRange(new Control[] { lblLicense, txtLicensePlate, lblModel, txtModel,
				lblType, cmbType, lblMaxLoad, txtMaxLoad, btnSave, btnCancel });
		}

		private void TxtMaxLoad_KeyPress(object sender, KeyPressEventArgs e)
		{
			// Numbers + control keys only (backspace, delete, etc.)
			if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
				e.Handled = true;  // Block input
		}

		private void BtnSave_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtLicensePlate.Text) ||
				string.IsNullOrWhiteSpace(txtModel.Text) ||
				cmbType.SelectedIndex < 0 ||
				string.IsNullOrWhiteSpace(txtMaxLoad.Text))
			{
				MessageBox.Show("Fill all fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			LicensePlate = txtLicensePlate.Text.Trim();
			Model = txtModel.Text.Trim();
			Type = (TruckType)Enum.Parse(typeof(TruckType), cmbType.SelectedItem.ToString());
			MaxLoad = int.Parse(txtMaxLoad.Text);

			this.DialogResult = DialogResult.OK;
			this.Close();
		}
	}
}
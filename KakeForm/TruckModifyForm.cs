using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KakeForm
{
	public partial class TruckModifyForm : Form
	{
		public string LicensePlate { get; private set; } = "";
		public Truck Truck { get; private set; }

		private TextBox txtModel, txtLicensePlate, txtDriverName, txtMaxLoad;
		private ComboBox cmbTruckType;
		private Panel dynamicPanel;
		private Button btnSave, btnCancel;
		private ListBox lstCargo;

		public TruckModifyForm(Truck truck)
		{
			Truck = truck;
			LicensePlate = truck.LicensePlate;
			CreateControls();
			LoadTruckData();
		}
		private CheckBox chkEditMode;
		private void CreateControls()
		{
			this.Text = "Modify Truck";
			this.Size = new Size(700, 500);
			this.FormBorderStyle = FormBorderStyle.FixedDialog;

			int yPos = 20;

			// EDIT MODE CHECKBOX
			chkEditMode = new CheckBox
			{
				Text = "Enable editing (License/Model)",
				Location = new Point(20, yPos),
				Size = new Size(200, 25),
				Checked = false
			};
			chkEditMode.CheckedChanged += ChkEditMode_CheckedChanged;
			Controls.Add(chkEditMode);
			yPos += 35;

			// License Plate
			new Label { Text = "License Plate:", Location = new Point(20, yPos), Size = new Size(100, 20), Parent = this };
			txtLicensePlate = new TextBox
			{
				Location = new Point(130, yPos),
				Size = new Size(250, 25),
				ReadOnly = true  // Initially disabled
			};
			txtLicensePlate.Text = LicensePlate;
			Controls.Add(txtLicensePlate);
			yPos += 35;

			// Model
			new Label { Text = "Model:", Location = new Point(20, yPos), Size = new Size(100, 20), Parent = this };
			txtModel = new TextBox
			{
				Location = new Point(130, yPos),
				Size = new Size(250, 25),
				ReadOnly = true  // Initially disabled
			};
			Controls.Add(txtModel);
			yPos += 35;

			// Truck Type
			new Label { Text = "Truck Type:", Location = new Point(20, yPos), Size = new Size(100, 20), Parent = this };
			cmbTruckType = new ComboBox
			{
				Location = new Point(130, yPos),
				Size = new Size(250, 25),
				DropDownStyle = ComboBoxStyle.DropDownList,
				Parent = this
			};
			cmbTruckType.Items.AddRange(new object[] { "Normal", "Fragile", "Thermal", "Hazard", "Explosive" });
			cmbTruckType.SelectedIndexChanged += CmbTruckType_SelectedIndexChanged;
			Controls.Add(cmbTruckType);
			yPos += 35;

			// Driver Name
			new Label { Text = "Driver:", Location = new Point(20, yPos), Size = new Size(100, 20), Parent = this };
			txtDriverName = new TextBox { Location = new Point(130, yPos), Size = new Size(250, 25), Parent = this };
			yPos += 35;

			// Max Load
			new Label { Text = "Max Load (kg):", Location = new Point(20, yPos), Size = new Size(100, 20), Parent = this };
			txtMaxLoad = new TextBox { Location = new Point(130, yPos), Size = new Size(250, 25), Parent = this };
			yPos += 50;

			// Dynamic panel for type-specific fields
			dynamicPanel = new Panel { Location = new Point(20, yPos), Size = new Size(400, 100), BorderStyle = BorderStyle.FixedSingle, Parent = this };
			yPos += 110;

			// Cargo list
			new Label { Text = "Current Cargo:", Location = new Point(20, yPos), Size = new Size(100, 20), Parent = this };
			lstCargo = new ListBox { Location = new Point(20, yPos + 25), Size = new Size(380, 80), Parent = this };
			yPos += 115;

			// Buttons
			btnSave = new Button { Text = "Save", Location = new Point(150, yPos), Size = new Size(80, 30), Parent = this };
			btnCancel = new Button { Text = "Cancel", Location = new Point(240, yPos), Size = new Size(80, 30), Parent = this };
			btnSave.Click += BtnSave_Click;
			btnCancel.Click += (s, e) => this.Close();
		}

		private void ChkEditMode_CheckedChanged(object sender, EventArgs e)
		{
			bool canEdit = chkEditMode.Checked;
			txtLicensePlate.ReadOnly = !canEdit;
			txtModel.ReadOnly = !canEdit;

			// Visual feedback
			txtLicensePlate.BackColor = canEdit ? SystemColors.Window : SystemColors.ControlLight;
			txtModel.BackColor = canEdit ? SystemColors.Window : SystemColors.ControlLight;
		}

		private void LoadTruckData()
		{
			txtModel.Text = Truck.Model;
			txtDriverName.Text = Truck.DriverName;
			txtMaxLoad.Text = Truck.MaxLoadKg.ToString();
			cmbTruckType.SelectedIndex = (int)Truck.Type;
			RefreshCargoList();
			// LicensePlate already set in CreateControls()
		}

		private void CmbTruckType_SelectedIndexChanged(object sender, EventArgs e)
		{
			dynamicPanel.Controls.Clear();
			int yPos = 10;

			switch (cmbTruckType.SelectedItem.ToString())
			{
				case "Fragile":
					var chkSpecialHandling = new CheckBox
					{
						Text = "Special fragile handling required",
						Location = new Point(10, yPos),
						Size = new Size(200, 25),
						Checked = true
					};
					dynamicPanel.Controls.Add(chkSpecialHandling);
					break;

				case "Thermal":
					AddTextField("Required temp range:", ref yPos, dynamicPanel);
					break;

				case "Hazard":
					var legalDocs = new TextBox { Location = new Point(120, yPos), Size = new Size(250, 25) };
					new Label { Text = "Hazard certs:", Location = new Point(10, yPos + 3), Size = new Size(100, 20), Parent = dynamicPanel };
					dynamicPanel.Controls.Add(legalDocs);
					yPos += 35;
					break;

				case "Explosive":
					AddNumericField("Blast radius (m):", ref yPos, dynamicPanel);
					break;
			}
		}


		private void RefreshCargoList()
		{
			lstCargo.Items.Clear();
			if (Truck.TruckCargo != null)
			{
				foreach (var cargo in Truck.TruckCargo)
				{
					lstCargo.Items.Add(cargo);
				}
			}
		}

		private TextBox AddTextField(string labelText, ref int yPos, Control parent = null)
		{
			var label = new Label { Text = labelText, Location = new Point(10, yPos + 3), Size = new Size(100, 20), Parent = parent ?? dynamicPanel };
			var textBox = new TextBox { Location = new Point(120, yPos), Size = new Size(250, 25), Parent = parent ?? dynamicPanel };
			yPos += 35;
			return textBox;
		}

		private TextBox AddNumericField(string labelText, ref int yPos, Control parent = null)
		{
			var tb = AddTextField(labelText, ref yPos, parent);
			tb.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back) e.Handled = true; };
			return tb;
		}

		private void BtnSave_Click(object sender, EventArgs e)
		{
			Truck.Model = txtModel.Text.Trim();
			Truck.LicensePlate = txtLicensePlate.Text.Trim();  // Now editable if checkbox checked
			Truck.DriverName = txtDriverName.Text.Trim();
			Truck.MaxLoadKg = double.Parse(txtMaxLoad.Text);
			Truck.Type = (Truck.TruckType)cmbTruckType.SelectedIndex;

			DialogResult = DialogResult.OK;
			this.Close();
		}
	}
}

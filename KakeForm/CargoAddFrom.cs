using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KakeForm
{
	public partial class CargoAddForm : Form
	{
		public string Id { get; private set; } = "";
		public Cargo Cargo { get; private set; }  // Returns your polymorphic Cargo

		public CargoAddForm()
		{
			CreateControls();
		}

		private TextBox txtId;
		private TextBox legalbox;
		private ComboBox cmbHazardLevel;
		private ComboBox cmbCargoType;
		private Panel dynamicPanel;  // This shows type‑specific fields
		private Button btnSave, btnCancel;

		private void CreateControls()
		{
			this.Text = "Add New Cargo";
			this.Size = new Size(400, 350);
			this.FormBorderStyle = FormBorderStyle.FixedDialog;

			// ID field
			new Label { Text = "Cargo ID:", Location = new Point(20, 20), Size = new Size(80, 20) };
			txtId = new TextBox { Location = new Point(110, 18), Size = new Size(250, 25) };
			Controls.Add(txtId);

			// Dynamic panel for type‑specific fields
			dynamicPanel = new Panel { Location = new Point(20, 90), Size = new Size(350, 180), BorderStyle = BorderStyle.FixedSingle };
			Controls.Add(dynamicPanel);

			// Type dropdown
			new Label { Text = "Cargo Type:", Location = new Point(20, 55), Size = new Size(80, 20) };
			cmbCargoType = new ComboBox
			{
				Location = new Point(110, 53),
				Size = new Size(250, 25),
				DropDownStyle = ComboBoxStyle.DropDownList
			};
			cmbCargoType.Items.AddRange(new[] { "Normal", "Thermal", "Hazard", "Explosive" });
			cmbCargoType.SelectedIndexChanged += CmbCargoType_SelectedIndexChanged;
			cmbCargoType.SelectedIndex = 0;
			Controls.Add(cmbCargoType);


			// Buttons
			btnSave = new Button { Text = "Save", Location = new Point(150, 280), Size = new Size(80, 30) };
			btnCancel = new Button { Text = "Cancel", Location = new Point(240, 280), Size = new Size(80, 30) };
			btnSave.Click += BtnSave_Click;
			btnCancel.Click += (s, e) => this.Close();
			Controls.Add(btnSave);
			Controls.Add(btnCancel);
		}

		private void CmbCargoType_SelectedIndexChanged(object sender, EventArgs e)
		{
			dynamicPanel.Controls.Clear();
			int yPos = 10;

			switch (cmbCargoType.SelectedItem)
			{
				case "Normal":
					AddTextField("Material:", ref yPos);
					AddNumericField("Weight (kg):", ref yPos);
					AddTextField("Destination:", ref yPos);

					// Toggle button (checkbox)
					var chkFragile = new CheckBox
					{
						Text = "Mark as Fragile",
						Location = new Point(120, yPos),
						Size = new Size(120, 25),
						Checked = false
					};
					dynamicPanel.Controls.Add(chkFragile);
					//yPos += 35;
					break;
				case "Thermal":
					AddTextField("Material:", ref yPos);
					AddNumericField("Weight (kg):", ref yPos);
					AddNumericField("Min temperature:", ref yPos);
					AddNumericField("Max temperature:", ref yPos);
					AddTextField("Destination:", ref yPos);
					break;
				case "Hazard":
					legalbox = AddReferableTextField("Legal papers:", ref yPos);
					AddTextField("Description:", ref yPos);
					AddNumericField("Weight (kg):", ref yPos);
					// Hazard level dropdown (enum)
					var lblHazard = new Label { Text = "Hazard Level:", Location = new Point(10, yPos), Size = new Size(100, 20) };
					cmbHazardLevel = new ComboBox
					{
						Location = new Point(120, yPos - 2),
						Size = new Size(200, 25),
						DropDownStyle = ComboBoxStyle.DropDownList
					};
					cmbHazardLevel.Items.AddRange(new object[] { "Harmless", "ExtraCare", "Hazard", "Exposive" });
					cmbHazardLevel.SelectedIndex = 0;
					legalbox.Enabled = false;
					cmbHazardLevel.SelectedIndexChanged += CmbHazardLevel_SelectedIndexChanged;
					dynamicPanel.Controls.Add(lblHazard);
					dynamicPanel.Controls.Add(cmbHazardLevel);
					yPos += 35;
					AddTextField("Destination:", ref yPos);
					break;
				case "Explosive":
					AddTextField("Legal papers:", ref yPos);
					AddTextField("Description:", ref yPos);
					AddNumericField("Weight (kg):", ref yPos);
					AddTextField("Destination:", ref yPos);
					break;
			}
		}
		private void CmbHazardLevel_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbCargoType.SelectedIndex == 2)  // Only if Hazard selected
			{
				if (cmbHazardLevel.SelectedIndex == 0 || cmbHazardLevel.SelectedIndex == 1)
					legalbox.Enabled = false;
				else
					legalbox.Enabled = true;
			}
		}


		private void AddTextField(string labelText, ref int yPos)
		{
			var lbl = new Label { Text = labelText, Location = new Point(10, yPos), Size = new Size(100, 20) };
			var txt = new TextBox { Location = new Point(120, yPos - 2), Size = new Size(200, 25) };
			dynamicPanel.Controls.Add(lbl);
			dynamicPanel.Controls.Add(txt);
			yPos += 35;
		}
		private TextBox AddReferableTextField(string labelText, ref int yPos)
		{
			var lbl = new Label { Text = labelText, Location = new Point(10, yPos), Size = new Size(100, 20) };
			var txt = new TextBox { Location = new Point(120, yPos - 2), Size = new Size(200, 25) };
			dynamicPanel.Controls.Add(lbl);
			dynamicPanel.Controls.Add(txt);
			yPos += 35;
			return txt;
		}

		private void AddNumericField(string labelText, ref int yPos)
		{
			var lbl = new Label { Text = labelText, Location = new Point(10, yPos), Size = new Size(100, 20) };
			var txt = new TextBox { Location = new Point(120, yPos - 2), Size = new Size(200, 25) };
			txt.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
			dynamicPanel.Controls.Add(lbl);
			dynamicPanel.Controls.Add(txt);
			yPos += 35;
		}

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Enter Cargo ID!");
                return;
            }

            Id = txtId.Text.Trim();

			// Get ALL field values as List<string>
			List<string> fieldValues = GetFieldValues();

            // Create appropriate cargo type and call ConstructCargo
            ICargo cargo = cmbCargoType.SelectedItem.ToString() switch
            {
                "Normal" => new CargoNormal(),
                "Thermal" => new CargoThermal(),
                "Hazard" => new CargoChemical(),
                "Explosive" => new CargoExplosive(),
                _ => null
            };

			foreach (string value in fieldValues)
			{
				Console.WriteLine(value);  // Prints each value on new line
			}

			if (cargo != null)
            {
                cargo.ConstructCargo(fieldValues);  // ← Magic line!
                //Cargo = cargo;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
		public List<string> GetFieldValues()
		{
			var values = new List<string> { txtId.Text.Trim() };  // ID first!

			// TextBoxes
			values.AddRange(
				dynamicPanel.Controls
				.OfType<TextBox>()
				.Select(tb => tb.Text.Trim())
				.Where(text => !string.IsNullOrEmpty(text))
			);

			// CheckBoxes - convert bool to string
			values.AddRange(
				dynamicPanel.Controls
				.OfType<CheckBox>()
				.Select(chk => chk.Checked.ToString().ToLower())  // "true" or "false"
			);

			values.AddRange(
				dynamicPanel.Controls
				.OfType<ComboBox>()
				.Select(cmb => cmb.SelectedItem?.ToString() ?? "")
				.Where(text => !string.IsNullOrEmpty(text))
			);

			return values;
		}
	}

}

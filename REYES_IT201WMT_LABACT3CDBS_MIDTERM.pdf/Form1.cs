using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REYES_IT201WMT_LABACT3CDBS_MIDTERM.pdf
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void btnEvaluate_Click(object sender, EventArgs e)

        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text) || IsEmpty(txtImportance.Text) ||
        cmbUrgency.SelectedIndex == -1 || cmbRisk.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtCost.Text) || !IsNumeric(txtImportance.Text))
            {
                MessageBox.Show("Enter valid numeric values.");
                return;
            }

            double budget = double.Parse(txtBudget.Text);
            double cost = double.Parse(txtCost.Text);
            int importance = int.Parse(txtImportance.Text);

            string urgency = cmbUrgency.Text;
            string riskLevel = cmbRisk.Text;

            string affordability = CheckAffordability(budget, cost);
            int priority = ComputePriority(importance, urgency);
            string risk = EvaluateRisk(riskLevel);
            string decision = GenerateDecision(affordability, priority, risk);
            string explanation = GenerateExplanation(affordability, priority, risk);

            DisplayResult(affordability, priority, risk, decision, explanation);
        }

        bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        bool IsNumeric(string input)
        {
            return double.TryParse(input, out _);
        }

        string CheckAffordability(double budget, double cost)
        {
            if (budget >= cost)
                return "Affordable";
            else if (budget >= cost * 0.75)
                return "Critical";
            else
                return "Not Affordable";
        }

        int ComputePriority(int importance, string urgency)
        {
            int urgencyWeight = 0;

            if (urgency == "Low") urgencyWeight = 1;
            else if (urgency == "Medium") urgencyWeight = 2;
            else if (urgency == "High") urgencyWeight = 3;

            return importance * urgencyWeight;
        }

        string EvaluateRisk(string riskLevel)
        {
            if (riskLevel == "Low") return "Safe";
            else if (riskLevel == "Medium") return "Moderate";
            else return "High Risk";
        }

        string GenerateDecision(string affordability, int priority, string risk)
        {
            if (affordability == "Affordable" && priority >= 20 && risk == "Safe")
                return "Proceed Immediately";
            else if (affordability != "Not Affordable" && risk != "High Risk")
                return "Proceed with Caution";
            else if (affordability == "Critical")
                return "Delay Decision";
            else
                return "Not Recommended";
        }

        string GenerateExplanation(string affordability, int priority, string risk)
        {
            return $"Affordability: {affordability}, Priority Score: {priority}, Risk Level: {risk}.";
        }

        void DisplayResult(string aff, int priority, string risk, string decision, string explanation)
        {
            lblAffordability.Text = "Affordability: " + aff;
            lblPriority.Text = "Priority Score: " + priority;
            lblRisk.Text = "Risk Level: " + risk;
            lblDecision.Text = "Decision: " + decision;
            lblExplanation.Text = "Explanation: " + explanation;
        }

        void ResetFields()
        {
            txtBudget.Clear();
            txtCost.Clear();
            txtImportance.Clear();

            cmbUrgency.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;

            lblAffordability.Text = "Affordability: -";
            lblPriority.Text = "Priority Score: -";
            lblRisk.Text = "Risk Level: -";
            lblDecision.Text = "Decision: -";
            lblExplanation.Text = "Explanation: -";
        }
    }
}

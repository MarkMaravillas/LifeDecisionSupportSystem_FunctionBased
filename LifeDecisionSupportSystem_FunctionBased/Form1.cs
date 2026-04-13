using System;
using System.Globalization;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem_FunctionBased
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbUrgency.SelectedIndex = 0;
            cmbRisk.SelectedIndex = 0;
        }

        // --- 1. Input validation ---

        private static bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private static bool IsNumeric(string input)
        {
            return double.TryParse(input.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out _);
        }

        private bool TryParseMoney(string text, string fieldName, out double value, out string error)
        {
            error = null;
            value = 0;
            if (IsEmpty(text))
            {
                error = fieldName + " cannot be empty.";
                return false;
            }
            if (!IsNumeric(text))
            {
                error = fieldName + " must be a valid number.";
                return false;
            }
            value = double.Parse(text.Trim(), CultureInfo.CurrentCulture);
            if (value < 0)
            {
                error = fieldName + " cannot be negative.";
                return false;
            }
            return true;
        }

        // --- 2. Financial feasibility ---

        private static string CheckAffordability(double budget, double cost)
        {
            if (cost <= budget)
                return "Affordable";
            if (cost > budget * 1.5)
                return "Critical";
            return "Not Affordable";
        }

        // --- 3. Priority (urgency weight) ---

        private static int UrgencyWeight(string urgency)
        {
            switch ((urgency ?? "").Trim())
            {
                case "High": return 3;
                case "Medium": return 2;
                default: return 1;
            }
        }

        private static int ComputePriority(int importance, string urgency)
        {
            return importance * UrgencyWeight(urgency) * 10;
        }

        // --- 4. Risk ---

        private static string EvaluateRisk(string riskLevel)
        {
            switch ((riskLevel ?? "").Trim())
            {
                case "High":
                    return "High Risk";
                case "Medium":
                    return "Moderate";
                default:
                    return "Safe";
            }
        }

        // --- 5. Decision engine ---

        private static string GenerateDecision(string affordability, int priorityScore, string riskEvaluation)
        {
            if (affordability == "Critical" || riskEvaluation == "High Risk")
                return "Not Recommended";

            if (affordability == "Affordable")
            {
                if (riskEvaluation == "Safe" && priorityScore >= 60)
                    return "Proceed Immediately";
                if (riskEvaluation == "Moderate" || priorityScore >= 40)
                    return "Proceed with Caution";
                return "Delay Decision";
            }

            if (affordability == "Not Affordable")
            {
                if (priorityScore >= 50 && riskEvaluation == "Safe")
                    return "Proceed with Caution";
                return "Delay Decision";
            }

            return "Proceed with Caution";
        }

        // --- 6. Explanation ---

        private static string GenerateExplanation(
            string affordability,
            int priorityScore,
            string riskEvaluation,
            string decision)
        {
            return string.Format(
                "Financial check: {0}. Priority score: {1}. Risk: {2}. Together this supports: {3}.",
                affordability,
                priorityScore,
                riskEvaluation,
                decision);
        }

        // --- 7. Display ---

        private void DisplayResult(
            string affordability,
            int priorityScore,
            string riskEvaluation,
            string decision,
            string explanation)
        {
            txtResults.Text =
                "Affordability: " + affordability + Environment.NewLine +
                "Priority Score: " + priorityScore + Environment.NewLine +
                "Risk Level: " + riskEvaluation + Environment.NewLine +
                "Final Decision: " + decision + Environment.NewLine +
                Environment.NewLine +
                "Explanation:" + Environment.NewLine +
                explanation;
        }

        // --- 8. Reset ---

        private void ResetAll()
        {
            txtBudget.Clear();
            txtCost.Clear();
            cmbUrgency.SelectedIndex = 0;
            numImportance.Value = 5;
            cmbRisk.SelectedIndex = 0;
            txtResults.Clear();
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            double budget, cost;
            if (!TryParseMoney(txtBudget.Text, "Budget", out budget, out string errB))
            {
                MessageBox.Show(errB, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!TryParseMoney(txtCost.Text, "Estimated Cost", out cost, out string errC))
            {
                MessageBox.Show(errC, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbUrgency.SelectedIndex < 0 || cmbRisk.SelectedIndex < 0)
            {
                MessageBox.Show("Please select Urgency and Risk.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string urgency = cmbUrgency.SelectedItem.ToString();
            string risk = cmbRisk.SelectedItem.ToString();
            int importance = (int)numImportance.Value;

            string affordability = CheckAffordability(budget, cost);
            int priority = ComputePriority(importance, urgency);
            string riskEval = EvaluateRisk(risk);
            string decision = GenerateDecision(affordability, priority, riskEval);
            string explanation = GenerateExplanation(affordability, priority, riskEval, decision);

            DisplayResult(affordability, priority, riskEval, decision, explanation);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetAll();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Text.Json;
using Word = Microsoft.Office.Interop.Word;

namespace Validator
{
    public partial class Form1 : Form
    {
        private APIInteractions _api = new APIInteractions();
        private string _name = "";

        public Form1()
        {
            InitializeComponent();
            //Чернышов Р. А.
        }

        private void buttonGetData_Click(object sender, EventArgs e)
        {
            try
            {
                _name = _api.GetFullName();
                labelName.Text = $"{_name}";
                labelResult.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                labelName.Text = "ФИО: не получено";
                _name = "";
            }
        }

        private void buttonCheckData_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_name))
            {
                MessageBox.Show("Сначала получите данные!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isValid = _api.CharacterCheckRu(_name);
            labelResult.Text = isValid ? "Успешно" : "Провально";
            labelResult.ForeColor = isValid ? System.Drawing.Color.Green : System.Drawing.Color.Red;

            _api.SaveResultsToWord(dataReceived: true, isValidName: isValid);
        }
    }
}

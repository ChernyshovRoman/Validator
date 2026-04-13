using System;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Text.Json;
using Word = Microsoft.Office.Interop.Word;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Validator
{
    internal class APIInteractions
    {
        public bool CharacterCheckRu(string input)
        {
            return !string.IsNullOrWhiteSpace(input) && Regex.IsMatch(input, @"^[А-Яа-я\s]+$");
        }

        public string GetFullName()
        {
            try
            {
                return FetchFromAPI("http://localhost:4444/TransferSimulator/fullName");
            }
            catch
            {
                return FetchFromAPI("http://prb.sylas.ru/TransferSimulator/fullName");
            }
        }

        private string FetchFromAPI(string url)
        {
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            using (var response = request.GetResponse())
            using (var stream = response.GetResponseStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                var json = reader.ReadToEnd();
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.TryGetProperty("value", out JsonElement valueElement)) return valueElement.GetString() ?? "";
                }
                return "";
            }
        }

        public void SaveResultsToWord(bool dataReceived, bool isValidName)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Выберите файл ТестКейс.docx";
                dlg.FileName = "ТестКейс.docx";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                Word.Application app = null;
                Word.Document doc = null;

                try
                {
                    app = new Word.Application();
                    doc = app.Documents.Open(dlg.FileName);
                    app.Visible = false;

                    WriteBookmark(doc, "Result1", dataReceived ? "Успешно" : "Провально");

                    WriteBookmark(doc, "Result2", isValidName ? "Успешно" : "Провально");

                    doc.Save();
                    MessageBox.Show("Результаты записаны в документ!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    doc?.Close(false);
                    app?.Quit();
                    if (app != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(app);
                }
            }
        }

        private void WriteBookmark(Word.Document doc, string bookmarkName, string text)
        {
            if (!doc.Bookmarks.Exists(bookmarkName))
            {
                MessageBox.Show($"Закладка {bookmarkName} не найдена!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var bookmark = doc.Bookmarks[bookmarkName];
            var range = bookmark.Range;

            int start = range.Start;

            range.Text = text;

            doc.Bookmarks.Add(bookmarkName, doc.Range(start, start + text.Length));
        }

    }
}

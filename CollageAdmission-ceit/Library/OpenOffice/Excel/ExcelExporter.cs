using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml.Packaging;
using System.IO;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Web.Routing;

namespace Mehr.OpenOffice.Excel
{
    public class ExcelExporter<DataT> : IDisposable
    {
        public const string ExportTemplateFilePathKey = "ExportTemplateFilePathKey";
        public const string DefaultExportTemplateFileName = "ExportTemplate.xlsx";

        public SpreadsheetDocument SpreadsheetDocument { get; private set; }
        public MemoryStream MemoryStream { get; private set; }

        Func<DataT, object[]> valuesExtracter = null;
        public Func<DataT, object[]> ValuesExtracter
        {
            get
            {
                return valuesExtracter ??
                     (valuesExtracter =
                         dataRow => new RouteValueDictionary(dataRow).Values.ToArray());
            }
            set { valuesExtracter = value; }
        }

        public string[] ColumnTitles { get; set; }

        public ExcelExporter(string templateFileFullPath = null)
        {
            if (templateFileFullPath == null)
            {
                var pathResolver = ServiceLocator.Current.Resolve<IPathResolver>();
                var fileName = Setting.SettingReader.Get(ExportTemplateFilePathKey, DefaultExportTemplateFileName);
                templateFileFullPath = pathResolver.Resolve(fileName);
            }

            byte[] sourceBytes = File.ReadAllBytes(templateFileFullPath);
            MemoryStream = new MemoryStream();
            MemoryStream.Write(sourceBytes, 0, (int)sourceBytes.Length);
        //    SpreadsheetDocument = SpreadsheetDocument.Open(MemoryStream, true);
        }

        public void FillData(IEnumerable<DataT> data)
        {
            WorkbookPart workbook = SpreadsheetDocument.WorkbookPart;
            //create a reference to Sheet1  
            WorksheetPart worksheet = workbook.WorksheetParts.Last();
            SheetData sheetData = worksheet.Worksheet.GetFirstChild<SheetData>();

            // add column names to the first row  
            //Row header = new Row();
            //header.RowIndex = (UInt32)1;
            //sheetData.AppendChild(header);

            int i = 1;
            foreach (var columnTitle in ColumnTitles)
            {
                var row = sheetData.Descendants<Row>().First();
                row.RowIndex = (UInt32)1;
                var cell = row.Descendants<Cell>().Skip(i++ - 1).First();
                //cell.CellValue = new CellValue(columnTitle);

                cell.DataType = CellValues.InlineString;
                InlineString inlineString = new InlineString();
                inlineString.AppendChild(new Text() { Text = columnTitle.ToString() });
                cell.AppendChild(inlineString);

                //Cell headerCell = createTextCell(i++, 1, columnTitle);
                //header.AppendChild(headerCell);
            }

            int j = 2;
            foreach (var dataItem in data)
            {
                sheetData.AppendChild(createContentRow(dataItem, j++));
            }

            worksheet.Worksheet.Save();
        }

        private Row createContentRow(DataT dataRow, int rowIndex)
        {
            Row row = new Row
            {
                RowIndex = (UInt32)rowIndex
            };

            var values = ValuesExtracter(dataRow);

            for (int i = 0; i < values.Length; i++)
            {
                Cell dataCell = createTextCell(i + 1, rowIndex, values[i]);
                row.AppendChild(dataCell);
            }

            return row;
        }

        private Cell createTextCell(int columnIndex, int rowIndex, object cellValue)
        {
            Cell cell = new Cell();

            cell.DataType = CellValues.InlineString;
            cell.CellReference = getColumnName(columnIndex) + rowIndex;

            InlineString inlineString = new InlineString();
            Text t = new Text();

            if (cellValue != null)
                t.Text = cellValue.ToString();
            inlineString.AppendChild(t);
            cell.AppendChild(inlineString);

            return cell;
        }

        private string getColumnName(int columnIndex)
        {
            int dividend = columnIndex;
            string columnName = String.Empty;
            int modifier;

            while (dividend > 0)
            {
                modifier = (dividend - 1) % 26;
                columnName =
                    Convert.ToChar(65 + modifier).ToString() + columnName;
                dividend = (int)((dividend - modifier) / 26);
            }

            return columnName;
        }

        private void CloseInMemoryDocument()
        {
            if (SpreadsheetDocument != null)
            {
                SpreadsheetDocument.Close();
                SpreadsheetDocument.Dispose();
                SpreadsheetDocument = null;
            }
        }

        private void CloseInMemoryStream()
        {
            if (MemoryStream != null)
            {
                MemoryStream.Close();
                MemoryStream.Dispose();
                MemoryStream = null;
            }
        }

        public void Close()
        {
            CloseInMemoryDocument();
            CloseInMemoryStream();
        }

        public void Dispose()
        {
            Close();
        }

        public byte[] SaveAs()
        {
            byte[] outputBytes;

            //Close the in-memory document to ensure the memory stream is ready for saving
            CloseInMemoryDocument();
            try
            {
                outputBytes = MemoryStream.ToArray();
            }
            finally
            {
                //Now close the memory stream. 
                //The in-memory document has already been closed above 
                //and there's no point having one without the other!
                CloseInMemoryStream();
            }

            return outputBytes;

        }
    }
}

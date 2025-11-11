using DocumentFormat.OpenXml;
using Galaxy.Common;
using AdminUtility;
using System.Data;
using System.Globalization;
using ApplicationObjects;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Packaging;
using ApplicationEntity;
using Galaxy.Workflow.Runtime;


namespace ApplicationUtility
{
    public static class FileWrapper
    {
        public static List<string> image_extensions = new List<string> { "JPG", "JPE", "JPEG", "BMP", "GIF", "TIF", "PNG", "JFIF" };
        public static List<string> application_extensions = new List<string> { "PDF" };
        public static List<string> excel_extensions = new List<string> { "XLSX", "XLS" };

        public static string file_type_image = "image/";
        public static string file_type_application = "application/";
        public static string file_type_excel = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        public static string file_type_text = "text/plain";


        public static bool WriteFile(string aFilePath, string aFileName, string abase64_file_content, out decimal afile_length, out uMessage auMessage)
        {
            try
            {
                bool is_file_written = false;
                auMessage = null;
                afile_length = 0;
                if (!string.IsNullOrEmpty(aFilePath) && !string.IsNullOrEmpty(aFileName) && !string.IsNullOrEmpty(abase64_file_content))
                {
                    string actual_file_path = GetPlatFormFilePath(Path.Join(aFilePath, aFileName));

                    if (!IsDirectoryExists(aFilePath))
                        CreateDirectory(aFilePath);


                    if (IsFileExists(actual_file_path))
                        DeleteFile(actual_file_path);


                    using (FileStream fileStr = new FileStream(actual_file_path, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                    {
                        string base64 = abase64_file_content.Split(',')[1];
                        byte[] byteArr = Convert.FromBase64String(base64);
                        fileStr.Write(byteArr, 0, byteArr.Length);
                        is_file_written = true;
                        afile_length = Convert.ToDecimal(fileStr.Length);
                    }
                }
                else
                {
                    auMessage = ApplicationWrapper.GetuMessageByMessageNoForErrorMsgType(0);
                }
                return is_file_written;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static string GetPlatFormFilePath(string aFilePath, string aFileName = "")
        {
            try
            {
                if (string.IsNullOrEmpty(aFileName))
                    return CommonUtil.GetPlatformFilePath(aFilePath);
                else
                    return CommonUtil.GetPlatformFilePath(Path.Join(aFilePath, aFileName));
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static bool IsFileExists(string aActualFilePath)
        {
            try
            {
                return File.Exists(aActualFilePath);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }

        public static bool IsDirectoryExists(string aActualFilePath)
        {
            try
            {
                return Directory.Exists(aActualFilePath);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static void CreateDirectory(string aActualFilePath)
        {
            try
            {
                Directory.CreateDirectory(aActualFilePath);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static void DeleteFile(string aActualFilePath)
        {
            try
            {
                File.Delete(aActualFilePath);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static byte[] GetFileAsByteArrayFromFilePath(string aActualFilePath)
        {
            try
            {
                return File.ReadAllBytes(aActualFilePath);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static byte[] GetFile(string aFileLocation)
        {
            FileStream fileSt = null;
            byte[] istrFileContent = { };
            try
            {
                if (!string.IsNullOrWhiteSpace(aFileLocation) && FileWrapper.IsFileExists(aFileLocation))
                {
                    using (fileSt = new FileStream(aFileLocation, FileMode.Open, FileAccess.Read))
                    {
                        using (BinaryReader reader = new BinaryReader(fileSt))
                        {
                            istrFileContent = reader.ReadBytes(Convert.ToInt32(fileSt.Length));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return istrFileContent;
            }
            finally
            {
                if (fileSt != null)
                {
                    fileSt.Dispose();
                }
            }
            return istrFileContent;
        }

        public static byte[] GetFileByRelativePath(string file_path)
        {
            if (string.IsNullOrWhiteSpace(file_path))
                return null;

            byte[] file_byte = null;
            string base_path = AdminWrapper.GetAttachmentFolderPath();
            //base_path = "D:\\usr\\share\\dotnet\\Project\\FID\\Files";
            base_path = CommonUtil.GetPlatformFilePath(base_path);

            if (FileWrapper.IsFileExists(Path.Combine(base_path, file_path)))
            {
                file_byte = GetFileAsByteArrayFromFilePath(Path.Combine(base_path, file_path));
            }
            return file_byte;
        }

        public static class Excel
        {
            public static Stylesheet GenerateStylesheet()
            {
                Stylesheet styleSheet = null;

                Fonts fonts = new Fonts(
                    new Font( // Index 0 - default
                        new FontSize() { Val = 11 },
                        new FontName() { Val = "Calibri" }
                    ),
                    new Font( // Index 1 - header.
                        new FontSize() { Val = 11 },
                         new FontName() { Val = "Calibri" },
                        new Bold(),
                        new Color() { Rgb = "FFFFFF" }
                    ),
                    new Font( // Index 2 - header.
                        new FontSize() { Val = 11 },
                         new FontName() { Val = "Calibri" },
                       new Bold()
                    ),
                    new Font( // Index 3 - header.
                        new FontSize() { Val = 11 },
                        new FontName() { Val = "Times New Roman" },
                        new Bold() { Val = true }
                    ));
                Fills fills = new Fills(
                        new Fill(new PatternFill() { PatternType = PatternValues.None, ForegroundColor = new ForegroundColor() { Rgb = "F8F8FF" }, BackgroundColor = new BackgroundColor() { Indexed = (UInt32Value)64U } }), // Index 0 - default
                        new Fill(new PatternFill() { PatternType = PatternValues.None }), // Index 1 - default
                        new Fill(new PatternFill()
                        {
                            PatternType = PatternValues.Solid,
                            ForegroundColor = new ForegroundColor() { Rgb = "e89854" },
                            BackgroundColor = new BackgroundColor() { Indexed = (UInt32Value)64U }
                        }) // Index 2 - default,
                    );
                Borders borders = new Borders(
                        new Border(), // index 0 default
                        new Border( // index 1 black border
                            new LeftBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                            new RightBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                            new TopBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                            new BottomBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                            new DiagonalBorder()));
                CellFormats cellFormats = new CellFormats(
                        new CellFormat(), // default
                        new CellFormat(new Alignment() { WrapText = true }) { FontId = 0, FillId = 0, BorderId = 1, ApplyBorder = true }, // body
                        new CellFormat { FontId = 2, FillId = 2, BorderId = 1, ApplyBorder = true },// header // body
                        new CellFormat { FontId = 2, FillId = 0, BorderId = 1, ApplyBorder = true }, // header // body
                        new CellFormat { FontId = 3, FillId = 0, BorderId = 1, ApplyBorder = true }
                    );
                styleSheet = new Stylesheet(fonts, fills, borders, cellFormats);
                return styleSheet;
            }
            public static void SetColumnWidthForWithDrawalExcel(WorksheetPart worksheetPart)
            {
                Columns columns = new Columns(
                                        new Column
                                        {
                                            Min = 1,
                                            Max = 50,
                                            Width = 25,
                                            CustomWidth = true
                                        },
                                         new Column
                                         {
                                             Min = 1,
                                             Max = 50,
                                             Width = 25,
                                             CustomWidth = true
                                         });
                worksheetPart.Worksheet.AppendChild(columns);
            }
            public static Cell ConstructCell(string value, CellValues dataType, uint styleIndex = 0)
            {
                if (string.IsNullOrWhiteSpace(value))
                    value = string.Empty;

                return new Cell()
                {
                    CellValue = new CellValue(value),
                    DataType = new EnumValue<CellValues>(dataType),
                    StyleIndex = styleIndex
                };
            }
            public static void GenerateExcelFileForSearchResults(string screen_name, string folder_path, Dictionary<string, string> column_names, DataTable data_table, out string file_name, out byte[] generated_file)
            {
                SpreadsheetDocument document = null;
                generated_file = null;
                try
                {
                    file_name = string.Empty;
                    string attachment_folder_path = string.Empty;
                    string acctual_folder_path = string.Empty;
                    file_name = screen_name + "_" + "Search_Results" + "_" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".xlsx";
                    attachment_folder_path = AdminWrapper.GetAttachmentFolderPath();
                    acctual_folder_path = GetPlatFormFilePath(attachment_folder_path, folder_path);

                    if (!IsDirectoryExists(acctual_folder_path))
                        CreateDirectory(acctual_folder_path);

                    string actual_file_path = GetPlatFormFilePath(acctual_folder_path, file_name);

                    using (document = SpreadsheetDocument.Create(actual_file_path, SpreadsheetDocumentType.Workbook))
                    {
                        WorkbookPart workbookPart = document.AddWorkbookPart();
                        workbookPart.Workbook = new Workbook();

                        WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                        worksheetPart.Worksheet = new Worksheet();

                        WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                        stylePart.Stylesheet = Excel.GenerateStylesheet();
                        stylePart.Stylesheet.Save();

                        Excel.SetColumnWidthForWithDrawalExcel(worksheetPart);
                        Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
                        Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = screen_name + " Results" };

                        sheets.Append(sheet);

                        workbookPart.Workbook.Save();

                        SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                        List<String> to_be_removed_data_table_columns = new List<string>();
                        if (data_table != null && data_table.Columns != null && data_table.Columns.Count > 0)
                        {
                            foreach (DataColumn column in data_table.Columns)
                            {
                                var col_name = column.ColumnName.ToUpperInvariant();
                                if (!column_names.Keys.Contains(col_name))
                                {
                                    to_be_removed_data_table_columns.Add(column.ColumnName);
                                }
                            }
                        }

                        if (to_be_removed_data_table_columns != null && to_be_removed_data_table_columns.Count > 0)
                        {
                            if (data_table != null && data_table.Columns != null && data_table.Columns.Count > 0)
                            {
                                foreach (string column in to_be_removed_data_table_columns)
                                {
                                    if (data_table.Columns.Contains(column))
                                    {
                                        data_table.Columns.Remove(column);
                                    }
                                }
                            }
                        }


                        List<String> data_table_columns = new List<string>();

                        // Constructing header
                        Row header_row = new Row();
                        foreach (DataColumn column in data_table.Columns)
                        {
                            // Check if the dictionary contains the key
                            if (column_names.TryGetValue(column.ColumnName.ToUpperInvariant(), out string header_binding_value))
                            {
                                // Use header_binding_value as needed
                                header_row.AppendChild(Excel.ConstructCell(header_binding_value, CellValues.String, 2));
                            }
                            data_table_columns.Add(column.ColumnName);
                        }

                        // Insert the header row to the Sheet Data
                        sheetData.AppendChild(header_row);

                        // Constructing Search Results
                        foreach (DataRow dsrow in data_table.Rows)
                        {
                            Row newRow = new Row();
                            foreach (String col in data_table_columns)
                            {
                                Type column_type = dsrow[col].GetType();

                                switch (column_type.Name)
                                {
                                    case "DateTime":
                                        DateTime value = dsrow[col] == DBNull.Value ? DateTime.MinValue : (DateTime)dsrow[col];
                                        string row_value = string.Empty;

                                        if (value != DateTime.MinValue)
                                            row_value = GetDateTimeConversion(value);

                                        newRow.AppendChild(Excel.ConstructCell(row_value, CellValues.Date, 1));
                                        break;
                                    case "DBNull":
                                        newRow.AppendChild(Excel.ConstructCell("", CellValues.Number, 1));
                                        break;
                                    default:
                                        if (col == "ACTUAL_TAT_IN_MINUTES" && screen_name == "OfficerAssignedHistoryReport")
                                        {
                                            decimal actual_tat_in_minutes = Convert.ToDecimal(dsrow[col]);
                                            string actual_tat_in_words = blWorkflow.ConvertMinutesToWorkingTime(Convert.ToInt32(actual_tat_in_minutes), out int days, out int hours, out int minutes);
                                            newRow.AppendChild(Excel.ConstructCell(actual_tat_in_words, CellValues.String, 1));
                                        }
                                        else
                                        {
                                            newRow.AppendChild(Excel.ConstructCell(dsrow[col].ToString(), CellValues.String, 1));
                                        }
                                        break;
                                }
                            }

                            sheetData.AppendChild(newRow);
                        }

                        worksheetPart.Worksheet.Save();
                    }

                    if (IsFileExists(actual_file_path))
                        generated_file = GetFileAsByteArrayFromFilePath(actual_file_path);
                }
                catch (Exception ex)
                {
                    ErrorLog.Instance.WriteErrorLog(ex);
                    throw;
                }

                finally
                {
                    if (document != null)
                    {
                        document.Dispose();
                    }
                }
            }
            private static string GetDateTimeConversion(DateTime? aDateTime)
            {
                DateTime minValue = DateTime.MinValue;
                if (aDateTime != null)
                {
                    string text = string.Empty;
                    if (ConfigurationManager.AppSettings.Keys.Contains("DateTimeBindFormat"))
                    {
                        text = ConfigurationManager.AppSettings["DateTimeBindFormat"];
                    }

                    List<string> list = new List<string>();
                    if (!string.IsNullOrEmpty(text))
                    {
                        list.Add(text);
                    }

                    list.AddRange(CultureInfo.CurrentCulture.DateTimeFormat.GetAllDateTimePatterns().ToList());
                    try
                    {
                        return DateTime.ParseExact(Convert.ToString(aDateTime), list.ToArray(), CultureInfo.CurrentCulture).ToString(text);
                    }
                    catch (Exception ex)
                    {
                        ErrorLog.Instance.WriteErrorLog(ex);
                        return aDateTime.ToString();
                    }
                }
                return minValue.ToString();
            }
        }

        public static class AppExcel
        {
            public static string GenerateExcelFileForInProgressPermitApplication(string screen_name, string config_folder_path,
                List<string> column_names, List<busPermitApplication> ilstbusPermitApplication,
                out string file_name, out byte[] generated_file)
            {
                SpreadsheetDocument document = null;
                generated_file = null;
                file_name = string.Empty;
                string file_path = string.Empty; string base_path = string.Empty; string file_folder_path = string.Empty;
                IEnumerable<IGrouping<string, busPermitApplication>> groupPermitApplication = null;

                try
                {
                    base_path = AdminWrapper.GetAttachmentFolderPath();
                    file_name = screen_name + "_" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".xlsx";
                    file_folder_path = GetPlatFormFilePath(base_path, config_folder_path);

                    if (!IsDirectoryExists(file_folder_path))
                        CreateDirectory(file_folder_path);

                    file_path = GetPlatFormFilePath(file_folder_path, file_name);

                    using (document = SpreadsheetDocument.Create(file_path, SpreadsheetDocumentType.Workbook))
                    {
                        WorkbookPart workbookPart = document.AddWorkbookPart();
                        workbookPart.Workbook = new Workbook();

                        WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                        worksheetPart.Worksheet = new Worksheet();

                        WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                        stylePart.Stylesheet = Excel.GenerateStylesheet();
                        stylePart.Stylesheet.Save();

                        Excel.SetColumnWidthForWithDrawalExcel(worksheetPart);
                        Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
                        Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = screen_name };

                        sheets.Append(sheet);

                        workbookPart.Workbook.Save();

                        SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                        /// Application Data
                        AddEmptyRow(sheetData);
                        AddEmptyRow(sheetData);

                        // Report Date
                        Row ReportDate_Row = CreateRowForReportDate();
                        sheetData.AppendChild(ReportDate_Row);

                        // Add Empty Row
                        AddEmptyRow(sheetData);
                        AddEmptyRow(sheetData);

                        if (ilstbusPermitApplication != null && ilstbusPermitApplication.Count > 0)
                        {
                            groupPermitApplication = ilstbusPermitApplication.GroupBy(x => x.idoBase.assigned_to_full_name);

                            foreach (var obj in groupPermitApplication)
                            {
                                if (obj != null && obj.Key != null)
                                {
                                    // Add Officer Name
                                    Row officer_name = CreateRowForOfficerName(obj.Key);
                                    sheetData.AppendChild(officer_name);

                                    AddEmptyRow(sheetData);

                                    // Add Application Column
                                    Row column_name_row = CreateRowForColumnHeader(column_names);
                                    sheetData.AppendChild(column_name_row);

                                    // Add Application Value
                                    CreateRowsForAppData(sheetData, obj);
                                }
                                // Add Empty Row
                                AddEmptyRow(sheetData);
                                AddEmptyRow(sheetData);
                            }
                        }

                        worksheetPart.Worksheet.Save();
                    }

                    if (IsFileExists(file_path))
                        generated_file = GetFileAsByteArrayFromFilePath(file_path);
                }
                catch (Exception ex)
                {
                    ErrorLog.Instance.WriteErrorLog(ex);
                    throw;
                }

                finally
                {
                    if (document != null)
                    {
                        document.Dispose();
                    }
                }
                return file_path;
            }
            private static string GetDateTimeConversion(DateTime? aDateTime)
            {
                DateTime minValue = DateTime.MinValue;
                if (aDateTime != null)
                {
                    string text = string.Empty;
                    if (ConfigurationManager.AppSettings.Keys.Contains("DateTimeBindFormat"))
                    {
                        text = ConfigurationManager.AppSettings["DateTimeBindFormat"];
                    }

                    List<string> list = new List<string>();
                    if (!string.IsNullOrEmpty(text))
                    {
                        list.Add(text);
                    }

                    list.AddRange(CultureInfo.CurrentCulture.DateTimeFormat.GetAllDateTimePatterns().ToList());
                    try
                    {
                        return DateTime.ParseExact(Convert.ToString(aDateTime), list.ToArray(), CultureInfo.CurrentCulture).ToString(text);
                    }
                    catch (Exception ex)
                    {
                        ErrorLog.Instance.WriteErrorLog(ex);
                        return aDateTime.ToString();
                    }
                }
                return minValue.ToString();
            }
            internal static void AddEmptyRow(SheetData sheetData)
            {
                sheetData.AppendChild(new Row());
            }
            internal static Row CreateRowForPermitApplicationData(busPermitApplication permitAppData)
            {
                if (permitAppData == null || permitAppData.idoBase == null || permitAppData.idoBase.permit_application_id <= 0)
                    return new Row();

                // var applied_date = permitAppData.idoBase.applied_date != null ? Convert.ToDateTime(permitAppData.idoBase.applied_date).ToString("dd/MM/yyyy"):"";
                // var assigned_Date = permitAppData.idoBase.assigned_Date != null ? Convert.ToDateTime(permitAppData.idoBase.assigned_Date).ToString("dd/MM/yyyy"):"";

                Row row = new Row();
                row.AppendChild(Excel.ConstructCell(permitAppData.idoBase.permit_application_no, CellValues.String, 1));
                row.AppendChild(Excel.ConstructCell(permitAppData.idoBase.application_type_description, CellValues.String, 1));
                row.AppendChild(Excel.ConstructCell(permitAppData.idoBase.employer_name, CellValues.String, 1));
                row.AppendChild(Excel.ConstructCell(permitAppData.idoBase.applicant_name, CellValues.String, 1));
                row.AppendChild(Excel.ConstructCell(Convert.ToDateTime(permitAppData.idoBase.applied_date).ToString("dd/MM/yyyy"), CellValues.String, 1));
                row.AppendChild(Excel.ConstructCell(Convert.ToDateTime(permitAppData.idoBase.assigned_Date).ToString("dd/MM/yyyy"), CellValues.String, 1));
                row.AppendChild(Excel.ConstructCell(permitAppData.idoBase.no_of_days_from_applied_date.ToString(), CellValues.String, 1));
                row.AppendChild(Excel.ConstructCell(permitAppData.idoBase.no_of_days_from_assigned_date.ToString(), CellValues.String, 1));

                return row;
            }
            internal static Row CreateRowForColumnHeader(List<string> column_names)
            {
                if (column_names is null || column_names.Count <= 0)
                    return new Row();

                Row row = new Row();
                foreach (var column_name in column_names)
                {
                    row.AppendChild(Excel.ConstructCell(column_name, CellValues.String, 4));
                }
                return row;
            }
            internal static Row CreateRowForOfficerName(string column_names)
            {
                Row row = new Row();
                row.AppendChild(Excel.ConstructCell("Officer Name", CellValues.String, 4));
                row.AppendChild(Excel.ConstructCell(column_names, CellValues.String, 1));
                return row;
            }
            internal static Row CreateRowForReportDate()
            {
                Row row = new Row();
                string currentDate = DateTime.Now.ToString("dd/MM/yyyy");
                row.AppendChild(Excel.ConstructCell("Report Date", CellValues.Date, 4));
                row.AppendChild(Excel.ConstructCell(currentDate, CellValues.Date, 1));
                return row;
            }
            internal static void CreateRowsForAppData(SheetData sheetData, IGrouping<string, busPermitApplication> ilstbusPermitApplications)
            {
                if (ilstbusPermitApplications == null || ilstbusPermitApplications.Count() <= 0)
                    return;

                foreach (var column_value in ilstbusPermitApplications.OrderByDescending(x => x.idoBase.no_of_days_from_assigned_date))
                {
                    // Create row for permit data
                    Row column_value_row = CreateRowForPermitApplicationData(column_value);
                    sheetData.AppendChild(column_value_row);
                }
            }
        }

        public static class ReportExcel
        {
            public static Stylesheet GenerateStylesheet()
            {
                Stylesheet styleSheet = null;

                Fonts fonts = new Fonts(
                    new Font( // Index 0 - default
                        new FontSize() { Val = 11 },
                        new FontName() { Val = "Calibri" }
                    ),
                    new Font( // Index 1 - header.
                        new FontSize() { Val = 11 },
                         new FontName() { Val = "Calibri" },
                        new Bold(),
                        new Color() { Rgb = "FFFFFF" }
                    ),
                    new Font( // Index 2 - header.
                        new FontSize() { Val = 11 },
                         new FontName() { Val = "Calibri" },
                       new Bold()
                    ),
                    new Font( // Index 3 - header.
                        new FontSize() { Val = 11 },
                        new FontName() { Val = "Times New Roman" },
                        new Bold() { Val = true }
                    ));
                Fills fills = new Fills(
                        new Fill(new PatternFill() { PatternType = PatternValues.None, ForegroundColor = new ForegroundColor() { Rgb = "F8F8FF" }, BackgroundColor = new BackgroundColor() { Indexed = (UInt32Value)64U } }), // Index 0 - default
                        new Fill(new PatternFill() { PatternType = PatternValues.None }), // Index 1 - default
                        new Fill(new PatternFill()
                        {
                            PatternType = PatternValues.Solid,
                            ForegroundColor = new ForegroundColor() { Rgb = "e89854" },
                            BackgroundColor = new BackgroundColor() { Indexed = (UInt32Value)64U }
                        }) // Index 2 - default,
                    );
                Borders borders = new Borders(
                        new Border(), // index 0 default
                        new Border( // index 1 black border
                            new LeftBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                            new RightBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                            new TopBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                            new BottomBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                            new DiagonalBorder()));
                CellFormats cellFormats = new CellFormats(
                        new CellFormat(), // default
                        new CellFormat(new Alignment() { WrapText = true }) { FontId = 0, FillId = 0, BorderId = 1, ApplyBorder = true }, // body
                        new CellFormat { FontId = 2, FillId = 2, BorderId = 1, ApplyBorder = true },// header // body
                        new CellFormat { FontId = 2, FillId = 0, BorderId = 1, ApplyBorder = true }, // header // body
                        new CellFormat { FontId = 3, FillId = 0, BorderId = 1, ApplyBorder = true }
                    );
                styleSheet = new Stylesheet(fonts, fills, borders, cellFormats);
                return styleSheet;
            }
            public static void SetColumnWidthForWithDrawalExcel(WorksheetPart worksheetPart)
            {
                Columns columns = new Columns(
                                        new Column
                                        {
                                            Min = 1,
                                            Max = 50,
                                            Width = 25,
                                            CustomWidth = true
                                        },
                                         new Column
                                         {
                                             Min = 1,
                                             Max = 50,
                                             Width = 25,
                                             CustomWidth = true
                                         });
                worksheetPart.Worksheet.AppendChild(columns);
            }
            public static Cell ConstructCell(string value, CellValues dataType, uint styleIndex = 0)
            {
                if (string.IsNullOrWhiteSpace(value))
                    value = string.Empty;

                return new Cell()
                {
                    CellValue = new CellValue(value),
                    DataType = new EnumValue<CellValues>(dataType),
                    StyleIndex = styleIndex
                };
            }
            public static void GenerateExcelFileForSearchResult(string screen_name, string folder_path,
    Dictionary<string, string> column_names, Dictionary<string, string> column_names1,
    DataTable data_table, DataTable data_table1,
    out string file_name, out byte[] generated_file)
            {
                SpreadsheetDocument document = null;
                generated_file = null;
                try
                {
                    file_name = string.Empty;
                    string attachment_folder_path = string.Empty;
                    string acctual_folder_path = string.Empty;
                    file_name = screen_name + "_" + "Search_Results" + "_" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".xlsx";
                    attachment_folder_path = AdminWrapper.GetAttachmentFolderPath();
                    acctual_folder_path = GetPlatFormFilePath(attachment_folder_path, folder_path);

                    if (!IsDirectoryExists(acctual_folder_path))
                        CreateDirectory(acctual_folder_path);

                    string actual_file_path = GetPlatFormFilePath(acctual_folder_path, file_name);

                    using (document = SpreadsheetDocument.Create(actual_file_path, SpreadsheetDocumentType.Workbook))
                    {
                        WorkbookPart workbookPart = document.AddWorkbookPart();
                        workbookPart.Workbook = new Workbook();

                        WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                        worksheetPart.Worksheet = new Worksheet();

                        WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                        stylePart.Stylesheet = Excel.GenerateStylesheet();
                        stylePart.Stylesheet.Save();

                        Excel.SetColumnWidthForWithDrawalExcel(worksheetPart);
                        Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
                        Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = screen_name + " Results" };

                        sheets.Append(sheet);

                        workbookPart.Workbook.Save();

                        SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                        List<String> to_be_removed_data_table_columns = new List<string>();
                        if (data_table != null && data_table.Columns != null && data_table.Columns.Count > 0)
                        {
                            foreach (DataColumn column in data_table.Columns)
                            {
                                var col_name = column.ColumnName.ToUpperInvariant();
                                if (!column_names.Keys.Contains(col_name))
                                {
                                    to_be_removed_data_table_columns.Add(column.ColumnName);
                                }
                            }
                        }

                        if (to_be_removed_data_table_columns != null && to_be_removed_data_table_columns.Count > 0)
                        {
                            if (data_table != null && data_table.Columns != null && data_table.Columns.Count > 0)
                            {
                                foreach (string column in to_be_removed_data_table_columns)
                                {
                                    if (data_table.Columns.Contains(column))
                                    {
                                        data_table.Columns.Remove(column);
                                    }
                                }
                            }
                        }


                        List<String> data_table_columns = new List<string>();

                        // Constructing header
                        Row header_row = new Row();
                        foreach (DataColumn column in data_table.Columns)
                        {
                            // Check if the dictionary contains the key
                            if (column_names.TryGetValue(column.ColumnName.ToUpperInvariant(), out string header_binding_value))
                            {
                                // Use header_binding_value as needed
                                header_row.AppendChild(Excel.ConstructCell(header_binding_value, CellValues.String, 2));
                            }
                            data_table_columns.Add(column.ColumnName);
                        }

                        // Insert the header row to the Sheet Data
                        sheetData.AppendChild(header_row);

                        // Constructing Search Results
                        foreach (DataRow dsrow in data_table.Rows)
                        {
                            Row newRow = new Row();
                            foreach (String col in data_table_columns)
                            {
                                Type column_type = dsrow[col].GetType();

                                switch (column_type.Name)
                                {
                                    case "DateTime":
                                        DateTime value = dsrow[col] == DBNull.Value ? DateTime.MinValue : (DateTime)dsrow[col];
                                        string row_value = string.Empty;

                                        if (value != DateTime.MinValue)
                                            row_value = GetDateTimeConversion(value);

                                        newRow.AppendChild(Excel.ConstructCell(row_value, CellValues.Date, 1));
                                        break;
                                    case "DBNull":
                                        newRow.AppendChild(Excel.ConstructCell("", CellValues.Number, 1));
                                        break;
                                    default:
                                        newRow.AppendChild(Excel.ConstructCell(dsrow[col].ToString(), CellValues.String, 1));
                                        break;
                                }
                            }

                            sheetData.AppendChild(newRow);
                        }

                        List<String> to_be_removed_data_table_columns1 = new List<string>();
                        if (data_table1 != null && data_table1.Columns != null && data_table1.Columns.Count > 0)
                        {
                            foreach (DataColumn column1 in data_table1.Columns)
                            {
                                var col_name1 = column1.ColumnName.ToUpperInvariant();
                                if (!column_names.Keys.Contains(col_name1))
                                {
                                    to_be_removed_data_table_columns1.Add(column1.ColumnName);
                                }
                            }
                        }

                        if (to_be_removed_data_table_columns1 != null && to_be_removed_data_table_columns1.Count > 0)
                        {
                            if (data_table != null && data_table.Columns != null && data_table.Columns.Count > 0)
                            {
                                foreach (string column in to_be_removed_data_table_columns)
                                {
                                    if (data_table.Columns.Contains(column))
                                    {
                                        data_table.Columns.Remove(column);
                                    }
                                }
                            }
                        }


                        List<String> data_table_columns1 = new List<string>();

                        // Constructing header
                        Row header_row1 = new Row();
                        foreach (DataColumn column1 in data_table1.Columns)
                        {
                            // Check if the dictionary contains the key
                            if (column_names1.TryGetValue(column1.ColumnName.ToUpperInvariant(), out string header_binding_value1))
                            {
                                // Use header_binding_value as needed
                                header_row1.AppendChild(Excel.ConstructCell(header_binding_value1, CellValues.String, 2));
                            }
                            data_table_columns1.Add(column1.ColumnName);
                        }

                        // Insert the header row to the Sheet Data
                        sheetData.AppendChild(header_row1);

                        // Constructing Search Results
                        foreach (DataRow dsrow1 in data_table1.Rows)
                        {
                            Row newRow1 = new Row();
                            foreach (String col1 in data_table_columns1)
                            {
                                Type column_type1 = dsrow1[col1].GetType();

                                switch (column_type1.Name)
                                {
                                    case "DateTime":
                                        DateTime value1 = dsrow1[col1] == DBNull.Value ? DateTime.MinValue : (DateTime)dsrow1[col1];
                                        string row_value1 = string.Empty;

                                        if (value1 != DateTime.MinValue)
                                            row_value1 = GetDateTimeConversion(value1);

                                        newRow1.AppendChild(Excel.ConstructCell(row_value1, CellValues.Date, 1));
                                        break;
                                    case "DBNull":
                                        newRow1.AppendChild(Excel.ConstructCell("", CellValues.Number, 1));
                                        break;
                                    default:
                                        newRow1.AppendChild(Excel.ConstructCell(dsrow1[col1].ToString(), CellValues.String, 1));
                                        break;
                                }
                            }

                            sheetData.AppendChild(newRow1);
                        }



                        worksheetPart.Worksheet.Save();
                    }

                    if (IsFileExists(actual_file_path))
                        generated_file = GetFileAsByteArrayFromFilePath(actual_file_path);
                }
                catch (Exception ex)
                {
                    ErrorLog.Instance.WriteErrorLog(ex);
                    throw;
                }

                finally
                {
                    if (document != null)
                    {
                        document.Dispose();
                    }
                }
            }

            private static string GetDateTimeConversion(DateTime? aDateTime)
            {
                DateTime minValue = DateTime.MinValue;
                if (aDateTime != null)
                {
                    string text = string.Empty;
                    if (ConfigurationManager.AppSettings.Keys.Contains("DateTimeBindFormat"))
                    {
                        text = ConfigurationManager.AppSettings["DateTimeBindFormat"];
                    }

                    List<string> list = new List<string>();
                    if (!string.IsNullOrEmpty(text))
                    {
                        list.Add(text);
                    }

                    list.AddRange(CultureInfo.CurrentCulture.DateTimeFormat.GetAllDateTimePatterns().ToList());
                    try
                    {
                        return DateTime.ParseExact(Convert.ToString(aDateTime), list.ToArray(), CultureInfo.CurrentCulture).ToString(text);
                    }
                    catch (Exception ex)
                    {
                        ErrorLog.Instance.WriteErrorLog(ex);
                        return aDateTime.ToString();
                    }
                }
                return minValue.ToString();
            }

        }

    }
}

using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SmartAssetMangment.Models;
using System.Data;

namespace SmartAssetMangment.Controllers
{
    public class AssetController : Controller
    {
        private readonly IConfiguration _configuration;

        public AssetController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        #region Add Asset
        [HttpGet]
        public IActionResult AddAsset() => View();

        [HttpPost]
        public IActionResult AddAsset(Asset asset)
        {
            if (!ModelState.IsValid)
                return View(asset);

            try
            {
                string connString = _configuration.GetConnectionString("DefaultConnection");
                using var conn = new SqlConnection(connString);

                string query = @"
                    INSERT INTO Assets
                    (AssetID, AMType, AMOwner, OwnerPRNO, Dept, Section, NTE, IPADR, Model, Processor, ProcessorBit, RAM, HardDisk, OS, AntiVirus, ActiveDR, WarrantyAMC, WarrantyExpDate, AMCExpDate, PONo, Status, Remarks)
                    VALUES
                    (@AssetID, @AMType, @AMOwner, @OwnerPRNO, @Dept, @Section, @NTE, @IPADR, @Model, @Processor, @ProcessorBit, @RAM, @HardDisk, @OS, @AntiVirus, @ActiveDR, @WarrantyAMC, @WarrantyExpDate, @AMCExpDate, @PONo, @Status, @Remarks)";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AssetID", asset.AssetID ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@AMType", string.IsNullOrEmpty(asset.AMType) ? DBNull.Value : asset.AMType);
                cmd.Parameters.AddWithValue("@AMOwner", string.IsNullOrEmpty(asset.AMOwner) ? DBNull.Value : asset.AMOwner);
                cmd.Parameters.AddWithValue("@OwnerPRNO", string.IsNullOrEmpty(asset.OwnerPRNO) ? DBNull.Value : asset.OwnerPRNO);
                cmd.Parameters.AddWithValue("@Dept", string.IsNullOrEmpty(asset.Dept) ? DBNull.Value : asset.Dept);
                cmd.Parameters.AddWithValue("@Section", string.IsNullOrEmpty(asset.Section) ? DBNull.Value : asset.Section);
                cmd.Parameters.AddWithValue("@NTE", string.IsNullOrEmpty(asset.NTE) ? DBNull.Value : asset.NTE);
                cmd.Parameters.AddWithValue("@IPADR", string.IsNullOrEmpty(asset.IPADR) ? DBNull.Value : asset.IPADR);
                cmd.Parameters.AddWithValue("@Model", string.IsNullOrEmpty(asset.Model) ? DBNull.Value : asset.Model);
                cmd.Parameters.AddWithValue("@Processor", string.IsNullOrEmpty(asset.Processor) ? DBNull.Value : asset.Processor);
                cmd.Parameters.AddWithValue("@ProcessorBit", string.IsNullOrEmpty(asset.ProcessorBit) ? DBNull.Value : asset.ProcessorBit);
                cmd.Parameters.AddWithValue("@RAM", string.IsNullOrEmpty(asset.RAM) ? DBNull.Value : asset.RAM);
                cmd.Parameters.AddWithValue("@HardDisk", string.IsNullOrEmpty(asset.HardDisk) ? DBNull.Value : asset.HardDisk);
                cmd.Parameters.AddWithValue("@OS", string.IsNullOrEmpty(asset.OS) ? DBNull.Value : asset.OS);
                cmd.Parameters.AddWithValue("@AntiVirus", string.IsNullOrEmpty(asset.AntiVirus) ? DBNull.Value : asset.AntiVirus);
                cmd.Parameters.AddWithValue("@ActiveDR", string.IsNullOrEmpty(asset.ActiveDR) ? DBNull.Value : asset.ActiveDR);
                cmd.Parameters.AddWithValue("@WarrantyAMC", string.IsNullOrEmpty(asset.WarrantyAMC) ? DBNull.Value : asset.WarrantyAMC);
                cmd.Parameters.AddWithValue("@WarrantyExpDate", asset.WarrantyExpDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@AMCExpDate", asset.AMCExpDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PONo", string.IsNullOrEmpty(asset.PONo) ? DBNull.Value : asset.PONo);
                cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(asset.Status) ? "Active" : asset.Status);
                cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrEmpty(asset.Remarks) ? DBNull.Value : asset.Remarks);

                conn.Open();
                cmd.ExecuteNonQuery();

                TempData["SuccessMessage"] = "Asset added successfully!";
                return RedirectToAction("AssetList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
                return View(asset);
            }
        }
        #endregion

        #region Asset List / Delete / Bulk Actions
        public IActionResult AssetList()
        {
            var assets = new List<Asset>();
            try
            {
                string connString = _configuration.GetConnectionString("DefaultConnection");
                using var conn = new SqlConnection(connString);
                conn.Open();
                using var cmd = new SqlCommand("SELECT * FROM Assets", conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    assets.Add(new Asset
                    {
                        SLNo = (int)reader["SLNo"],
                        AssetID = reader["AssetID"].ToString(),
                        AMType = reader["AMType"].ToString(),
                        AMOwner = reader["AMOwner"].ToString(),
                        OwnerPRNO = reader["OwnerPRNO"].ToString(),
                        Dept = reader["Dept"].ToString(),
                        Section = reader["Section"].ToString(),
                        NTE = reader["NTE"].ToString(),
                        IPADR = reader["IPADR"].ToString(),
                        Model = reader["Model"].ToString(),
                        Processor = reader["Processor"].ToString(),
                        ProcessorBit = reader["ProcessorBit"].ToString(),
                        RAM = reader["RAM"].ToString(),
                        HardDisk = reader["HardDisk"].ToString(),
                        OS = reader["OS"].ToString(),
                        AntiVirus = reader["AntiVirus"].ToString(),
                        ActiveDR = reader["ActiveDR"].ToString(),
                        WarrantyAMC = reader["WarrantyAMC"].ToString(),
                        WarrantyExpDate = reader["WarrantyExpDate"] == DBNull.Value ? null : (DateTime?)reader["WarrantyExpDate"],
                        AMCExpDate = reader["AMCExpDate"] == DBNull.Value ? null : (DateTime?)reader["AMCExpDate"],
                        PONo = reader["PONo"].ToString(),
                        Status = reader["Status"].ToString(),
                        Remarks = reader["Remarks"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading assets: " + ex.Message;
            }

            // Departments
            var departments = assets
                .Where(a => !string.IsNullOrEmpty(a.Dept))
                .Select(a => a.Dept!)
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            // AM Types
            var amTypes = assets
                .Where(a => !string.IsNullOrEmpty(a.AMType))
                .Select(a => a.AMType!)
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            // Single ViewModel (ONLY ONE)
            var viewModel = new Asset
            {
                Assets = assets,
                AllDepartments = departments,
                AMTypes = amTypes
            };

            return View(viewModel);
            // Pass ViewModel to the view
            return View(viewModel);
        }
        #region Dashboard
        public IActionResult Dashboard(string dept = "")
        {
            var dashboardData = new AssetDashboardViewModel();

            try
            {
                string connString = _configuration.GetConnectionString("DefaultConnection");
                using var conn = new SqlConnection(connString);
                conn.Open();

                // --- KPI Metrics ---
                dashboardData.TotalAssets = (int)new SqlCommand("SELECT COUNT(*) FROM Assets", conn).ExecuteScalar();
                dashboardData.ActiveAssets = (int)new SqlCommand("SELECT COUNT(*) FROM Assets WHERE Status='Active'", conn).ExecuteScalar();
                dashboardData.InactiveAssets = (int)new SqlCommand("SELECT COUNT(*) FROM Assets WHERE Status='Inactive'", conn).ExecuteScalar();
                dashboardData.NearWarrantyExpiry = (int)new SqlCommand(
                    "SELECT COUNT(*) FROM Assets WHERE WarrantyExpDate IS NOT NULL AND WarrantyExpDate <= DATEADD(DAY,30,GETDATE())", conn).ExecuteScalar();
                dashboardData.NearAMCExpiry = (int)new SqlCommand(
                    "SELECT COUNT(*) FROM Assets WHERE AMCExpDate IS NOT NULL AND AMCExpDate <= DATEADD(DAY,30,GETDATE())", conn).ExecuteScalar();

                // --- Fetch Near Expiry Lists ---
                using var nearWarrantyCmd = new SqlCommand(
                    "SELECT * FROM Assets WHERE WarrantyExpDate IS NOT NULL AND WarrantyExpDate <= DATEADD(DAY,30,GETDATE())", conn);
                using var nearWarrantyReader = nearWarrantyCmd.ExecuteReader();
                while (nearWarrantyReader.Read())
                {
                    dashboardData.NearWarrantyAssets.Add(new Asset
                    {
                        SLNo = (int)nearWarrantyReader["SLNo"],
                        AssetID = nearWarrantyReader["AssetID"]?.ToString(),
                        AMOwner = nearWarrantyReader["AMOwner"]?.ToString(),
                        Dept = nearWarrantyReader["Dept"]?.ToString(),
                        Status = nearWarrantyReader["Status"]?.ToString(),
                        WarrantyExpDate = nearWarrantyReader["WarrantyExpDate"] as DateTime?,
                        AMCExpDate = nearWarrantyReader["AMCExpDate"] as DateTime?
                    });
                }
                nearWarrantyReader.Close();

                using var nearAMCCmd = new SqlCommand(
                    "SELECT * FROM Assets WHERE AMCExpDate IS NOT NULL AND AMCExpDate <= DATEADD(DAY,30,GETDATE())", conn);
                using var nearAMCReader = nearAMCCmd.ExecuteReader();
                while (nearAMCReader.Read())
                {
                    dashboardData.NearAMCAssets.Add(new Asset
                    {
                        SLNo = (int)nearAMCReader["SLNo"],
                        AssetID = nearAMCReader["AssetID"]?.ToString(),
                        AMOwner = nearAMCReader["AMOwner"]?.ToString(),
                        Dept = nearAMCReader["Dept"]?.ToString(),
                        Status = nearAMCReader["Status"]?.ToString(),
                        WarrantyExpDate = nearAMCReader["WarrantyExpDate"] as DateTime?,
                        AMCExpDate = nearAMCReader["AMCExpDate"] as DateTime?
                    });
                }
                nearAMCReader.Close();

                // --- All Departments for dropdown ---
                using var allDeptCmd = new SqlCommand("SELECT DISTINCT Dept FROM Assets WHERE Dept IS NOT NULL ORDER BY Dept", conn);
                using var allDeptReader = allDeptCmd.ExecuteReader();
                while (allDeptReader.Read())
                {
                    var deptName = allDeptReader["Dept"]?.ToString();
                    if (!string.IsNullOrEmpty(deptName))
                        dashboardData.AllDepartments.Add(deptName);
                }
                allDeptReader.Close();

                // --- Department counts (filtered) ---
                string deptFilter = string.IsNullOrEmpty(dept) ? "" : "WHERE Dept=@Dept";
                using var deptCmd = new SqlCommand($"SELECT Dept, COUNT(*) AS Count FROM Assets {deptFilter} GROUP BY Dept", conn);
                if (!string.IsNullOrEmpty(dept))
                    deptCmd.Parameters.AddWithValue("@Dept", dept);
                using var deptReader = deptCmd.ExecuteReader();
                while (deptReader.Read())
                {
                    var key = deptReader["Dept"]?.ToString() ?? "";
                    var val = deptReader["Count"] != DBNull.Value ? (int)deptReader["Count"] : 0;
                    if (!string.IsNullOrEmpty(key))
                        dashboardData.DepartmentStats[key] = val;
                }
                deptReader.Close();

                // --- Asset type counts (filtered) ---
                using var typeCmd = new SqlCommand($"SELECT AMType, COUNT(*) AS Count FROM Assets {deptFilter} GROUP BY AMType", conn);
                if (!string.IsNullOrEmpty(dept))
                    typeCmd.Parameters.AddWithValue("@Dept", dept);
                using var typeReader = typeCmd.ExecuteReader();
                while (typeReader.Read())
                {
                    var key = typeReader["AMType"]?.ToString() ?? "";
                    var val = typeReader["Count"] != DBNull.Value ? (int)typeReader["Count"] : 0;
                    if (!string.IsNullOrEmpty(key))
                        dashboardData.AssetTypeStats[key] = val;
                }
                typeReader.Close();

                // --- Full datasets for JS filtering ---
                using var deptFullCmd = new SqlCommand("SELECT Dept, COUNT(*) AS Count FROM Assets GROUP BY Dept", conn);
                using var deptFullReader = deptFullCmd.ExecuteReader();
                while (deptFullReader.Read())
                {
                    var key = deptFullReader["Dept"]?.ToString() ?? "";
                    var val = deptFullReader["Count"] != DBNull.Value ? (int)deptFullReader["Count"] : 0;
                    if (!string.IsNullOrEmpty(key))
                        dashboardData.DepartmentStatsFull[key] = val;
                }
                deptFullReader.Close();

                // Full asset type counts per department
                foreach (var d in dashboardData.AllDepartments)
                {
                    var typeDict = new Dictionary<string, int>();
                    using var typeFullCmd = new SqlCommand("SELECT AMType, COUNT(*) AS Count FROM Assets WHERE Dept=@Dept GROUP BY AMType", conn);
                    typeFullCmd.Parameters.AddWithValue("@Dept", d);
                    using var typeFullReader = typeFullCmd.ExecuteReader();
                    while (typeFullReader.Read())
                    {
                        var key = typeFullReader["AMType"]?.ToString() ?? "";
                        var val = typeFullReader["Count"] != DBNull.Value ? (int)typeFullReader["Count"] : 0;
                        if (!string.IsNullOrEmpty(key))
                            typeDict[key] = val;
                    }
                    typeFullReader.Close();
                    dashboardData.AssetTypeStatsFull[d] = typeDict;
                }

                // --- Expiry Timeline per department ---
                using var timelineFullCmd = new SqlCommand(@"
                    SELECT Dept, FORMAT(WarrantyExpDate,'MMM') AS Month, COUNT(*) AS Count
                    FROM Assets
                    WHERE WarrantyExpDate IS NOT NULL AND WarrantyExpDate >= GETDATE()
                    GROUP BY Dept, FORMAT(WarrantyExpDate,'MMM')
                    ORDER BY MIN(WarrantyExpDate)", conn);
                using var timelineFullReader = timelineFullCmd.ExecuteReader();
                while (timelineFullReader.Read())
                {
                    var deptName = timelineFullReader["Dept"]?.ToString() ?? "";
                    var month = timelineFullReader["Month"]?.ToString() ?? "";
                    var val = timelineFullReader["Count"] != DBNull.Value ? (int)timelineFullReader["Count"] : 0;

                    if (!string.IsNullOrEmpty(deptName))
                    {
                        if (!dashboardData.ExpiryTimelineDeptWise.ContainsKey(deptName))
                            dashboardData.ExpiryTimelineDeptWise[deptName] = new Dictionary<string, int>();

                        dashboardData.ExpiryTimelineDeptWise[deptName][month] = val;
                    }
                }
                timelineFullReader.Close();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading dashboard: " + ex.Message;
            }

            return View(dashboardData);
        }
        #endregion

        #region#region Upload Assets with Preview

        [HttpGet]
        public IActionResult UploadAssets() => View();

        [HttpPost]
        public IActionResult UploadAssets(IFormFile excelFile)
        {
            if (excelFile == null || excelFile.Length == 0)
            {
                TempData["ErrorMessage"] = "Please select a valid Excel file.";
                return View();
            }

            if (Path.GetExtension(excelFile.FileName)?.ToLower() != ".xlsx")
            {
                TempData["ErrorMessage"] = "Only Excel (.xlsx) files are supported.";
                return View();
            }

            var uploadedAssets = new List<Asset>();

            try
            {
                using var stream = excelFile.OpenReadStream();
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);

                for (int rowNum = 2; rowNum <= worksheet.LastRowUsed().RowNumber(); rowNum++)
                {
                    var row = worksheet.Row(rowNum);

                    string assetId = row.Cell(2).GetString().Trim();
                    if (string.IsNullOrEmpty(assetId)) continue;

                    DateTime? warrantyExp = DateTime.TryParse(row.Cell(19).GetString(), out var wDate) ? wDate : null;
                    DateTime? amcExp = DateTime.TryParse(row.Cell(20).GetString(), out var aDate) ? aDate : null;

                    uploadedAssets.Add(new Asset
                    {
                        AssetID = assetId,
                        AMType = row.Cell(3).GetString(),
                        AMOwner = row.Cell(4).GetString(),
                        OwnerPRNO = row.Cell(5).GetString(),
                        Dept = row.Cell(6).GetString(),
                        Section = row.Cell(7).GetString(),
                        NTE = row.Cell(8).GetString(),
                        IPADR = row.Cell(9).GetString(),
                        Model = row.Cell(10).GetString(),
                        Processor = row.Cell(11).GetString(),
                        ProcessorBit = row.Cell(12).GetString(),
                        RAM = row.Cell(13).GetString(),
                        HardDisk = row.Cell(14).GetString(),
                        OS = row.Cell(15).GetString(),
                        AntiVirus = row.Cell(16).GetString(),
                        ActiveDR = row.Cell(17).GetString(),
                        WarrantyAMC = row.Cell(18).GetString(),
                        WarrantyExpDate = warrantyExp,
                        AMCExpDate = amcExp,
                        PONo = row.Cell(21).GetString(),
                        Status = string.IsNullOrEmpty(row.Cell(22).GetString()) ? "Active" : row.Cell(22).GetString(),
                        Remarks = row.Cell(23).GetString()
                    });
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error reading Excel file: " + ex.Message;
                return View();
            }

            return View("PreviewUploadedAssets", uploadedAssets);
        }

        [HttpPost]
        public IActionResult SaveUploadedAssets([FromForm] List<Asset> assets)
        {
            if (assets == null || assets.Count == 0)
            {
                TempData["ErrorMessage"] = "No assets to save.";
                return RedirectToAction("UploadAssets");
            }

            string connString = _configuration.GetConnectionString("DefaultConnection");

            using var conn = new SqlConnection(connString);
            conn.Open();

            foreach (var asset in assets)
            {
                if (string.IsNullOrWhiteSpace(asset.AssetID)) continue;

                var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Assets WHERE AssetID=@AssetID", conn);
                checkCmd.Parameters.AddWithValue("@AssetID", asset.AssetID);

                if ((int)checkCmd.ExecuteScalar() > 0) continue;

                var insertCmd = new SqlCommand(@"
        INSERT INTO Assets
        (AssetID, AMType, AMOwner, OwnerPRNO, Dept, Section, NTE, IPADR, Model, Processor, ProcessorBit, RAM, HardDisk, OS, AntiVirus, ActiveDR, WarrantyAMC, WarrantyExpDate, AMCExpDate, PONo, Status, Remarks)
        VALUES
        (@AssetID, @AMType, @AMOwner, @OwnerPRNO, @Dept, @Section, @NTE, @IPADR, @Model, @Processor, @ProcessorBit, @RAM, @HardDisk, @OS, @AntiVirus, @ActiveDR, @WarrantyAMC, @WarrantyExpDate, @AMCExpDate, @PONo, @Status, @Remarks)", conn);

                insertCmd.Parameters.AddWithValue("@AssetID", asset.AssetID ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@AMType", asset.AMType ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@AMOwner", asset.AMOwner ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@OwnerPRNO", asset.OwnerPRNO ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@Dept", asset.Dept ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@Section", asset.Section ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@NTE", asset.NTE ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@IPADR", asset.IPADR ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@Model", asset.Model ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@Processor", asset.Processor ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@ProcessorBit", asset.ProcessorBit ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@RAM", asset.RAM ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@HardDisk", asset.HardDisk ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@OS", asset.OS ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@AntiVirus", asset.AntiVirus ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@ActiveDR", asset.ActiveDR ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@WarrantyAMC", asset.WarrantyAMC ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@WarrantyExpDate", asset.WarrantyExpDate ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@AMCExpDate", asset.AMCExpDate ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@PONo", asset.PONo ?? (object)DBNull.Value);
                insertCmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(asset.Status) ? "Active" : asset.Status);
                insertCmd.Parameters.AddWithValue("@Remarks", asset.Remarks ?? (object)DBNull.Value);

                insertCmd.ExecuteNonQuery();
            }

            TempData["SuccessMessage"] = "Assets saved successfully!";
            return RedirectToAction("AssetList");
        }

        #endregion

        // Single row update via modal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateAsset(Asset asset)
        {
            if (asset == null || asset.SLNo <= 0)
            {
                TempData["ErrorMessage"] = "Invalid asset data.";
                return RedirectToAction("AssetList");
            }

            try
            {
                string connString = _configuration.GetConnectionString("DefaultConnection");

                using (SqlConnection conn = new SqlConnection(connString))
                using (SqlCommand cmd = new SqlCommand(@"
            UPDATE Assets
            SET 
                Dept = @Dept,
                AMOwner = @AMOwner,
                Status = @Status,
                Remarks = @Remarks
            WHERE SLNo = @SLNo", conn))
                {
                    cmd.Parameters.Add("@Dept", SqlDbType.NVarChar).Value = (object?)asset.Dept ?? DBNull.Value;
                    cmd.Parameters.Add("@AMOwner", SqlDbType.NVarChar).Value = (object?)asset.AMOwner ?? DBNull.Value;
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar).Value = (object?)asset.Status ?? DBNull.Value;
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar).Value = (object?)asset.Remarks ?? DBNull.Value;
                    cmd.Parameters.Add("@SLNo", SqlDbType.Int).Value = asset.SLNo;

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    TempData["SuccessMessage"] = rows > 0
                        ? "Asset updated successfully!"
                        : "No changes made or asset not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating asset: " + ex.Message;
            }

            return RedirectToAction("AssetList");
        }

        // Single row delete
        [HttpPost]
        public IActionResult DeleteAsset(int SLNo)
        {
            if (SLNo <= 0)
            {
                TempData["ErrorMessage"] = "Invalid asset selected.";
                return RedirectToAction("AssetList");
            }

            string connString = _configuration.GetConnectionString("DefaultConnection");
            using var conn = new SqlConnection(connString);
            conn.Open();

            using var cmd = new SqlCommand("DELETE FROM Assets WHERE SLNo=@SLNo", conn);
            cmd.Parameters.AddWithValue("@SLNo", SLNo);
            cmd.ExecuteNonQuery();

            TempData["SuccessMessage"] = "Asset deleted successfully!";
            return RedirectToAction("AssetList");
        }

        // Bulk delete
        [HttpPost]
        public IActionResult BulkDelete(int[] selectedSLNos)  
        {
            if (selectedSLNos == null || selectedSLNos.Length == 0)
            {
                TempData["ErrorMessage"] = "No assets selected for deletion.";
                return RedirectToAction("AssetList");
            }

            string connString = _configuration.GetConnectionString("DefaultConnection");
            using var conn = new SqlConnection(connString);
            conn.Open();

            foreach (var slNo in selectedSLNos)
            {
                using var cmd = new SqlCommand("DELETE FROM Assets WHERE SLNo=@SLNo", conn);
                cmd.Parameters.AddWithValue("@SLNo", slNo);
                cmd.ExecuteNonQuery();
            }

            TempData["SuccessMessage"] = $"{selectedSLNos.Length} assets deleted successfully!";
            return RedirectToAction("AssetList");
        }
    }
}
#endregion

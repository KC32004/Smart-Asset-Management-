using System;
using System.Collections.Generic;

namespace SmartAssetMangment.Models
{
    public class AssetDashboardViewModel
    {
        // KPI metrics
        public int TotalAssets { get; set; }
        public int ActiveAssets { get; set; }
        public int InactiveAssets { get; set; }
        public int NearWarrantyExpiry { get; set; }
        public int NearAMCExpiry { get; set; }

        // Department counts
        public Dictionary<string, int> DepartmentStats { get; set; } = new Dictionary<string, int>();

        // Asset Type counts (for filtered department)
        public Dictionary<string, int> AssetTypeStats { get; set; } = new Dictionary<string, int>();

        // Expiry timeline
        public Dictionary<string, int> ExpiryTimeline { get; set; } = new Dictionary<string, int>();

        // Full datasets for client-side filtering
        public Dictionary<string, int> DepartmentStatsFull { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, Dictionary<string, int>> AssetTypeStatsFull { get; set; } = new Dictionary<string, Dictionary<string, int>>();
        public Dictionary<string, int> ExpiryTimelineFull { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, Dictionary<string, int>> ExpiryTimelineDeptWise { get; set; } = new Dictionary<string, Dictionary<string, int>>();

        // Dropdown
        public List<string> AllDepartments { get; set; } = new List<string>();
        public List<string> AvailableYears { get; set; } = new List<string>();
        public List<Asset> NearWarrantyAssets { get; set; } = new();
        public List<Asset> NearAMCAssets { get; set; } = new();
        public List<Asset> AllAssets { get; set; }

    }
}
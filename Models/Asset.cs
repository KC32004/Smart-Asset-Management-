using System;

namespace SmartAssetMangment.Models
{
    public class Asset
    {
        public int SLNo { get; set; }
        public string AssetID { get; set; } = null!;
        public string? AMType { get; set; }
        public string? AMOwner { get; set; }
        public string? OwnerPRNO { get; set; }
        public string? Dept { get; set; }
        public string? Section { get; set; }
        public string? NTE { get; set; }
        public string? IPADR { get; set; }
        public string? Model { get; set; }
        public string? Processor { get; set; }
        public string? ProcessorBit { get; set; }
        public string? RAM { get; set; }
        public string? HardDisk { get; set; }
        public string? OS { get; set; }
        public string? AntiVirus { get; set; }
        public string? ActiveDR { get; set; }
        public string? WarrantyAMC { get; set; }
        public DateTime? WarrantyExpDate { get; set; }
        public DateTime? AMCExpDate { get; set; }
        public string? PONo { get; set; }
        public string? Status { get; set; }
        public string? Remarks { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
        public List<Asset> Assets { get; set; } = new();
        public List<string> AMTypes { get; set; } = new();
        public List<string> AllDepartments { get; set; } = new();

    }
}
namespace FINTECH_PROJECT.Core.Bases
{
    public abstract class ModelBase
    {
        public string? US_ID { get; set; }
        public string? TR_US { get; set; }
        public string? PC_NAME { get; set; } = "";
        public string? IP_ADDRESS { get; set; } = "";
        public string? MAC_ADDRESS { get; set; } = "";
        public string? APP_TYPE { get; set; }
        public string? PMS_CODE { get; set; }
        public string? RPT_ID { get; set; }
        public string RPT_TYPE { get; set; } = "pdf";
        public string? LTR_STS { get; set; }
        public string? FILTER { get; set; }
        public string? TR_DVAL { get; set; }
        public int? ROW { get; set; }
        public int? ROW_NUM { get; set; }
        public decimal CMI_ID { get; set; }
        public string? CMI_CODE { get; set; }
        public decimal? BR_ID { get; set; }
        public string? BR_CODE { get; set; }
        public string? CCY { get; set; }
        public DateTime? FRDT { get; set; }
        public DateTime? TODT { get; set; }
    }
}
namespace CaderAPI.Models
{
    public class Grampanchayat
    {
        public int GPID { get; set; }
        public int BlockID { get; set; }
        public int DistID { get; set; }
        public string GPName { get; set; } = string.Empty;
    }
}

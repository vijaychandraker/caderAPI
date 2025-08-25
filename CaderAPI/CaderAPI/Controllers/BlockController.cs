using CaderAPI.Data;
using CaderAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;

namespace MasterHierarchyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlockController : ControllerBase
    {
        private readonly DbHelper _db;

        public BlockController(DbHelper db) => _db = db;

        [HttpGet]
        public IActionResult GetAll()
        {
            string query = "SELECT BlockID, DistID, BlockName FROM mst_Block";
            DataTable dt = _db.ExecuteQuery(query);

            if (dt.Rows.Count == 0)
                return NotFound(new { message = "No blocks found" });

            var list = dt.AsEnumerable().Select(r => new Block
            {
                BlockID = r.Field<int>("BlockID"),
                DistID = r.Field<int>("DistID"),
                BlockName = r.Field<string>("BlockName")
            }).ToList();

            return Ok(list);
        }

        [HttpGet("by-district/{distId}")]
        public IActionResult GetByDistrict(int distId)
        {
            string query = "SELECT BlockID, DistID, BlockName FROM mst_Block WHERE DistID = @DistID";
            var param = new List<SqlParameter> { new("@DistID", distId) };

            DataTable dt = _db.ExecuteQuery(query, param);

            if (dt.Rows.Count == 0)
                return NotFound(new { message = $"No blocks found for DistrictID {distId}" });

            var list = dt.AsEnumerable().Select(r => new Block
            {
                BlockID = r.Field<int>("BlockID"),
                DistID = r.Field<int>("DistID"),
                BlockName = r.Field<string>("BlockName")
            }).ToList();

            return Ok(list);
        }

        [HttpPost]
        public IActionResult Create(Block block)
        {
            string query = "INSERT INTO mst_Block (DistID, BlockName) VALUES (@DistID, @BlockName)";
            var param = new List<SqlParameter>
            {
                new("@DistID", block.DistID),
                new("@BlockName", block.BlockName)
            };

            _db.ExecuteNonQuery(query, param);
            return Ok(new { message = "Block created" });
        }
    }
}

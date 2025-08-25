using CaderAPI.Data;
using CaderAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;

namespace MasterHierarchyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DistrictController : ControllerBase
    {
        private readonly DbHelper _db;

        public DistrictController(DbHelper db) => _db = db;

        [HttpGet]
        public IActionResult GetAll()
        {
            string query = "SELECT DistID, DistrictName FROM mst_Dist";
            DataTable dt = _db.ExecuteQuery(query);

            var list = dt.AsEnumerable().Select(r => new District
            {
                DistID = r.Field<int>("DistID"),
                DistrictName = r.Field<string>("DistrictName")
            }).ToList();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            string query = "SELECT DistID, DistrictName FROM mst_Dist WHERE DistID = @DistID";
            var param = new List<SqlParameter> { new("@DistID", id) };
            DataTable dt = _db.ExecuteQuery(query, param);

            if (dt.Rows.Count == 0)
                return NotFound(new { message = "District not found" });

            var district = new District
            {
                DistID = (int)dt.Rows[0]["DistID"],
                DistrictName = dt.Rows[0]["DistrictName"].ToString()!
            };

            return Ok(district);
        }

        [HttpPost]
        public IActionResult Create(District district)
        {
            string query = "INSERT INTO mst_Dist (DistrictName) VALUES (@DistrictName)";
            var param = new List<SqlParameter> { new("@DistrictName", district.DistrictName) };

            _db.ExecuteNonQuery(query, param);
            return Ok(new { message = "District created" });
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using CaderAPI.Data;
using CaderAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CaderAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRecordController : ControllerBase
    {
        private readonly DbHelper _db;

        public UserRecordController(DbHelper db)
        {
            _db = db;
        }

        // ✅ GET ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            string query = "SELECT * FROM UserRecord";
            DataTable dt = _db.ExecuteQuery(query);

            if (dt.Rows.Count == 0)
                return NotFound(new { message = "No records found" });

            return Ok(dt);
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            string query = "SELECT * FROM UserRecord WHERE EntryID=@id";
            var parameters = new List<SqlParameter> { new("@id", id) };

            DataTable dt = _db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count == 0)
                return NotFound(new { message = "Record not found" });

            return Ok(dt);
        }

        // ✅ INSERT
        [HttpPost]
        public IActionResult Insert([FromBody] UserRecord user)
        {
            string query = @"INSERT INTO UserRecord 
                (DistID, BlockID, GPID, VillageID, SHGID, MemberID, MobileNo, 
                 Q1, Q2, Q3, Q4, Q5, Q6, Q7, Q8, Q9, Q10, Q11, Q12, Q13, Q14, Q15) 
                VALUES 
                (@DistID, @BlockID, @GPID, @VillageID, @SHGID, @MemberID, @MobileNo,
                 @Q1, @Q2, @Q3, @Q4, @Q5, @Q6, @Q7, @Q8, @Q9, @Q10, @Q11, @Q12, @Q13, @Q14, @Q15);
                SELECT SCOPE_IDENTITY();";

            var parameters = BuildParameters(user);
            object? id = _db.ExecuteScalar(query, parameters);

            return Ok(new { message = "Inserted successfully", EntryID = id });
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UserRecord user)
        {
            string query = @"UPDATE UserRecord SET 
                DistID=@DistID, BlockID=@BlockID, GPID=@GPID, VillageID=@VillageID, 
                SHGID=@SHGID, MemberID=@MemberID, MobileNo=@MobileNo,
                Q1=@Q1, Q2=@Q2, Q3=@Q3, Q4=@Q4, Q5=@Q5, Q6=@Q6, Q7=@Q7, Q8=@Q8, 
                Q9=@Q9, Q10=@Q10, Q11=@Q11, Q12=@Q12, Q13=@Q13, Q14=@Q14, Q15=@Q15
                WHERE EntryID=@EntryID";

            var parameters = BuildParameters(user);
            parameters.Add(new SqlParameter("@EntryID", id));

            int rows = _db.ExecuteNonQuery(query, parameters);

            if (rows == 0)
                return NotFound(new { message = "Record not found" });

            return Ok(new { message = "Updated successfully" });
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            string query = "DELETE FROM UserRecord WHERE EntryID=@id";
            var parameters = new List<SqlParameter> { new("@id", id) };

            int rows = _db.ExecuteNonQuery(query, parameters);

            if (rows == 0)
                return NotFound(new { message = "Record not found" });

            return Ok(new { message = "Deleted successfully" });
        }

        // ✅ Helper Method
        private List<SqlParameter> BuildParameters(UserRecord user)
        {
            return new List<SqlParameter>
            {
                new("@DistID", user.DistID),
                new("@BlockID", user.BlockID),
                new("@GPID", user.GPID),
                new("@VillageID", user.VillageID),
                new("@SHGID", user.SHGID),
                new("@MemberID", user.MemberID),
                new("@MobileNo", user.MobileNo ?? (object)DBNull.Value),

                new("@Q1", user.Q1 ?? (object)DBNull.Value),
                new("@Q2", user.Q2 ?? (object)DBNull.Value),
                new("@Q3", user.Q3 ?? (object)DBNull.Value),
                new("@Q4", user.Q4 ?? (object)DBNull.Value),
                new("@Q5", user.Q5 ?? (object)DBNull.Value),
                new("@Q6", user.Q6 ?? (object)DBNull.Value),
                new("@Q7", user.Q7 ?? (object)DBNull.Value),
                new("@Q8", user.Q8 ?? (object)DBNull.Value),
                new("@Q9", user.Q9 ?? (object)DBNull.Value),
                new("@Q10", user.Q10 ?? (object)DBNull.Value),
                new("@Q11", user.Q11 ?? (object)DBNull.Value),
                new("@Q12", user.Q12 ?? (object)DBNull.Value),
                new("@Q13", user.Q13 ?? (object)DBNull.Value),
                new("@Q14", user.Q14 ?? (object)DBNull.Value),
                new("@Q15", user.Q15 ?? (object)DBNull.Value)
            };
        }
    }
}

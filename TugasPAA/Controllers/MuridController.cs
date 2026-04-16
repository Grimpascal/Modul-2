using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Collections.Generic;
using TugasPAA.Helpers;
using TugasPAA.Models;

namespace TugasPAA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MuridController : Controller
    {
        private readonly IConfiguration _config;

        public MuridController(IConfiguration config)
        {
            _config = config;
        }

        private sqlDBHelper GetDB()
        {
            string conn = _config.GetConnectionString("WebApiDatabase");
            return new sqlDBHelper(conn);
        }

        [HttpPost] //ini create
        public IActionResult buatMurid(Murid murid)
        {
            var db = GetDB();
            var cmd = db.getNpgsqlCommand("INSERT INTO murid (nama, umur, email) VALUES (@nama,@umur,@email)");
            cmd.Parameters.AddWithValue("@nama", murid.nama);
            cmd.Parameters.AddWithValue("@umur", murid.umur);
            cmd.Parameters.AddWithValue("@email", murid.email);

            cmd.ExecuteNonQuery();
            db.closeConnection();

            return Ok("Data ditambahkan");
        }

        [HttpGet] //ini read
        public IActionResult BacaMurid()
        {
            var db = GetDB();

            var cmd = db.getNpgsqlCommand("SELECT * FROM murid");
            var reader = cmd.ExecuteReader();

            var list = new List<Murid>();

            while (reader.Read())
            {
                list.Add(new Murid
                {
                    id_murid = reader.GetInt32(0),
                    nama = reader.GetString(1),
                    umur = reader.GetInt32(2),
                    email = reader.GetString(3)
                });
            }
            db.closeConnection();
            return Ok(list);
        }

        [HttpPut("{id}")] //ini update
        public IActionResult Update(int id, Murid m)
        {
            var db = GetDB();

            var cmd = db.getNpgsqlCommand(
                "UPDATE murid SET nama=@nama, umur=@umur, email=@email WHERE id_murid=@id");

            cmd.Parameters.AddWithValue("@nama", m.nama);
            cmd.Parameters.AddWithValue("@umur", m.umur);
            cmd.Parameters.AddWithValue("@email", m.email);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            db.closeConnection();

            return Ok("Data diupdate");
        }

        [HttpDelete("{id}")] // ini delete
        public IActionResult Delete(int id)
        {
            var db = GetDB();

            var cmd = db.getNpgsqlCommand(
                "DELETE FROM murid WHERE id_murid=@id");

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            db.closeConnection();

            return Ok("Data dihapus");
        }
    }
}

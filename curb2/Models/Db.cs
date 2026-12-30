using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Curb.Models
{
    public static class Db
    {
        public static string ConnStr =>
            ConfigurationManager.ConnectionStrings["CurbDB"].ConnectionString;

        public static SqlConnection GetConnection() => new SqlConnection(ConnStr);

        // Disconnected model: SqlDataAdapter fills a DataTable
        public static DataTable GetTable(string sql, params SqlParameter[] ps)
        {
            using (var con = GetConnection())
            using (var da = new SqlDataAdapter(sql, con))
            {
                da.SelectCommand.Parameters.AddRange(ps);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Connected model: Insert / Update / Delete
        public static int Execute(string sql, params SqlParameter[] ps)
        {
            using (var con = GetConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // STEP 3: SqlDataReader (connected) - read all active spaces with features + rating
        public static List<Spot> GetSpots()
        {
            var list = new List<Spot>();

            using (var con = GetConnection())
            {
                con.Open();

                // 1) Spaces with average rating and review count
                string sql =
                    "SELECT s.SpaceId, s.Title, s.Area, s.City, s.PricePerHour, s.OpenHours, " +
                    "       s.DistanceKm, s.IsOpen, s.ImageUrl, " +
                    "       ISNULL((SELECT AVG(CAST(r.Rating AS FLOAT)) FROM Reviews r WHERE r.SpaceId = s.SpaceId), 0) AS AvgRating, " +
                    "       (SELECT COUNT(*) FROM Reviews r WHERE r.SpaceId = s.SpaceId) AS RatingCount " +
                    "FROM Spaces s " +
                    "WHERE s.Status = 'Active'";

                using (var cmd = new SqlCommand(sql, con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Spot
                        {
                            Id = (int)dr["SpaceId"],
                            Title = dr["Title"].ToString(),
                            Area = dr["Area"].ToString(),
                            City = dr["City"].ToString(),
                            PricePerHour = (decimal)dr["PricePerHour"],
                            Hours = dr["OpenHours"].ToString(),
                            DistanceKm = Convert.ToDouble(dr["DistanceKm"]),
                            IsOpen = (bool)dr["IsOpen"],
                            ImageUrl = dr["ImageUrl"].ToString(),
                            Rating = Math.Round(Convert.ToDouble(dr["AvgRating"]), 1),
                            RatingCount = (int)dr["RatingCount"]
                        });
                    }
                }

                // 2) Features (tags) for each space
                using (var cmd = new SqlCommand(
                    "SELECT sf.SpaceId, f.FeatureName FROM SpaceFeatures sf " +
                    "JOIN Features f ON f.FeatureId = sf.FeatureId", con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        int id = (int)dr["SpaceId"];
                        var spot = list.Find(x => x.Id == id);
                        if (spot != null) spot.Tags.Add(dr["FeatureName"].ToString());
                    }
                }
            }
            return list;
        }
    }
}
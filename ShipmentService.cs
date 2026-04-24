using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ShipmentSendConsole.Models;
using System.Data;
using System.Text;

namespace ShipmentSendConsole
{
    public class ShipmentService
    {
        private readonly IConfiguration _config;
        private readonly string _logPath;
        private readonly string _conn;
        private readonly string _clientCode;

        public ShipmentService(IConfiguration config)
        {
            _config = config;

            _logPath = _config["AppSettings:LogPath"] ?? "D:\\Logs\\"; // default fallback

            _conn = _config.GetConnectionString("TRANSERPDB") ?? throw new Exception("Connection string TRANSERPDB missing");

            _clientCode = _config["AppSettings:ClientCode"] ?? "ETRANS";
        }

        public async Task RunSendShipmentAsync()
        {
            try
            {
                WriteLog("Shipment Job Started");

                await SendShipment();

                WriteLog("Shipment Job Completed");
            }
            catch (Exception ex)
            {
                WriteLog("Run Error: " + ex.Message);
            }
        }

        private async Task SendShipment()
        {
            var ds = GetShipmentData(_clientCode);

            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
            {
                WriteLog("No API config found");
                return;
            }

            string url = ds.Tables[0].Rows[0]["URL"]?.ToString()?.Trim() ?? "";
            string username = ds.Tables[0].Rows[0]["Username"]?.ToString()?.Trim() ?? "";
            string password = ds.Tables[0].Rows[0]["Password"]?.ToString()?.Trim() ?? "";

            using (HttpClient client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromMinutes(5);

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.TryAddWithoutValidation("username", username);
                client.DefaultRequestHeaders.TryAddWithoutValidation("password", password);

                foreach (DataRow dr in ds.Tables[1].Rows)
                {
                    var shipment = MapShipment(dr);
                    string json = JsonConvert.SerializeObject(shipment);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);
                    string result = await response.Content.ReadAsStringAsync();

                    WriteLog($"Status: {response.StatusCode}");
                    WriteLog(result);

                    SaveShipmentSuccess(Convert.ToInt32(dr["SHIPMENTID"]), result, response.IsSuccessStatusCode);
                }
            }
        }

        private void SaveShipmentSuccess(int tripId, string response, bool isSuccess)
        {
            using (SqlConnection con = new SqlConnection(_conn))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO ShipmentSendCompleted_API (TripId, Response, IsSuccess) VALUES (@TripId, @Response, @IsSuccess)", con))
            {
                cmd.Parameters.AddWithValue("@TripId", tripId);
                cmd.Parameters.AddWithValue("@Response", response);
                cmd.Parameters.AddWithValue("@IsSuccess", isSuccess);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private DataSet GetShipmentData(string clientCode)
        {
            using (SqlConnection con = new SqlConnection(_conn))
            using (SqlCommand cmd = new SqlCommand("sp_GetShipmentDetails_API", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ClientCode", clientCode);

                DataSet ds = new DataSet();

                con.Open();
                da.Fill(ds);

                return ds;
            }
        }

        private void WriteLog(string msg)
        {
            Directory.CreateDirectory(_logPath);

            File.AppendAllText(
                Path.Combine(_logPath, "shipment.log"),
                DateTime.Now + " | " + msg + Environment.NewLine
            );
        }

        private ShipmentRequest MapShipment(DataRow dr)
        {
            return new ShipmentRequest
            {
                SHIPMENTID = dr["SHIPMENTID"]?.ToString() ?? "",
                VEHICLE = dr["VEHICLE"].ToString() ?? "",
                TRANS = dr["TRANS"].ToString() ?? "",

                DEPTDT = dr["DEPTDT"] != DBNull.Value ? Convert.ToDateTime(dr["DEPTDT"]).ToString("yyyy-MM-dd HH:mm:ss"): "",

                ETADT = dr["ETADT"] != DBNull.Value ? Convert.ToDateTime(dr["ETADT"]).ToString("yyyy-MM-dd HH:mm:ss"): "",

                CNR = new CNR
                {
                    label = dr["CNR"].ToString() ?? "",
                    value = ""
                },

                ORGN = dr["ORGN"].ToString() ?? "",
                DEST = dr["DEST"].ToString() ?? "",
                CNE = dr["CNE"].ToString() ?? "",
                LRNO = dr["LRNO"].ToString() ?? "",
                INVOICENO = dr["INVOICENO"].ToString() ?? "",
                DRVNAME = dr["DRVNAME"].ToString() ?? "",
                DRVNO = dr["DRVNO"].ToString() ?? "",
                INVQTY = dr["INVQTY"].ToString() ?? "",
                CNEPIN = dr["CNEPIN"].ToString() ?? "" ,
                WAYBILLNO = dr["WAYBILLNO"].ToString() ?? "",
                WAYBILLVALIDITY = dr["WAYBILLVALIDITY"].ToString() ?? ""
            };
        }

    }


}

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRLLocationConsole
{
    public class ENTCustomer
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public bool IsLocatgionUpdated { get; set; }

        public string FormattedAddress { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
    }

    public class SqlHelper
    {
        public static List<ENTCustomer> GetCustomers(int count)
        {
            List<ENTCustomer> lstCustomers = new List<ENTCustomer>();

            try
            {
                CheckCustomerTable();

                string connectionString = ConfigurationManager.ConnectionStrings["DRLRepubicConnectAdo"].ToString();
                string strTotal = count <= 0 ? "" : string.Concat("TOP ", count);
                string queryString = "SELECT " + strTotal + " CustomerID, CustomerName, 0 AS IsLocatgionUpdated, " +
                        " 	( CASE WHEN  PhysicalAddressStateID = 0 THEN ( PhysicalAddress + ', ' + PhysicalAddressCity + ', ' + PhysicalAddressZipCode )  " +
                        " 											ELSE ( PhysicalAddress + ', ' + PhysicalAddressCity + ', ' + ISNULL(S.StateName, '') + ', ' + PhysicalAddressZipCode )  END  " +
                        " 	) AS [Address] " +
                        " , Latitude, Longitude FROM CustomerMaster C " +
                        " LEFT OUTER JOIN StateMaster S ON S.StateID = C.PhysicalAddressStateID " +
                        " WHERE ISNULL(IsLocatgionUpdated, 0) = 0 and IsDeleted=0" +
                        " ORDER BY CustomerID ";


                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(queryString, connection);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    try
                    {
                        while (reader.Read())
                        {
                            lstCustomers.Add(new ENTCustomer()
                            {
                                ID = ConvertToInt(reader["CustomerID"].ToString()),
                                Address = reader["Address"].ToString(),
                                Name = reader["CustomerName"].ToString(),
                                IsLocatgionUpdated = ConvertToBool(reader["IsLocatgionUpdated"].ToString()),
                                Latitude = reader["Latitude"].ToString(),
                                Longitude = reader["Longitude"].ToString(),
                            });
                        }
                    }
                    finally
                    {
                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(Environment.NewLine);
                Console.WriteLine(ex.Message);
            }

            return lstCustomers;
        }

        private static bool ConvertToBool(string value)
        {
            bool returnVal;
            bool.TryParse(value, out returnVal);
            return returnVal;
        }

        public static int ConvertToInt(string value)
        {
            int returnVal;
            int.TryParse(value, out returnVal);
            return returnVal;
        }

        internal static void UpdateCustomer(ENTCustomer item)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["DRLRepubicConnectAdo"].ToString();
                using (var con = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(string.Format("UPDATE CustomerMaster SET Latitude = '{0}', Longitude = '{1}', UpdatedDate = GETUTCDATE(), IsLocatgionUpdated = {2} WHERE CustomerID = {3}"
                    , item.Latitude, item.Longitude, item.IsLocatgionUpdated ? 1 : 0, item.ID), con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(Environment.NewLine);
                Console.WriteLine(ex.Message);
            }
        }

        internal static void CheckCustomerTable()
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["DRLRepubicConnectAdo"].ToString();
                using (var con = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand("IF NOT EXISTS(SELECT * FROM sys.columns WHERE [name] = N'IsLocatgionUpdated' AND [object_id] = OBJECT_ID(N'CustomerMaster')) " +
                        " BEGIN " +
                        " ALTER TABLE CustomerMaster ADD IsLocatgionUpdated BIT " +
                        " END ", con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(Environment.NewLine);
                Console.WriteLine(ex.Message);
            }
        }
    }
}

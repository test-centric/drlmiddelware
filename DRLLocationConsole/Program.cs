using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DRLLocationConsole
{
    public class ENTResponse
    {
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string FormattedAddress { get; set; }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            

            Console.WriteLine("\n\nPlease enter the customer count or number for update and press enter \n\n(enter 0 for all customers)....");
            string count = Console.ReadLine();

            List<ENTCustomer> customers = SqlHelper.GetCustomers(SqlHelper.ConvertToInt(count));

            Console.WriteLine("Total '{0}' customers are found from database.", customers.Count);

            if (customers != null && customers.Count > 0)
            {
                int same = 0;
                int reset = 0;
                int notfound = 0;
                
                foreach (var item in customers)
                {
                    double? latitude = null;
                    double? longitude = null;

                    if (item.Address.Trim() != ", ,")
                    {
                        AddressUtils.GetGeocode(item.Address, out latitude, out longitude);
                    }

                    if (latitude.HasValue && longitude.HasValue)
                    {
                        if (item.Latitude != latitude.ToString() || item.Longitude != longitude.ToString())
                        {
                            item.Latitude = latitude.ToString();
                            item.Longitude = longitude.ToString();
                            item.IsLocatgionUpdated = true;
                            SqlHelper.UpdateCustomer(item);
                            Console.WriteLine("\n {0}: has been reset.", item.Name);
                            reset++;
                        }
                        else
                        {
                            same++;
                            Console.WriteLine("\n {0}: have same lat and log.", item.Name);
                        }
                    }
                    else
                    {
                        item.Latitude = null;
                        item.Longitude = null;
                        item.IsLocatgionUpdated = true;
                        SqlHelper.UpdateCustomer(item);
                        Console.WriteLine("\n {0}: Not able to get latitude and longitude.", item.Name);
                        notfound++;
                    }

                    
                    //ENTResponse geoResponse = FindCoordinates(item.Address);
                    //if (geoResponse != null)
                    //{
                    //    item.FormattedAddress = geoResponse.FormattedAddress;
                    //    item.Latitude = geoResponse.Latitude;
                    //    item.Longitude = geoResponse.Longitude;
                    //    SqlHelper.UpdateCustomer(item);
                    //}
                }

                Console.WriteLine(string.Format("\n Updated = {0}\n Same = {1}\n Not Found = {2}\n\n\n Total = {3}", reset, same, notfound, (reset + same + notfound)));
            }
            else
            {
                Console.WriteLine("\n\n\nNo records found");
            }
            Console.WriteLine("\n\n\nProcess Completed!!!");
            Console.ReadKey();
        }
    }
}

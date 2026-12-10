using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.ResponseModel;
using DataLayer.MetaData;
using DataLayer.Model;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Web;
using Common;
using log4net;
using System.Globalization;
using Common.Extension;
using DataLayer.ResponseModel.Services;
using System.Configuration;

namespace DataLayer.Services
{
    public class OrderServices
    {
        #region Contructor
        public OrderServices()
        {
            LogFactory.Configure();
        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(OrderServices));
        #endregion

        #region "Add Order Validation"

        public OrderResponse AddOrderValidation(GetOrderMasterEntity objOrderMasterEntity)
        {
            OrderResponse objOrderResponse = new OrderResponse();

            #region "Request Validation"
            if (string.IsNullOrEmpty(objOrderMasterEntity.UserName))
            {
                objOrderResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objOrderResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;

            }

            if (string.IsNullOrEmpty(objOrderMasterEntity.PIN))
            {
                objOrderResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objOrderResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
            }
            return objOrderResponse;
            #endregion

        }

        #endregion

        #region "Order History Email Validation"

        public OrderHistoryEmailResponse AddOrderHistoryEmailValidation(GetOrderHistoryEmailEntity objOrderHistoryEmailEntity)
        {
            OrderHistoryEmailResponse objOrderHistoryEmailResponse = new OrderHistoryEmailResponse();

            #region "Request Validation"

            if (string.IsNullOrEmpty(objOrderHistoryEmailEntity.UserName))
            {
                objOrderHistoryEmailResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objOrderHistoryEmailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;

            }

            if (string.IsNullOrEmpty(objOrderHistoryEmailEntity.PIN))
            {
                objOrderHistoryEmailResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objOrderHistoryEmailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
            }
            return objOrderHistoryEmailResponse;

            #endregion

        }

        #endregion

        #region "Add Customer Distributor Validation"

        public CustomerDistributorResponse AddCustomerDistributorValidation(GetCustomerDistributorEntity objCustomerDistributorEntity)
        {
            CustomerDistributorResponse objCustomerDistributorResponse = new CustomerDistributorResponse();

            #region "Request Validation"
            if (string.IsNullOrEmpty(objCustomerDistributorEntity.UserName))
            {
                objCustomerDistributorResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objCustomerDistributorResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;

            }

            if (string.IsNullOrEmpty(objCustomerDistributorEntity.PIN))
            {
                objCustomerDistributorResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objCustomerDistributorResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
            }
            return objCustomerDistributorResponse;

            #endregion

        }

        #endregion

        #region "Add Order"
        public OrderResponse AddOrder(GetOrderMasterEntity objOrderMasterEntity)
        {
            OrderResponse objOrderResponse = new OrderResponse();
            objOrderResponse = AddOrderValidation(objOrderMasterEntity);

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();


            if (!string.IsNullOrEmpty(objOrderResponse.ErrorMsg))
                return objOrderResponse;

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objOrderMasterEntity.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objOrderMasterEntity.PIN.ToLower().Trim()));
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    dbml.Database.CommandTimeout = 180;
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower().Trim() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {

                        if (objUserMaster.IsInActive)
                        {
                            objOrderResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objOrderResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objOrderResponse;
                        }

                        List<OrderMasterEntity> lstOrders = new List<OrderMasterEntity>();
                        lstOrders = objOrderMasterEntity.lstOrders;

                        if (lstOrders != null)
                        {
                            foreach (OrderMasterEntity objOrder in lstOrders)
                            {
                                try
                                {

                                    System.Data.Entity.Core.Objects.ObjectParameter paramOrderID = new ObjectParameter("OrderId", typeof(Int64));
                                    System.Data.Entity.Core.Objects.ObjectParameter parameOutPutMessage = new ObjectParameter("OutputMessage", typeof(string));


                                    OrderMaster ObjOrderCheck = new OrderMaster();
                                    ObjOrderCheck = (from order in dbml.OrderMasters
                                                     where order.DeviceOrderID == objOrder.DeviceOrderID
                                                     select order).FirstOrDefault();

                                    if (ObjOrderCheck == null)
                                    {
                                        #region Add Order
                                        List<OrderDetailsEntity> lstOrderDetails = new List<OrderDetailsEntity>();
                                        lstOrderDetails = objOrder.OrderDetails;
                                        StringBuilder sbOrderDetails = new StringBuilder();
                                        foreach (OrderDetailsEntity objOrderDetail in lstOrderDetails)
                                        {
                                            sbOrderDetails.Append(Convert.ToString(objOrderDetail.CategoryID) + "," + Convert.ToString(objOrderDetail.BrandIStyleID) + "," +
                                                Convert.ToString(objOrderDetail.ProductID) + "," + Convert.ToString(objOrderDetail.Quantity) + "," + Convert.ToString(objOrderDetail.Price) + "," + Convert.ToString(objOrderDetail.Units) + "," + objOrderDetail.CreditRequest + "|");
                                        }

                                        DateTime? dtOrderDate = null;
                                        bool IsValid = true;

                                        try
                                        {
                                            CultureInfo us = new CultureInfo("en-US");
                                            dtOrderDate = DateTime.ParseExact(objOrder.OrderDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                        }
                                        catch (Exception ex)
                                        {
                                            IsValid = false;
                                            log.Error(string.Format("Username-{0}, Error- {1} ", objOrderMasterEntity.UserName, ex));//Kiran
                                            #region Audit Order Logs
                                            AuditOrder objAuditOrder = new AuditOrder();
                                            objAuditOrder.UserID = objUserMaster.UserID;
                                            objAuditOrder.AuditDateTime = DateTime.UtcNow;
                                            objAuditOrder.OrderID = objOrder.OrderID;
                                            objAuditOrder.ErrorMsg = $"error:-  {ex.Message} | innerException:-{ex.InnerException?.Message} ";

                                            dbml.AuditOrders.Add(objAuditOrder);
                                            dbml.SaveChanges();
                                            #endregion

                                            sbError.Append(objOrder.DeviceOrderID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidOrderDate + ",");

                                            lstError.Add(objOrder.DeviceOrderID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidOrderDate);
                                        }

                                        DateTime? dtPrebookShipDate = null;
                                        try
                                        {
                                            CultureInfo us = new CultureInfo("en-US");
                                            dtPrebookShipDate = DateTime.ParseExact(objOrder.PrebookShipDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                        }
                                        catch (Exception ex)
                                        {
                                            IsValid = false;
                                            log.Error(string.Format("Username-{0}, Error- {1}", objOrderMasterEntity.UserName, ex));//Kiran
                                            #region Audit Order Logs
                                            AuditOrder objAuditOrder = new AuditOrder();
                                            objAuditOrder.UserID = objUserMaster.UserID;
                                            objAuditOrder.AuditDateTime = DateTime.UtcNow;
                                            objAuditOrder.OrderID = objOrder.OrderID;
                                            objAuditOrder.ErrorMsg = $"error:-  {ex.Message} | innerException:-{ex.InnerException?.Message} ";

                                            dbml.AuditOrders.Add(objAuditOrder);
                                            dbml.SaveChanges();
                                            #endregion
                                            lstError.Add(objOrder.DeviceOrderID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidPreBookShipDate);
                                            sbError.Append(objOrder.DeviceOrderID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidPreBookShipDate + ",");
                                        }

                                        DateTime? dtOrderCreateDate = null;
                                        try
                                        {
                                            CultureInfo us = new CultureInfo("en-US");
                                            dtOrderCreateDate = DateTime.ParseExact(objOrder.CreateDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                        }
                                        catch (Exception ex)
                                        {
                                            IsValid = false;
                                            log.Error(string.Format("Username-{0}, Error- {1}", objOrderMasterEntity.UserName, ex));//Kiran
                                            #region Audit Order Logs
                                            AuditOrder objAuditOrder = new AuditOrder();
                                            objAuditOrder.UserID = objUserMaster.UserID;
                                            objAuditOrder.AuditDateTime = DateTime.UtcNow;
                                            objAuditOrder.OrderID = objOrder.OrderID;
                                            objAuditOrder.ErrorMsg = $"error:-  {ex.Message} | innerException:-{ex.InnerException?.Message} ";

                                            dbml.AuditOrders.Add(objAuditOrder);
                                            dbml.SaveChanges();
                                            #endregion
                                            lstError.Add(objOrder.DeviceOrderID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate);
                                            sbError.Append(objOrder.DeviceOrderID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreateDate + ",");
                                        }

                                        string strHttpCustomerSignatureFileName = string.Empty;

                                        if (objOrder.GrandTotal == null)
                                            objOrder.GrandTotal = "0.00";

                                        //if (objOrder.IsOrderEmailSent == null)
                                        //objOrder.IsOrderEmailSent = false;


                                        if (IsValid)
                                        {
                                            bool _IsVoided = false;
                                            if (objOrder.IsVoided == 1)
                                                _IsVoided = true;

                                            DateTime? ccCreateDate = null;
                                            try
                                            {
                                                if (!string.IsNullOrEmpty(objOrder.CreatedAt))
                                                {
                                                    CultureInfo us = new CultureInfo("en-US");
                                                    ccCreateDate = DateTime.ParseExact(objOrder.CreatedAt, Common.StatusErrorResponses.ResponseDateFormat, us);
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                IsValid = false;
                                                log.Error(string.Format("Username-{0}, Error- {1}", objOrderMasterEntity.UserName, ex));//Kiran
                                                #region Audit Order Logs
                                                AuditOrder objAuditOrder = new AuditOrder();
                                                objAuditOrder.UserID = objUserMaster.UserID;
                                                objAuditOrder.AuditDateTime = DateTime.UtcNow;
                                                objAuditOrder.OrderID = objOrder.OrderID;
                                                objAuditOrder.ErrorMsg = $"error:-  {ex.Message} | innerException:-{ex.InnerException?.Message} ";

                                                dbml.AuditOrders.Add(objAuditOrder);
                                                dbml.SaveChanges();
                                                #endregion
                                                lstError.Add(objOrder.DeviceOrderID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreditCardTransactionDate);
                                                sbError.Append(objOrder.DeviceOrderID + "-" + App_GlobalResources.ResMessagesEnglish.InvalidCreditCardTransactionDate + ",");
                                            }

                                            //added by AK customerdistributorid dt 01/172022
                                            dbml.AddOrder(Common.Library.GetSafeText(objOrder.CustomerComment), Common.Library.GetSafeText(objOrder.DeviceDistributorID), Common.Library.GetSafeText(objOrder.DeviceCustomerID), Common.Library.GetSafeText(objOrder.CustomerShippingCityID)
                                               , Common.Library.GetSafeText(objOrder.CustomerShippingZipCode), Common.Library.GetSafeText(strHttpCustomerSignatureFileName), Common.Library.GetSafeText(objOrder.CustomStatement), Common.Library.GetSafeText(objOrder.DeviceOrderID),
                                                Common.Library.GetSafeText(objOrder.EmailRecipients), Common.Library.GetSafeText(objOrder.OrderAddress), Common.Library.GetSafeText(objOrder.OrderCityID), Common.Library.GetSafeText(objOrder.OrderZipCode), dtPrebookShipDate,
                                                Common.Library.GetSafeText(objOrder.RepublicSalesRepository), Common.Library.GetSafeText(objOrder.RetailerLicense), Common.Library.GetSafeText(objOrder.RetailerSalesTaxCertificate),
                                                objOrder.SalesType, (int)Common.Library.ResourceType.IOSIpad, objOrder.IsOrderEmailSent, objOrder.IsOrderConfirmed, objUserMaster.UserID, objUserMaster.UserID,
                                                paramOrderID, parameOutPutMessage, Common.Library.GetSafeText(objOrder.CustomerName), Common.Library.GetSafeText(objOrder.SellerName), Common.Library.GetSafeText(objOrder.SellerRepTobaccoPermitNo), sbOrderDetails.ToString(), Common.Library.GetSafeText(objOrder.CustomerSignatureFileName),
                                                objOrder.OpenOrderstatus, Common.Library.GetSafeText(objOrder.InvoiceNumber), Common.Library.GetSafeText(objOrder.OrderNumber),
                                                objOrder.OrderStateID, objOrder.CustomerShippingStateID, Common.Library.GetSafeText(Convert.ToString(objOrder.StateTobaccoLicense)),
                                                dtOrderDate, objOrder.CustomerParentID, Convert.ToDecimal(objOrder.GrandTotal), dtOrderCreateDate, objOrder.PurchaseOrderNumber,
                                                objOrder.PrintName, _IsVoided, objOrder.TransactionId, objOrder.TransactionStatus, objOrder.TenderID, objOrder.AuthResultCode,
                                                objOrder.ReceiptNumber, ccCreateDate, objOrder.CardBrand, objOrder.CCLastFourDigit, objOrder.ShippingCompany, objOrder.TrackingNumber,
                                                objOrder.TrackingURL, objOrder.RetailDistributorNumber);

                                            if (parameOutPutMessage.Value.ToString().ToLower().Contains("success"))
                                            {
                                                //Add Order Details

                                                lstSuccess.Add(objOrder.DeviceOrderID);
                                                sbSuccess.Append(objOrder.DeviceOrderID + ",");
                                                //#region "Send Mail"
                                                //string strContent = string.Empty;
                                                //try
                                                //{
                                                //    strContent = Common.Library.GetTemplate(HttpContext.Current.Server.MapPath("~/Templates/OrderEmail.htm"));
                                                //    strContent = strContent.Replace("$$CustomerName$$", Common.Library.ConvertToTitleCase(Convert.ToString(objOrder.CustomerName)));
                                                //    strContent = strContent.Replace("$$Orderid$$", paramOrderID.Value.ToString());
                                                //    StringBuilder sb = new StringBuilder();
                                                //    sb.Append("<tr>");
                                                //    sb.Append("<td style='width:33%;'><strong>Product Name</strong></td>");
                                                //    sb.Append("<td style='width:33%;'><strong>Quantity</strong></td>");
                                                //    sb.Append("<td style='width:33%;'><strong>Price</strong></td>");
                                                //    sb.Append("</tr>");
                                                //    foreach (OrderDetailsEntity objOrderDetail in lstOrderDetails)
                                                //    {
                                                //        sb.Append("<tr><td style='width:33%;'>");
                                                //        {
                                                //            ProductMaster objProductMaster = (from pro in dbml.ProductMasters
                                                //                                              where pro.ProductID == objOrderDetail.ProductID
                                                //                                              select pro).FirstOrDefault();

                                                //            if (objProductMaster != null)
                                                //                sb.Append(objProductMaster.ProductName);

                                                //            sb.Append("</td>");

                                                //            sb.Append("<td style='width:33%;'>");
                                                //            sb.Append(objOrderDetail.Quantity);
                                                //            sb.Append("</td>");


                                                //            sb.Append("<td style='width:33%;'>");
                                                //            sb.Append(objOrderDetail.Price);
                                                //            sb.Append("</td></tr>");

                                                //        }
                                                //        strContent = strContent.Replace("$$OrderDetails$$", sb.ToString());
                                                //    }
                                                //}
                                                //catch (Exception ex)
                                                //{
                                                //    log.Error(ex);
                                                //}

                                                //#endregion

                                                //if (!string.IsNullOrEmpty(Common.Library.GetSafeText(Convert.ToString(objOrder.EmailRecipients))))
                                                //{
                                                //    Common.Library.SendEmailAsync(Common.Library.GetSafeText(objOrder.EmailRecipients), "DRL - Order Details", strContent, null);

                                                //    Int64 intOrderID = Convert.ToInt64(paramOrderID.Value);
                                                //    OrderMaster objOrderMasterDB = (from order in dbml.OrderMasters
                                                //                                    where order.OrderID == intOrderID
                                                //                                    select order).FirstOrDefault();

                                                //    objOrderMasterDB.IsOrderEmailSent = true;
                                                //    dbml.SaveChanges();
                                                //}
                                            }
                                            else
                                            {
                                                log.Info(Convert.ToString(objOrder.DeviceOrderID) + "-" + Convert.ToString(parameOutPutMessage.Value));
                                                lstError.Add(objOrder.DeviceOrderID + "-" + Convert.ToString(parameOutPutMessage.Value));
                                                sbError.Append(objOrder.DeviceOrderID + "-" + Convert.ToString(parameOutPutMessage.Value) + ",");
                                            }
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        #region Edit Order
                                        bool _IsVoided = false;
                                        if (objOrder.IsVoided == 1)
                                            _IsVoided = true;

                                        dbml.EditOrder(objOrder.DeviceOrderID, objOrder.EmailRecipients, ObjOrderCheck.IsOrderEmailSent, _IsVoided, objUserMaster.UserID, paramOrderID, parameOutPutMessage);

                                        if (parameOutPutMessage.Value.ToString().ToLower().Contains("success"))
                                        {
                                            lstSuccess.Add(objOrder.DeviceOrderID);
                                            sbSuccess.Append(objOrder.DeviceOrderID + ",");
                                        }
                                        else
                                        {
                                            lstError.Add(objOrder.DeviceOrderID + " - " + App_GlobalResources.ResMessagesEnglish.OrderWithSameIDAlreadyExists);
                                            sbError.Append(objOrder.DeviceOrderID + " - " + App_GlobalResources.ResMessagesEnglish.OrderWithSameIDAlreadyExists + ",");
                                        }
                                        #endregion
                                    }
                                }
                                catch (Exception ex)
                                {
                                    log.Error(string.Format("Username-{0}, Error- {1}", objOrderMasterEntity.UserName, ex));//Kiran
                                    #region Audit Order Logs
                                    AuditOrder objAuditOrder = new AuditOrder();
                                    objAuditOrder.UserID = objUserMaster.UserID;
                                    objAuditOrder.AuditDateTime = DateTime.UtcNow;
                                    objAuditOrder.OrderID = objOrder.OrderID;
                                    objAuditOrder.ErrorMsg = $"error:-  {ex.Message} | innerException:- {ex.InnerException?.Message} ";

                                    dbml.AuditOrders.Add(objAuditOrder);
                                    dbml.SaveChanges();
                                    #endregion
                                    lstError.Add(objOrder.DeviceOrderID + "-" + ex.Message.ToString());
                                    sbError.Append(objOrder.DeviceOrderID + "-" + ex.Message.ToString() + ",");
                                }
                            }
                            objOrderResponse.lstSuccess = lstSuccess;
                            objOrderResponse.lstError = lstError;
                            objOrderResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objOrderResponse.ErrorMsg = string.Empty;

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditOrderLog(objUserMaster.UserID, lstOrders.Count, sbSuccess.ToString(), sbError.ToString());
                            #endregion

                            return objOrderResponse;
                        }
                        else
                        {
                            objOrderResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            objOrderResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.OrderDataRequired;
                            return objOrderResponse;
                        }
                    }
                    else
                    {
                        objOrderResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objOrderResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objOrderResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Format("Username-{0}, Error- {1}", objOrderMasterEntity.UserName, ex));//Kiran
                #region Audit Order Logs
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    AuditOrder objAuditOrder = new AuditOrder();
                    objAuditOrder.UserID = 0;
                    objAuditOrder.AuditDateTime = DateTime.UtcNow;
                    objAuditOrder.OrderID = 0;
                    objAuditOrder.ErrorMsg = $"username:- {objOrderMasterEntity.UserName} | error:-  {ex.Message} | innerException:- {ex.InnerException?.Message} ";
                    dbml.AuditOrders.Add(objAuditOrder);
                    dbml.SaveChanges();
                }
                #endregion

                #region Audit IPAD Sync Logs
                CommonAuditLog.AddIPADSyncAuditExceptionLog(0, "", "", ex.Message.ToString());
                #endregion

                objOrderResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objOrderResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objOrderResponse;
            }
        }

        #endregion

        #region "Update Order Update Date"

        public void UpdateSugarUpdateDate()
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                SugarUpdated objSugarUpdated = new SugarUpdated();

                objSugarUpdated = (from x in dbml.SugarUpdateds
                                   where x.ServiceName == "Orders"
                                   select x).FirstOrDefault();

                if (objSugarUpdated != null)
                {
                    objSugarUpdated.LastUpdatedDate = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                    dbml.SaveChanges();
                }
                else
                {
                    objSugarUpdated = new SugarUpdated();
                    objSugarUpdated.ServiceName = "Orders";
                    objSugarUpdated.LastUpdatedDate = Convert.ToDateTime(dbml.GetSyncDate().FirstOrDefault());
                    dbml.SugarUpdateds.Add(objSugarUpdated);
                    dbml.SaveChanges();
                }

            }
        }


        #endregion

        #region "Update Sugar Order Ids"

        public void UpdateSugarId(Int64 intOrderId, string strSugarId)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                OrderMaster obj = (from x in dbml.OrderMasters
                                   where x.OrderID == intOrderId
                                   select x).FirstOrDefault();

                obj.SugarCRMOrderID = strSugarId;
                obj.IsExported = true;
                dbml.SaveChanges();
            }
        }


        #endregion

        #region "Update Customr Product"

        public CustomerProductResponse AddCustomerProduct(CustomerProductRequest objCustomerProductRequest)
        {
            CustomerProductResponse objCustomerProductResponse = new CustomerProductResponse();


            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccesss = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            #region "Request Validation"
            if (string.IsNullOrEmpty(objCustomerProductRequest.UserName))
            {
                objCustomerProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNameRequired;
                objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;

            }

            if (string.IsNullOrEmpty(objCustomerProductRequest.PIN))
            {
                objCustomerProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.PinRequired;
                objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
            }

            if (!string.IsNullOrEmpty(Convert.ToString(objCustomerProductResponse.ErrorMsg)))
            {
                return objCustomerProductResponse;
            }

            #endregion

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objCustomerProductRequest.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objCustomerProductRequest.PIN.ToLower().Trim()));
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower().Trim() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objCustomerProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objCustomerProductResponse;
                        }

                        List<CustomerProductUpdateEntity> lstCustomerProductUpdateEntity = new List<CustomerProductUpdateEntity>();
                        lstCustomerProductUpdateEntity = objCustomerProductRequest.lstCustomerProduct;

                        if (lstCustomerProductUpdateEntity != null)
                        {
                            foreach (CustomerProductUpdateEntity obCustomerProductUpdateEntity in lstCustomerProductUpdateEntity)
                            {
                                try
                                {

                                    DateTime dt = new DateTime();
                                    bool isValid = true;


                                    if (string.IsNullOrEmpty(Convert.ToString(obCustomerProductUpdateEntity.ProductID)))
                                    {
                                        lstError.Add(obCustomerProductUpdateEntity.DeviceCustomerProductID + " Product Id is Required");
                                        isValid = false;
                                        log.Info(objUserMaster.UserID + "-" + obCustomerProductUpdateEntity.DeviceCustomerProductID + " Product Id is Required");
                                        sbError.Append(objUserMaster.UserID + "-" + obCustomerProductUpdateEntity.DeviceCustomerProductID + " Product Id is Required" + ",");
                                    }


                                    if (string.IsNullOrEmpty(Convert.ToString(obCustomerProductUpdateEntity.DeviceCustomerID)))
                                    {
                                        lstError.Add(obCustomerProductUpdateEntity.DeviceCustomerProductID + " Device Customer ID is Required");
                                        sbError.Append(obCustomerProductUpdateEntity.DeviceCustomerProductID + " Device Customer ID is Required" + ",");
                                        isValid = false;
                                        log.Info(objUserMaster.UserID + "-" + obCustomerProductUpdateEntity.DeviceCustomerProductID + " Device Customer ID is Required");
                                    }


                                    if (string.IsNullOrEmpty(Convert.ToString(obCustomerProductUpdateEntity.DeviceCustomerProductID)))
                                    {
                                        lstError.Add(obCustomerProductUpdateEntity.DeviceCustomerProductID + " Device Customer Product ID is Required");
                                        sbError.Append(obCustomerProductUpdateEntity.DeviceCustomerProductID + " Device Customer Product ID is Required" + ",");
                                        isValid = false;
                                        log.Info(objUserMaster.UserID + "-" + obCustomerProductUpdateEntity.DeviceCustomerProductID + " Device Customer Product ID is Required");
                                    }



                                    if (string.IsNullOrEmpty(obCustomerProductUpdateEntity.LastDistributionRecordDate))
                                        dt = new DateTime(1900, 1, 1);
                                    else
                                    {
                                        CultureInfo us = new CultureInfo("en-US");
                                        try
                                        {
                                            dt = DateTime.ParseExact(obCustomerProductUpdateEntity.LastDistributionRecordDate, Common.StatusErrorResponses.CallDateFormat, us);

                                        }
                                        catch (Exception ex)
                                        {
                                            isValid = false;
                                            lstError.Add(obCustomerProductUpdateEntity.DeviceCustomerProductID);
                                            log.Info(objUserMaster.UserID + "-" + ex.Message.ToString());
                                            sbError.Append(obCustomerProductUpdateEntity.DeviceCustomerProductID + "-" + ex.Message.ToString() + ",");
                                        }
                                    }

                                    // System.Data.Entity.Core.Objects.ObjectParameter parameOutPutMessage = new ObjectParameter("OutputMessage", typeof(string));
                                    string parameOutPutMessage = "";
                                    if (isValid)
                                    {
                                        //  dbml.AddUpdateDistributionRecordDate(obCustomerProductUpdateEntity.DeviceCustomerID, obCustomerProductUpdateEntity.ProductID,
                                        //    dt, parameOutPutMessage);
                                        CustomerMaster objCustomerMaster = (from x in dbml.CustomerMasters
                                                                            where x.DeviceCustomerID == obCustomerProductUpdateEntity.DeviceCustomerID
                                                                            select x).FirstOrDefault();
                                        if (objCustomerMaster != null && objCustomerMaster.CustomerID > 0)
                                        {
                                            CustomerProduct objCustomerProduct = (from x in dbml.CustomerProducts
                                                                                  where x.ProductID == obCustomerProductUpdateEntity.ProductID
                                                                                  && x.CustomerID == objCustomerMaster.CustomerID
                                                                                  select x).FirstOrDefault();

                                            if (objCustomerProduct != null)
                                            {
                                                objCustomerProduct.LastDistributionRecordDate = dt;
                                                objCustomerProduct.IsDeleted = obCustomerProductUpdateEntity.IsDeleted;
                                                objCustomerProduct.UpdateDate = DateTime.UtcNow;
                                                foreach (CustomerProduct objItem in (from x in dbml.CustomerProducts
                                                                                     where x.ProductID == obCustomerProductUpdateEntity.ProductID
                                                                                     && x.CustomerID == objCustomerMaster.CustomerID
                                                                                     && x.CustomerProductID != objCustomerProduct.CustomerProductID
                                                                                     select x))
                                                {
                                                    objItem.LastDistributionRecordDate = objCustomerProduct.UpdateDate;
                                                    objItem.UpdateDate = objCustomerProduct.UpdateDate;
                                                }
                                            }
                                            else
                                            {
                                                CustomerProduct objAddCustomerProduct = new CustomerProduct
                                                {
                                                    CustomerID = objCustomerMaster.CustomerID,
                                                    ProductID = obCustomerProductUpdateEntity.ProductID,
                                                    LastDistributionRecordDate = dt,
                                                    UpdateDate = DateTime.UtcNow,
                                                    IsDeleted = obCustomerProductUpdateEntity.IsDeleted
                                                };
                                                dbml.CustomerProducts.Add(objAddCustomerProduct);
                                            }
                                            dbml.SaveChanges();
                                            parameOutPutMessage = "success";
                                        }
                                        else
                                        {
                                            parameOutPutMessage = "Customer Does Not Exists Or Customer is Direct account";
                                        }
                                        if (parameOutPutMessage.ToString().ToLower().Contains("success"))
                                        {
                                            lstSuccess.Add(obCustomerProductUpdateEntity.DeviceCustomerProductID);
                                            sbSuccesss.Append(obCustomerProductUpdateEntity.DeviceCustomerProductID + ",");
                                        }
                                        else
                                        {
                                            sbError.Append(obCustomerProductUpdateEntity.DeviceCustomerProductID + " " + parameOutPutMessage.ToString() + ",");
                                            lstError.Add(obCustomerProductUpdateEntity.DeviceCustomerProductID + parameOutPutMessage.ToString());
                                            log.Info(objUserMaster.UserID + "-" + obCustomerProductUpdateEntity.DeviceCustomerProductID + parameOutPutMessage.ToString());
                                        }

                                    }
                                    else
                                    {
                                        lstError.Add(obCustomerProductUpdateEntity.DeviceCustomerProductID + " Date is not in Valid Date Format");
                                        log.Info(objUserMaster.UserID + "-" + obCustomerProductUpdateEntity.DeviceCustomerProductID + " Date is not in Valid Date Format");
                                    }

                                }
                                catch (Exception ex)
                                {
                                    lstError.Add(obCustomerProductUpdateEntity.DeviceCustomerProductID + " " + ex.Message.ToString());
                                    log.Info(objUserMaster.UserID + "-" + obCustomerProductUpdateEntity.DeviceCustomerProductID + ex.Message.ToString());
                                    sbError.Append(obCustomerProductUpdateEntity.DeviceCustomerProductID + " " + ex.Message.ToString());
                                    log.Error(ex);

                                }
                            }

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditCustomerLog(objUserMaster.UserID, lstCustomerProductUpdateEntity.Count, sbSuccesss.ToString(), sbError.ToString());
                            #endregion
                            //#region "Logs"

                            objCustomerProductResponse.lstSuccess = lstSuccess;
                            objCustomerProductResponse.lstError = lstError;
                            objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objCustomerProductResponse.ErrorMsg = string.Empty;
                            return objCustomerProductResponse;
                        }
                        else
                        {

                            objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            objCustomerProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.OrderDataRequired;
                            sbError.Append(App_GlobalResources.ResMessagesEnglish.OrderDataRequired);

                            #region Audit IPAD Sync Logs
                            CommonAuditLog.AddIPADSyncAuditCustomerLog(objUserMaster.UserID, 0, sbSuccesss.ToString(), sbError.ToString());
                            #endregion

                            return objCustomerProductResponse;
                        }
                    }
                    else
                    {
                        objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objCustomerProductResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        sbError.Append(App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect);

                        #region Audit IPAD Sync Logs
                        CommonAuditLog.AddIPADSyncAuditCustomerLog(objUserMaster.UserID, 0, sbSuccesss.ToString(), sbError.ToString());
                        #endregion

                        return objCustomerProductResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objCustomerProductResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objCustomerProductResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objCustomerProductResponse;
            }

        }
        #endregion

        #region "Orders"
        public List<OrderMasterEntity> GetOrdersLogin(UserMaster objUserMaster, DateTime dtStartDate, DateTime dtCurrentrUTC)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<OrderMasterEntity> lstOrderMasters = (from order in dbml.GetCustomerOrdersForUser(objUserMaster.UserID, objUserMaster.RoleID, false, dtStartDate, dtCurrentrUTC, null, null, null,null)
                                                           select new OrderMasterEntity
                                                           {
                                                               OrderID = order.OrderID,
                                                               CustomerID = order.CustomerID,
                                                               CreatedBy = order.CreatedBy,
                                                               CreateDate = order.CreatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                               CustomerShippingCityID = order.CustomerShippingCityID,
                                                               CustomerShippingZipCode = order.CustomerShippingZipCode,
                                                               CustomerSignatureFileName = order.CustomerSignatureFilePath,
                                                               CustomerComment = order.CustomerComment,
                                                               CustomStatement = order.CustomStatement,
                                                               DeviceOrderID = order.DeviceOrderID,
                                                               DeviceCustomerID = order.DeviceCustomerID,
                                                               DeviceDistributorID = order.CustomerDeviceDistributorID,
                                                               EmailRecipients = order.EmailRecipients,
                                                               IsOrderConfirmed = order.IsOrderConfirmed,
                                                               IsOrderEmailSent = order.IsOrderEmailSent,
                                                               OrderAddress = order.OrderAddress,
                                                               OrderCityID = order.OrderCityId,
                                                               OrderZipCode = order.OrderZipCode,
                                                               PrebookShipDate = order.PrebookShipDate.HasValue ? order.PrebookShipDate.Value.ToString(Common.StatusErrorResponses.ResponseDateFormat) : "",
                                                               RepublicSalesRepository = order.RepublicSalesRepository,
                                                               RetailerLicense = order.RetailerLicense,
                                                               RetailerSalesTaxCertificate = order.RetailerSalesTaxCertificate,
                                                               SalesType = order.SalesType,
                                                               UpdatedBy = order.UpdatedBy.Value,
                                                               UpdateDate = order.UpdatedDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                               CustomerName = Convert.ToString(order.CustomerName),
                                                               SellerName = Convert.ToString(order.SellerName),
                                                               SellerRepTobaccoPermitNo = Convert.ToString(order.SellerRepTobaccoPermitNo),
                                                               ZoneID = order.ZoneID,
                                                               RegionID = order.RegionID,
                                                               TerritoryID = order.TerritoryID,
                                                               OpenOrderstatus = order.OpenOrderstatus,
                                                               InvoiceNumber = order.InvoiceNumber,
                                                               OrderNumber = order.OrderNumber,
                                                               OrderDate = order.OrderDate.ToString(Common.StatusErrorResponses.ResponseDateFormat),
                                                               GrandTotal = order.GrandTotal != decimal.Zero ? order.GrandTotal.ToString("0.00") : "0.00"
                                                           }).ToList();
                return lstOrderMasters;
            }
        }
        //objLoginResponse.lstOrders = lstOrderMasters;
        #endregion

        #region "Order Details"

        public List<OrderDetailsEntity> GetOrderDetailsLogin(UserMaster objUserMaster, DateTime dtStartDate, DateTime dtCurrentUTC)
        {
            using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
            {
                List<OrderDetailsEntity> lstOrderDetails = (from orderDetail in dbml.GetCustomerOrdersDetailsForUser(objUserMaster.UserID, objUserMaster.RoleID, false, dtStartDate, dtCurrentUTC, null, null, null,null)
                                                            select new OrderDetailsEntity
                                                            {
                                                                BrandIStyleID = orderDetail.BrandIStyleID,
                                                                CategoryID = orderDetail.CategoryID,
                                                                CreatedDate = orderDetail.CreatedDate,
                                                                OrderDetailID = orderDetail.OrderDetailID,
                                                                OrderId = orderDetail.OrderId,
                                                                Price = orderDetail.Price == null ? 0 : orderDetail.Price.Value,
                                                                ProductID = orderDetail.ProductID,
                                                                Quantity = orderDetail.Quantity,
                                                                UpdatedDate = orderDetail.UpdatedDate,
                                                                DeviceOrderId = orderDetail.DeviceOrderID,
                                                                Units = orderDetail.Units.GetNullToEmpty(),
                                                                CreditRequest = orderDetail.CreditRequest
                                                            }).ToList();
                return lstOrderDetails;
                //objLoginResponse.lstOrdersDetails = lstOrderDetails;
            }
        }
        #endregion

        #region "Order History Email"

        public void SendOrderHistoryEmail()
        {
            try
            {
                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    string strMainPath = Convert.ToString(ConfigurationManager.AppSettings.GetValues("ServicePath").FirstOrDefault()) + @"\Templates\OrderHistoryEmail.htm";

                    List<OrderHistoryEmail> lstOrderHistory = new List<OrderHistoryEmail>();

                    lstOrderHistory = (from x in dbml.OrderHistoryEmails
                                       where x.IsEmailSent != true
                                       select x).ToList();

                    if (lstOrderHistory != null && lstOrderHistory.Count > 0)
                    {
                        foreach (var order in lstOrderHistory)
                        {
                            bool isSent = false;
                            string strContent = "";

                            if (System.IO.File.Exists(strMainPath))
                            {
                                strContent = Common.Library.GetTemplate(strMainPath);
                                strContent = strContent.Replace("$$memofield$$", Common.Library.ConvertToTitleCase(order.MemoField));

                                var objOrderMaster = (from orderMaster in dbml.OrderMasters
                                                      join customer in dbml.CustomerMasters on orderMaster.CustomerID equals customer.CustomerID
                                                      where orderMaster.DeviceOrderID == order.DeviceOrderID
                                                      && !customer.IsDeleted
                                                      select new
                                                      {
                                                          GrandTotal = orderMaster.GrandTotal,
                                                          CustomerName = customer.CustomerName
                                                      }).FirstOrDefault();

                                if (objOrderMaster != null)
                                {
                                    strContent = strContent.Replace("$$CustomerName$$", Common.Library.ConvertToTitleCase(Convert.ToString(objOrderMaster.CustomerName)));
                                }


                                StringBuilder sb = new StringBuilder();
                                sb.Append("<tr>");
                                sb.Append("<td style='text-align:center;'><strong>Brand</strong></td>");
                                sb.Append("<td style='text-align:center;'><strong>Style</strong></td>");
                                sb.Append("<td style='text-align:center;'><strong>Item</strong></td>");
                                sb.Append("<td style='text-align:center;'><strong>Item Description</strong></td>");
                                sb.Append("<td style='text-align:center;'><strong>Quantity</strong></td>");
                                sb.Append("<td style='text-align:center;'><strong>Unit</strong></td>");
                                sb.Append("<td style='text-align:center;'><strong>Unit Price</strong></td>");
                                sb.Append("<td style='text-align:center'><strong>Sub Total</strong></td>");
                                sb.Append("<td style='text-align:center'><strong>IsTobbacoProduct</strong></td>");
                                sb.Append("</tr>");

                                var objOrderDetail = (from orderMaster in dbml.OrderMasters
                                                      join orderDetail in dbml.OrderDetails on orderMaster.OrderID equals orderDetail.OrderId
                                                      join product in dbml.ProductMasters on orderDetail.ProductID equals product.ProductID
                                                      join brand in dbml.BrandStyleMasters on product.BrandID equals brand.BrandIStyleID
                                                      join style in dbml.StyleMasters on product.StyleID equals style.StyleID
                                                      where orderMaster.DeviceOrderID == order.DeviceOrderID
                                                      select new
                                                      {
                                                          BrandStyleName = brand.BrandStyleName,
                                                          StyleName = style.StyleName,
                                                          ProductName = product.ProductName,
                                                          Description = product.Description,
                                                          Quantity = orderDetail.Quantity,
                                                          Units = orderDetail.Units,
                                                          Price = orderDetail.Price,
                                                          SubTotal = orderDetail.Quantity * orderDetail.Price,
                                                          IsTobbacoProduct = (product.IsTobbacoProduct == true) ? "True" : "False"
                                                      }).ToList();


                                if (objOrderDetail != null && objOrderDetail.Count > 0)
                                {
                                    foreach (var item in objOrderDetail)
                                    {
                                        sb.Append("<tr>");

                                        sb.Append("<td>");
                                        sb.Append(item.BrandStyleName);
                                        sb.Append("</td>");

                                        sb.Append("<td>");
                                        sb.Append(item.StyleName);
                                        sb.Append("</td>");

                                        sb.Append("<td>");
                                        sb.Append(item.ProductName);
                                        sb.Append("</td>");

                                        sb.Append("<td>");
                                        sb.Append(item.Description);
                                        sb.Append("</td>");

                                        sb.Append("<td style='text-align:right'>");
                                        sb.Append(item.Quantity);
                                        sb.Append("</td>");

                                        sb.Append("<td style='text-align:right'>");
                                        sb.Append(item.Units);
                                        sb.Append("</td>");

                                        sb.Append("<td style='text-align:right'>");
                                        sb.Append(item.Price);
                                        sb.Append("</td>");

                                        sb.Append("<td style='text-align:right'>");
                                        sb.Append(item.SubTotal);
                                        sb.Append("</td>");

                                        sb.Append("<td style='text-align:center'>");
                                        sb.Append(item.IsTobbacoProduct);
                                        sb.Append("</td>");

                                        sb.Append("</tr>");

                                    }
                                }

                                strContent = strContent.Replace("$$OrderDetails$$", sb.ToString());

                            }

                            isSent = Common.Library.SendEmail(Common.Library.GetSafeText(Convert.ToString(order.EmailID)), "DRL - Order History", strContent, null);

                            if (isSent)
                            {
                                order.IsEmailSent = true;
                                dbml.SaveChanges();
                            }
                        }
                    }

                }

            }

            catch (Exception ex)
            {
                log.Error(ex);
            }

        }

        public OrderHistoryEmailResponse AddOrderHistoryEmail(GetOrderHistoryEmailEntity objOrderHistoryEmailEntity)
        {
            OrderHistoryEmailResponse objOrderHistoryEmailResponse = new OrderHistoryEmailResponse();

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();

            objOrderHistoryEmailResponse = AddOrderHistoryEmailValidation(objOrderHistoryEmailEntity);

            if (!string.IsNullOrEmpty(objOrderHistoryEmailResponse.ErrorMsg))
                return objOrderHistoryEmailResponse;

            try
            {
                string strUserName = Common.Library.GetSafeText(objOrderHistoryEmailEntity.UserName.ToLower().Trim());
                string strPin = Common.Library.GetSafeText(Convert.ToString(objOrderHistoryEmailEntity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {
                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower() == strPin
                                                select x).FirstOrDefault();
                    if (objUserMaster != null)
                    {
                        if (objUserMaster.IsInActive)
                        {
                            objOrderHistoryEmailResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objOrderHistoryEmailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objOrderHistoryEmailResponse;
                        }

                        List<OrderHistoryEmailEntity> lstOrderHistoryEmail = new List<OrderHistoryEmailEntity>();
                        lstOrderHistoryEmail = objOrderHistoryEmailEntity.lstOrderHistoryEmail;

                        if (lstOrderHistoryEmail != null && lstOrderHistoryEmail.Count > 0)
                        {
                            foreach (OrderHistoryEmailEntity objOrderHistoryEmail in lstOrderHistoryEmail)
                            {
                                DateTime? dtDateUpdated = null;
                                bool IsValid = true;

                                try
                                {
                                    CultureInfo us = new CultureInfo("en-US");
                                    dtDateUpdated = DateTime.ParseExact(objOrderHistoryEmail.UpdatedDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                }
                                catch (Exception ex)
                                {
                                    IsValid = false;
                                    lstError.Add(objOrderHistoryEmail.DeviceOrderEmailID + " - " + objOrderHistoryEmail.UpdatedDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate);
                                    sbError.Append(objOrderHistoryEmail.DeviceOrderEmailID + " - " + objOrderHistoryEmail.UpdatedDate + "-" + App_GlobalResources.ResMessagesEnglish.InvalidUpdateDate + ",");
                                }

                                if (IsValid)
                                {
                                    try
                                    {
                                        OrderHistoryEmail orderHistoryEmail = new OrderHistoryEmail();
                                        orderHistoryEmail.DeviceOrderID = objOrderHistoryEmail.DeviceOrderID;
                                        orderHistoryEmail.EmailID = objOrderHistoryEmail.EmailID;
                                        orderHistoryEmail.MemoField = objOrderHistoryEmail.MemoField;
                                        orderHistoryEmail.IsEmailSent = false;
                                        orderHistoryEmail.UpdateDate = dtDateUpdated;
                                        //orderHistoryEmail.IsExported = Convert.ToBoolean(objOrderHistoryEmail.IsExported);
                                        orderHistoryEmail.DeviceOrderEmailID = objOrderHistoryEmail.DeviceOrderEmailID;
                                        orderHistoryEmail.UserID = objOrderHistoryEmail.UserID;

                                        dbml.OrderHistoryEmails.Add(orderHistoryEmail);
                                        dbml.SaveChanges();

                                        lstSuccess.Add(orderHistoryEmail.DeviceOrderEmailID);
                                        sbSuccess.Append(orderHistoryEmail.DeviceOrderEmailID + ",");
                                    }
                                    catch (Exception ex)
                                    {
                                        lstError.Add(objOrderHistoryEmail.DeviceOrderEmailID + " " + ex.Message.ToString());
                                        sbError.Append(objOrderHistoryEmail.DeviceOrderEmailID + " " + ex.Message.ToString() + ",");
                                    }
                                }
                            }

                            objOrderHistoryEmailResponse.lstSuccess = lstSuccess;
                            objOrderHistoryEmailResponse.lstError = lstError;

                            objOrderHistoryEmailResponse.ErrorMsg = string.Empty;
                            objOrderHistoryEmailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;

                            return objOrderHistoryEmailResponse;
                        }
                        else
                        {
                            objOrderHistoryEmailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            objOrderHistoryEmailResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.ContactInfoRequired;
                            return objOrderHistoryEmailResponse;
                        }
                    }
                    else
                    {
                        objOrderHistoryEmailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objOrderHistoryEmailResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objOrderHistoryEmailResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objOrderHistoryEmailResponse.lstSuccess = lstSuccess;
                objOrderHistoryEmailResponse.lstError = lstError;
                objOrderHistoryEmailResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objOrderHistoryEmailResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objOrderHistoryEmailResponse;
            }
        }

        #endregion

        #region "Customer Distributors"

        public CustomerDistributorResponse AddCustomerDistributor(GetCustomerDistributorEntity objCustomerDistributorEntity)
        {
            CustomerDistributorResponse objCustomerDistributorResponse = new CustomerDistributorResponse();
            objCustomerDistributorResponse = AddCustomerDistributorValidation(objCustomerDistributorEntity);

            List<string> lstSuccess = new List<string>();
            List<string> lstError = new List<string>();

            StringBuilder sbSuccess = new StringBuilder();
            StringBuilder sbError = new StringBuilder();


            if (!string.IsNullOrEmpty(objCustomerDistributorResponse.ErrorMsg))
                return objCustomerDistributorResponse;

            try
            {
                string strUserName = Common.Library.GetSafeText(Convert.ToString(objCustomerDistributorEntity.UserName.ToLower().Trim()));
                string strPin = Common.Library.GetSafeText(Convert.ToString(objCustomerDistributorEntity.PIN.ToLower().Trim()));

                using (DRLRepubicTobaccoEntities dbml = new DRLRepubicTobaccoEntities())
                {

                    UserMaster objUserMaster = (from x in dbml.UserMasters
                                                where x.UserName.ToLower().Trim() == strUserName && x.PIN.ToLower().Trim() == strPin
                                                select x).FirstOrDefault();

                    if (objUserMaster != null)
                    {

                        if (objUserMaster.IsInActive)
                        {
                            objCustomerDistributorResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserInActive;
                            objCustomerDistributorResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            return objCustomerDistributorResponse;
                        }

                        List<CustomerDistributorEntity> lstCustomerDistributor = new List<CustomerDistributorEntity>();
                        lstCustomerDistributor = objCustomerDistributorEntity.lstCustomerDistributor;

                        if (lstCustomerDistributor != null)
                        {
                            foreach (CustomerDistributorEntity customerDistributor in lstCustomerDistributor)
                            {
                                System.Data.Entity.Core.Objects.ObjectParameter paramCustomerDistributorID = new ObjectParameter("CustomerDistributorID", typeof(Int64));
                                System.Data.Entity.Core.Objects.ObjectParameter paramOutputMessage = new ObjectParameter("OutPutMessage", typeof(string));

                                try
                                {
                                    bool isValid = true;

                                    DateTime? dtCreateDate = null;
                                    try
                                    {
                                        CultureInfo us = new CultureInfo("en-US");
                                        dtCreateDate = DateTime.ParseExact(customerDistributor.CreatedDate, Common.StatusErrorResponses.ResponseDateFormat, us);
                                    }
                                    catch (Exception ex)
                                    {
                                        isValid = false;
                                    }

                                    if (isValid)
                                    {
                                        dbml.AddUpdateCustomerDistributor(customerDistributor.DeviceCustomerID, customerDistributor.DistributorID, false,
                                                                            customerDistributor.IsDeleted, customerDistributor.CreatedBy, dtCreateDate, paramCustomerDistributorID, paramOutputMessage, customerDistributor.DistributorPriority);//added DistributorPriority

                                        if (paramOutputMessage.Value.ToString().ToLower().Contains("success"))
                                        {
                                            lstSuccess.Add(customerDistributor.DeviceCustomerID);
                                            sbSuccess.Append(customerDistributor.DeviceCustomerID + ",");
                                        }
                                        else
                                        {
                                            lstError.Add(customerDistributor.DeviceCustomerID + " " + paramOutputMessage.Value.ToString());
                                            sbError.Append(customerDistributor.DeviceCustomerID + " " + paramOutputMessage.Value.ToString() + ",");
                                        }

                                    }
                                    else
                                    {
                                        lstSuccess.Add(customerDistributor.DeviceCustomerID);
                                        sbSuccess.Append(customerDistributor.DeviceCustomerID + ",");
                                    }

                                }
                                catch (Exception ex)
                                {
                                    log.Error(ex);
                                    lstError.Add(customerDistributor.DeviceCustomerID + "-" + ex.Message.ToString());
                                    sbError.Append(customerDistributor.DeviceCustomerID + "-" + ex.Message.ToString() + ",");
                                }
                            }

                            objCustomerDistributorResponse.lstSuccess = lstSuccess;
                            objCustomerDistributorResponse.lstError = lstError;
                            objCustomerDistributorResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus200;
                            objCustomerDistributorResponse.ErrorMsg = string.Empty;

                            return objCustomerDistributorResponse;
                        }
                        else
                        {
                            objCustomerDistributorResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus400;
                            objCustomerDistributorResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.OrderDataRequired;
                            return objCustomerDistributorResponse;
                        }
                    }
                    else
                    {
                        objCustomerDistributorResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus401;
                        objCustomerDistributorResponse.ErrorMsg = App_GlobalResources.ResMessagesEnglish.UserNamePasswordIncorrect;
                        return objCustomerDistributorResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                objCustomerDistributorResponse.ResponseStatus = Common.StatusErrorResponses.ResponseStatus500;
                objCustomerDistributorResponse.ErrorMsg = Common.StatusErrorResponses.CommonErrorMsg + ex.Message.ToString();
                return objCustomerDistributorResponse;
            }
        }

        #endregion
    }
}


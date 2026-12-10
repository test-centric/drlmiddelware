using DataLayer;
using DataLayer.MetaData;
using DataLayer.Model;
using DataLayer.Services;

using DRLNotification;

using log4net;

using Newtonsoft.Json.Linq;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Timers;


namespace DRLWindowService
{
    public partial class DRLService : ServiceBase
    {
        bool isNewUserFileService = false;
        bool isUserSyncFileDeleteService = false;
        bool isUserCustDocFileDeleteService = false;
        bool isSRCZipFileDeleteService = false;
        //bool isNewFaceSheetService = false;
        bool isrestartEmailSend = false;
        // 0 = Available, 1 = Running. Interlocked operations guarantee thread safety.
        private int isNationalUserFileServiceRunning = 0;
        private int isZoneRegionUserFileServiceRunning = 0;
        private int isOtherUserFileServiceRunning = 0;
        bool isLastActivityCallDateService = false;
        #region Contructor
        public DRLService()
        {
            LogFactory.Configure();

            //GetUZRTDetails();
            //ContactSugarToLocal();

            //NoteSugarToLocal();

            #region Create Default Folders
            CreateDefaultFolders();
            #endregion

            //UpdateKeyAccountManager();
            //GetUZRTDetails();
            //DateTime? dtCurrentUTC = null;
            //dtCurrentUTC = CommonService.GetCurrentUTCTime();
            //ContactLocalToSugar(dtCurrentUTC);

            //NoteLocalToSugar(dtCurrentUTC);

            //DocumentLocalToSugar(dtCurrentUTC);
            //RouteLocalToSugar(dtCurrentUTC);
            //CallActivityLocalToSugar(dtCurrentUTC);
            //TravelLocalToSugar();
            //VripLocalToSugar();

            //TravelSugarToLocal();            
            //CustomerLocalToSugar(dtCurrentUTC);
            //OrderLocalToSugar(dtCurrentUTC);
            //DocumentLocalToSugar(dtCurrentUTC);
            //VripSugarToLocal();
            //CustomerSugarToLocal();
            //DocumentLocalToSugar(dtCurrentUTC);
            //GetUZRTDetails();
            //MakeDBFiles();
            //CustomerSugarToLocal();

            InitializeComponent();
        }
        #endregion

        #region Create Default Folders
        private void CreateDefaultFolders()
        {
            string strMainPath = Convert.ToString(ConfigurationManager.AppSettings.GetValues("ServicePath").FirstOrDefault()) + @"\Content\";//Changes for the folderstructure

            if (!System.IO.Directory.Exists(strMainPath + "BrandStyle"))
                System.IO.Directory.CreateDirectory(strMainPath + "BrandStyle");

            if (!System.IO.Directory.Exists(strMainPath + "Category"))
                System.IO.Directory.CreateDirectory(strMainPath + "Category");

            if (!System.IO.Directory.Exists(strMainPath + "Customer"))
                System.IO.Directory.CreateDirectory(strMainPath + "Customer");

            if (!System.IO.Directory.Exists(strMainPath + "CustomerZip"))
                System.IO.Directory.CreateDirectory(strMainPath + "CustomerZip");

            if (!System.IO.Directory.Exists(strMainPath + "Product"))
                System.IO.Directory.CreateDirectory(strMainPath + "Product");

            if (!System.IO.Directory.Exists(strMainPath + "SalesDocument"))
                System.IO.Directory.CreateDirectory(strMainPath + "SalesDocument");

            if (!System.IO.Directory.Exists(strMainPath + "Signature"))
                System.IO.Directory.CreateDirectory(strMainPath + "Signature");

            if (!System.IO.Directory.Exists(strMainPath + "SignatureZip"))
                System.IO.Directory.CreateDirectory(strMainPath + "SignatureZip");

            if (!System.IO.Directory.Exists(strMainPath + "SRCZip"))
                System.IO.Directory.CreateDirectory(strMainPath + "SRCZip");

            if (!System.IO.Directory.Exists(strMainPath + "UserFiles"))
                System.IO.Directory.CreateDirectory(strMainPath + "UserFiles");

            if (!System.IO.Directory.Exists(strMainPath + "UserPartialSyncFiles"))
                System.IO.Directory.CreateDirectory(strMainPath + "UserPartialSyncFiles");

            if (!System.IO.Directory.Exists(strMainPath + "UploadFiles"))
                System.IO.Directory.CreateDirectory(strMainPath + "UploadFiles");

            if (!System.IO.Directory.Exists(strMainPath + "CallActivity"))
                System.IO.Directory.CreateDirectory(strMainPath + "CallActivity");

        }
        #endregion

        #region "Global Variable"
        private static readonly ILog log = LogManager.GetLogger(typeof(DRLService));
        #endregion

        #region "Timer"
        //Timer tmrMainFileService;
        Timer tmrNewUserileService;
        Timer tmrUserSyncFileDeleteService;
        Timer tmrUserCustDocFileDeleteService;
        Timer tmrSRCZipFileDeleteService;
        //Timer tmrNewFaceSheetService;
        Timer tmrOrderHistoryEmail;
        Timer tmrNationalUserFileService;
        Timer tmrZoneRegionUserFileService;
        Timer tmrOtherUserFileService;
        Timer tmrLastActivityCallDateService;
        #endregion

        #region "On Start"
        protected override void OnStart(string[] args)
        {
            string strServiceMainPath = Convert.ToString(ConfigurationManager.AppSettings.GetValues("WindowsServicePath").FirstOrDefault()) + @"\";
            Common.Constants.PushNotificationCertificatePath = string.Format("{0}{1}", strServiceMainPath, ConfigurationManager.AppSettings.GetValues("PushNotificationCertificatePath").FirstOrDefault());
            Common.Constants.PushNotificationCertificatePassword = ConfigurationManager.AppSettings.GetValues("PushNotificationCertificatePassword").FirstOrDefault();
            Common.Constants.PushNotificationMessage = ConfigurationManager.AppSettings.GetValues("PushNotificationMessage").FirstOrDefault();

            /************/
            isLastActivityCallDateService = true;
            tmrLastActivityCallDateService = new Timer(TimeSpan.FromMinutes(1).TotalMilliseconds);
            tmrLastActivityCallDateService.Elapsed += new ElapsedEventHandler(tmrLastActivityCallDateService_Elapsed);
            tmrLastActivityCallDateService.Enabled = true;
            tmrLastActivityCallDateService.Start();

            // National User File Service - 25 minute initial delay, then dynamically to daily scheduled time
            tmrNationalUserFileService = new Timer(TimeSpan.FromMinutes(25).TotalMilliseconds);
            tmrNationalUserFileService.Elapsed += new ElapsedEventHandler(tmrNationalUserFileService_Elapsed);
            tmrNationalUserFileService.AutoReset = true;
            tmrNationalUserFileService.Enabled = true;
            tmrNationalUserFileService.Start();

            // Zone & Regional User File Service - 15 minute initial delay, then dynamically to daily scheduled time
            tmrZoneRegionUserFileService = new Timer(TimeSpan.FromMinutes(15).TotalMilliseconds);
            tmrZoneRegionUserFileService.Elapsed += new ElapsedEventHandler(tmrZoneRegionUserFileService_Elapsed);
            tmrZoneRegionUserFileService.AutoReset = true;
            tmrZoneRegionUserFileService.Enabled = true;
            tmrZoneRegionUserFileService.Start();

            // Other User File Service - 5 minute initial delay, then dynamically to daily scheduled time
            tmrOtherUserFileService = new Timer(TimeSpan.FromMinutes(5).TotalMilliseconds);
            tmrOtherUserFileService.Elapsed += new ElapsedEventHandler(tmrOtherUserFileService_Elapsed);
            tmrOtherUserFileService.AutoReset = true;
            tmrOtherUserFileService.Enabled = true;
            tmrOtherUserFileService.Start();

            isNewUserFileService = true;
            tmrNewUserileService = new Timer(TimeSpan.FromMinutes(10).TotalMilliseconds);
            tmrNewUserileService.Elapsed += new ElapsedEventHandler(tmrNewUserFileService_Elapsed);
            tmrNewUserileService.Enabled = true;
            tmrNewUserileService.Start();

            isUserSyncFileDeleteService = true;
            tmrUserSyncFileDeleteService = new Timer(TimeSpan.FromHours(1).TotalMilliseconds);
            tmrUserSyncFileDeleteService.Elapsed += new ElapsedEventHandler(tmrUserSyncFileDeleteService_Elapsed);
            tmrUserSyncFileDeleteService.Enabled = true;
            tmrUserSyncFileDeleteService.Start();

            isUserCustDocFileDeleteService = true;
            tmrUserCustDocFileDeleteService = new Timer(TimeSpan.FromHours(2).TotalMilliseconds);
            tmrUserCustDocFileDeleteService.Elapsed += new ElapsedEventHandler(tmrUserCustDocFileDeleteService_Elapsed);
            tmrUserCustDocFileDeleteService.Enabled = true;
            tmrUserCustDocFileDeleteService.Start();

            isSRCZipFileDeleteService = true;
            tmrSRCZipFileDeleteService = new Timer(TimeSpan.FromMinutes(2).TotalMilliseconds);
            tmrSRCZipFileDeleteService.Elapsed += new ElapsedEventHandler(tmrSRCZipFileDeleteService_Elapsed);
            tmrSRCZipFileDeleteService.Enabled = true;
            tmrSRCZipFileDeleteService.Start();

            //isNewFaceSheetService = true;
            //tmrNewFaceSheetService = new Timer(60000);
            //tmrNewFaceSheetService.Elapsed += new ElapsedEventHandler(tmrNewFaceSheetService_Elapsed);
            //tmrNewFaceSheetService.Enabled = true;
            //tmrNewFaceSheetService.Start();

            isrestartEmailSend = true;
            tmrOrderHistoryEmail = new Timer(TimeSpan.FromMinutes(25).TotalMilliseconds);
            tmrOrderHistoryEmail.Elapsed += new ElapsedEventHandler(tmrOrderHistoryEmail_Elapsed);
            tmrOrderHistoryEmail.Enabled = true;
            tmrOrderHistoryEmail.Start();


            //tmrMainFileService_Elapsed(null, null);

            log.Info("UWP window service started");
        }
        #endregion

        #region "On Stop"
        protected override void OnStop()
        {
            //tmrMainFileService.Stop();
            //tmrMainFileService.Enabled = false;

            tmrNewUserileService.Stop();
            tmrNewUserileService.Enabled = false;

            tmrUserSyncFileDeleteService.Stop();
            tmrUserSyncFileDeleteService.Enabled = false;

            tmrUserCustDocFileDeleteService.Stop();
            tmrUserCustDocFileDeleteService.Enabled = false;

            tmrSRCZipFileDeleteService.Stop();
            tmrSRCZipFileDeleteService.Enabled = false;

            //tmrNewFaceSheetService.Stop();
            //tmrNewFaceSheetService.Enabled = false;

            tmrNationalUserFileService.Stop();
            tmrNationalUserFileService.Enabled = false;

            tmrZoneRegionUserFileService.Stop();
            tmrZoneRegionUserFileService.Enabled = false;

            tmrOtherUserFileService.Stop();
            tmrOtherUserFileService.Enabled = false;

            log.Info("UWP window Service Stop");
        }
        #endregion

        #region "FillLastCallActivityDate  Service File"
        void tmrLastActivityCallDateService_Elapsed(object sender, ElapsedEventArgs e)
        {
            int intHour = Convert.ToInt32(ConfigurationManager.AppSettings.GetValues("SQLLiteHour").FirstOrDefault());
            int intMinute = Convert.ToInt32(ConfigurationManager.AppSettings.GetValues("SQLLiteMinute").FirstOrDefault());
            if (DateTime.Now.Hour == intHour && DateTime.Now.Minute == intMinute)
            {
                log.Info(string.Format("tmrLastActivityCallDateService_Elapsed DateTime.Now.Hour={0}, WebConfigHour={1} and DateTime.Now.Minute={2}, WebConfigMinute={3}", DateTime.Now.Hour, intHour, DateTime.Now.Minute, intMinute));
                try
                {
                    tmrLastActivityCallDateService.Enabled = false;
                    if (isLastActivityCallDateService)
                    {
                        isLastActivityCallDateService = false;
                        log.Info("Thread started for LastActivityCallDate Service UWPtmrLastActivityCallDateService_Elapsed");

                        IPadDBServices objIPADDBServices = new IPadDBServices();
                        objIPADDBServices.FillLastCallActivityDate();
                    }
                    else
                    {
                        log.Info("Thread Ends for LastActivityCallDate Service UWPtmrLastActivityCallDateService_Elapsed");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("UWPtmrLastActivityCallDateService_Elapsed" + ex);
                }
                finally
                {
                    isLastActivityCallDateService = true;
                    tmrLastActivityCallDateService.Enabled = true;
                }
            }
        }
        #endregion

        #region "Timer National User SqLite Service File"
        void tmrNationalUserFileService_Elapsed(object sender, ElapsedEventArgs e)
        {
            // A & D: Thread-Safe Concurrency Control. If it returns 0, we acquired the lock.
            if (System.Threading.Interlocked.CompareExchange(ref isNationalUserFileServiceRunning, 1, 0) == 0)
            {
                Timer currentTimer = (Timer)sender;
                currentTimer.Stop(); // Stop immediately to prevent overlapping ticks

                try
                {
                    log.Info("Thread started for File Service tmrNationalUserFileService_Elapsed");

                    // E: Safe Resource Instantiation (Handled inside the helper method)
                    MakeDBFilesForNationalUser();

                    log.Info("Thread completed for File Service tmrNationalUserFileService_Elapsed");
                }
                catch (Exception ex)
                {
                    // C: Error Resilience
                    log.Error("tmrNationalUserFileService_Elapsed failed", ex);
                }
                finally
                {
                    // B: Dynamic Timer Reconfiguration - Schedule for next daily run (1:10 AM staggered)
                    try
                    {
                        // Pass 10 to schedule 10 minutes after the base time (1:10 AM)
                        DateTime nextRun = GetNextScheduledRunTime(30);
                        double msUntilNextRun = (nextRun - DateTime.Now).TotalMilliseconds;

                        currentTimer.Interval = msUntilNextRun;
                        currentTimer.Start();

                        log.Info($"Next run for National User File Service scheduled for {nextRun:yyyy-MM-dd HH:mm:ss}");
                    }
                    catch (Exception ex)
                    {
                        log.Error("Failed to reschedule tmrNationalUserFileService", ex);
                    }

                    // Always release the concurrency lock
                    System.Threading.Interlocked.Exchange(ref isNationalUserFileServiceRunning, 0);
                }
            }
            else
            {
                log.Info("Previous execution of tmrNationalUserFileService is still running. Skipping this tick.");
            }
        }
        #endregion

        #region "Timer Zonal & Regional User SqLite Service File"
        void tmrZoneRegionUserFileService_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (System.Threading.Interlocked.CompareExchange(ref isZoneRegionUserFileServiceRunning, 1, 0) == 0)
            {
                Timer currentTimer = (Timer)sender;
                currentTimer.Stop();

                try
                {
                    log.Info("Thread started for File Service tmrZoneRegionUserFileService_Elapsed");
                    MakeDBFilesForZMAndRMUser();
                    log.Info("Thread completed for File Service tmrZoneRegionUserFileService_Elapsed");
                }
                catch (Exception ex)
                {
                    log.Error("tmrZoneRegionUserFileService_Elapsed failed", ex);
                }
                finally
                {
                    // B: Dynamic Timer Reconfiguration - Schedule for next daily run (1:20 AM staggered)
                    try
                    {
                        // Pass 20 to schedule 20 minutes after the base time (1:20 AM)
                        DateTime nextRun = GetNextScheduledRunTime(10);
                        double msUntilNextRun = (nextRun - DateTime.Now).TotalMilliseconds;

                        currentTimer.Interval = msUntilNextRun;
                        currentTimer.Start();

                        log.Info($"Next run for Zone/Region User File Service scheduled for {nextRun:yyyy-MM-dd HH:mm:ss}");
                    }
                    catch (Exception ex)
                    {
                        log.Error("Failed to reschedule tmrZoneRegionUserFileService", ex);
                    }

                    System.Threading.Interlocked.Exchange(ref isZoneRegionUserFileServiceRunning, 0);
                }
            }
            else
            {
                log.Info("Previous execution of tmrZoneRegionUserFileService is still running. Skipping this tick.");
            }
        }
        #endregion

        #region "Timer Other User SqLite Service File"
        void tmrOtherUserFileService_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (System.Threading.Interlocked.CompareExchange(ref isOtherUserFileServiceRunning, 1, 0) == 0)
            {
                Timer currentTimer = (Timer)sender;
                currentTimer.Stop();

                try
                {
                    log.Info("Thread started for File Service tmrOtherUserFileService_Elapsed");
                    MakeDBFilesForOtherUser();
                    log.Info("Thread completed for File Service tmrOtherUserFileService_Elapsed");
                }
                catch (Exception ex)
                {
                    log.Error("tmrOtherUserFileService_Elapsed failed", ex);
                }
                finally
                {
                    // B: Dynamic Timer Reconfiguration - Schedule for next daily run (1:30 AM staggered)
                    try
                    {
                        // Pass 30 to schedule 30 minutes after the base time (1:30 AM)
                        DateTime nextRun = GetNextScheduledRunTime(0);
                        double msUntilNextRun = (nextRun - DateTime.Now).TotalMilliseconds;

                        currentTimer.Interval = msUntilNextRun;
                        currentTimer.Start();

                        log.Info($"Next run for Other User File Service scheduled for {nextRun:yyyy-MM-dd HH:mm:ss}");
                    }
                    catch (Exception ex)
                    {
                        log.Error("Failed to reschedule tmrOtherUserFileService", ex);
                    }

                    System.Threading.Interlocked.Exchange(ref isOtherUserFileServiceRunning, 0);
                }
            }
            else
            {
                log.Info("Previous execution of tmrOtherUserFileService is still running. Skipping this tick.");
            }
        }
        #endregion

        #region "Timer File Service Elapsed"
        void tmrNewUserFileService_Elapsed(object sender, ElapsedEventArgs e)
        {

            try
            {
                tmrNewUserileService.Enabled = false;
                if (isNewUserFileService)
                {

                    isNewUserFileService = false;
                    log.Info("Thread started for New User File Service UWPtmrNewUserFileService_Elapsed");

                    MakeNewUserFile();
                }
                else
                {
                    log.Info("Thread Ends for New User File Service UWPtmrNewUserFileService_Elapsed");
                }

            }
            catch (Exception ex)
            {
                log.Error("UWPtmrMainFileService_Elapsed" + ex);
            }
            finally
            {
                isNewUserFileService = true;
                tmrNewUserileService.Enabled = true;

            }

        }
        #endregion

        #region Timer User Sync File Delete Service
        void tmrUserSyncFileDeleteService_Elapsed(object sender, ElapsedEventArgs e)
        {
            int UserSyncFileDeleteDaysInterval = Convert.ToInt32(ConfigurationManager.AppSettings["UserSyncFileDeleteDaysInterval"]);
            try
            {
                tmrUserSyncFileDeleteService.Enabled = false;
                if (isUserSyncFileDeleteService)
                {
                    isUserSyncFileDeleteService = false;
                    new IPadDBServices().DeleteUserSyncFileService(DateTime.UtcNow.AddDays(-UserSyncFileDeleteDaysInterval));
                }
            }
            catch (Exception ex)
            {
                log.Error("tmrUserSyncFileDeleteService_Elapsed" + ex);
            }
            finally
            {
                isUserSyncFileDeleteService = true;
                tmrUserSyncFileDeleteService.Enabled = true;
            }
        }
        #endregion

        #region Timer User Cust Doc File Delete Service
        void tmrUserCustDocFileDeleteService_Elapsed(object sender, ElapsedEventArgs e)
        {
            int UserCustDocFileDeleteMinutesInterval = Convert.ToInt32(ConfigurationManager.AppSettings["UserCustDocFileDeleteMinutesInterval"]);
            try
            {
                tmrUserCustDocFileDeleteService.Enabled = false;
                if (isUserCustDocFileDeleteService)
                {
                    isUserCustDocFileDeleteService = false;
                    new IPadDBServices().DeleteUserCustDocumentsFileService(DateTime.UtcNow.AddMinutes(-UserCustDocFileDeleteMinutesInterval));
                }
            }
            catch (Exception ex)
            {
                log.Error("tmrUserCustDocFileDeleteService_Elapsed" + ex);
            }
            finally
            {
                isUserCustDocFileDeleteService = true;
                tmrUserCustDocFileDeleteService.Enabled = true;
            }
        }
        #endregion

        #region Timer SRC Zip File Make Service
        void tmrSRCZipFileDeleteService_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (isSRCZipFileDeleteService)
            {
                isSRCZipFileDeleteService = false;
                try
                {
                    // log.Error($"tmrSRCZipFileDeleteService_Elapsed Before Reset {tmrSRCZipFileDeleteService.Interval}");
                    //log.Error($"tmrSRCZipFileDeleteService_Elapsed Before Reset tmrSRCZipFileDeleteService.Interval == {TimeSpan.FromMinutes(2).TotalMilliseconds}");
                    // Reset the current timer to the 20-hour one from 2-minute one
                    if (tmrSRCZipFileDeleteService.Interval == TimeSpan.FromMinutes(2).TotalMilliseconds)
                    {
                        // Stop the current timer (either the 2-minute or the 20-hour one)
                        tmrSRCZipFileDeleteService.Stop();
                        // After the first run (2-minute delay), change the interval to 20 hours
                        tmrSRCZipFileDeleteService.Interval = TimeSpan.FromHours(20).TotalMilliseconds;
                        tmrSRCZipFileDeleteService.AutoReset = true; // Make it repeating for subsequent runs
                        // Restart the timer for the next interval (either 20 hours or if it was initially stopped after the 2-minute delay)
                        tmrSRCZipFileDeleteService.Start();
                    }
                    //log.Error($"tmrSRCZipFileDeleteService_Elapsed After Reset {tmrSRCZipFileDeleteService.Interval}");
                    // Generate the SRC ZIP file
                    new LoginService().CreateSRCZIPFile();
                }
                catch (Exception ex)
                {
                    log.Error("tmrSRCZipFileDeleteService_Elapsed" + ex);
                }
                finally
                {
                    isSRCZipFileDeleteService = true;
                }
            }
        }
        #endregion

        #region Timer New Face Sheet Notification Service
        //void tmrNewFaceSheetService_Elapsed(object sender, ElapsedEventArgs e)
        //{
        //    try
        //    {
        //        tmrNewFaceSheetService.Enabled = false;
        //        if (isNewFaceSheetService)
        //        {
        //            isNewFaceSheetService = false;

        //            DateTime dtCurrentUTC = CommonService.GetCurrentUTCTime();
        //            DateTime dtStartDate = new DateTime(1900, 1, 1);

        //            ProductAdditionalDocumentService _PADService = new ProductAdditionalDocumentService();
        //            List<ProductDocumentFaceSheetEntity> lstNewFaceSheets = _PADService.GetNewFaceSheet(dtStartDate, dtCurrentUTC, true);

        //            if (lstNewFaceSheets != null && lstNewFaceSheets.Count > 0)
        //            {
        //                LoginService _LService = new LoginService();
        //                List<UserApplicationDetail> lstUserDevices = _LService.GetUserApplicationDetails();

        //                foreach (var item in lstNewFaceSheets)
        //                {
        //                    Dictionary<string, string> lstkeys = new Dictionary<string, string>();
        //                    lstkeys.Add("ProductID", item.ProductID.ToString());

        //                    if (lstUserDevices != null && lstUserDevices.Count > 0)
        //                    {
        //                        //"A new facesheet added for Product - " +
        //                        string strMessage = ConfigurationManager.AppSettings.GetValues("FactsheetPushMessage").FirstOrDefault();
        //                        if (string.IsNullOrWhiteSpace(strMessage))
        //                        {
        //                            strMessage = "A new facesheet added for '{0}', Please sync application manually to get latest factsheet.";
        //                        }
        //                        foreach (var itemuser in lstUserDevices)
        //                        {
        //                            Pusher.SendToiOSDevice(itemuser.DeviceToken, string.Format(strMessage, item.ProductName), lstkeys);
        //                            log.Info(string.Format(string.Concat(strMessage, " for user {1}"), item.ProductID.ToString(), itemuser.UserID));
        //                        }
        //                    }
        //                    _PADService.UpdateFlagNewFaceSheet(item.ProductAdditionalDocumentID);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error("UWPtmrNewFaceSheetService_Elapsed" + ex);
        //    }
        //    finally
        //    {
        //        isNewFaceSheetService = true;
        //        tmrNewFaceSheetService.Enabled = true;
        //    }
        //}
        #endregion

        #region Timer Order History Email
        void tmrOrderHistoryEmail_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                tmrOrderHistoryEmail.Enabled = false;
                if (isrestartEmailSend)
                {

                    isrestartEmailSend = false;
                    log.Info("UWP Thread started for SendOrderHistoryEmail ");

                    OrderServices objOrderServices = new OrderServices();
                    objOrderServices.SendOrderHistoryEmail();

                }
                else
                {
                    log.Info("First UWP Thread not completed for SendOrderHistoryEmail");
                }

            }
            catch (Exception ex)
            {
                log.Error("tmrOrderHistoryEmail_Elapsed" + ex);
            }
            finally
            {
                isrestartEmailSend = true;
                tmrOrderHistoryEmail.Enabled = true;
            }
        }
        #endregion

        #region MakeDBFiles
        private void MakeDBFilesForNationalUser()
        {
            // Instantiated locally. If it doesn't implement IDisposable, we just let the Garbage Collector handle it.
            var objUserServices = new UserServices();
            var objIPADDBServices = new IPadDBServices();

            UserMaster nationalUser = objUserServices.GetActiveUsers(x => x.RoleID == 6).FirstOrDefault();
            if (nationalUser != null)
            {
                log.Info("UserId - " + nationalUser.UserID + "; Started MakeDBFilesForNationalUser");
                objIPADDBServices.MakeTrimmedDBFile(nationalUser, new DateTime(1900, 1, 1));
                log.Info("UserId - " + nationalUser.UserID + "; Completed MakeDBFilesForNationalUser");
            }
        }

        private void MakeDBFilesForZMAndRMUser()
        {
            var objUserServices = new UserServices();

            // CRITICAL: Materialize the list FIRST (.ToList()) so the database query runs once 
            // on the main thread, not concurrently across multiple threads.
            var users = objUserServices.GetActiveUsers(x => x.RoleID > 1 && x.RoleID <= 3).ToList();

            Parallel.ForEach(users, new ParallelOptions { MaxDegreeOfParallelism = 2 }, (UserMaster objUserMaster) =>
            {
                log.Info("UserId - " + objUserMaster.UserID + "; Started MakeDBFilesForZMAndRMUser");

                // CRITICAL FIX: Instantiate PER THREAD to prevent cross-thread DB context corruption
                // Even without 'using', creating a new instance here prevents cross-thread 
                // database context corruption that happens when sharing one instance.
                var threadLocalDbServices = new IPadDBServices();

                try
                {
                    threadLocalDbServices.MakeTrimmedDBFile(objUserMaster, new DateTime(1900, 1, 1));
                }
                finally
                {
                    // If your class happens to have a custom cleanup method, call it here.
                    // Otherwise, the Garbage Collector will clean it up when the thread finishes.
                }

                log.Info("UserId - " + objUserMaster.UserID + "; Completed MakeDBFilesForZMAndRMUser");
            });
        }

        private void MakeDBFilesForOtherUser()
        {
            var objUserServices = new UserServices();
            int[] tmNationalRoles = new int[] { 2, 3, 5, 6, 17 };

            // CRITICAL: Materialize the list FIRST (.ToList())
            var users = objUserServices.GetActiveUsers(x => !tmNationalRoles.Contains(x.RoleID)).ToList();

            Parallel.ForEach(users, new ParallelOptions { MaxDegreeOfParallelism = 2 }, (UserMaster objUserMaster) =>
            {
                log.Info("UserId - " + objUserMaster.UserID + "; Started MakeDBFilesForOtherUser");

                // CRITICAL FIX: Instantiate PER THREAD to prevent cross-thread corruption
                var threadLocalDbServices = new IPadDBServices();

                try
                {
                    threadLocalDbServices.MakeTrimmedDBFile(objUserMaster, new DateTime(1900, 1, 1));
                }
                finally
                {
                    // Optional: Call any explicit cleanup method if your class has one.
                }

                log.Info("UserId - " + objUserMaster.UserID + "; Completed MakeDBFilesForOtherUser");
            });
        }


        #endregion

        #region "Helper: Calculate Next Scheduled Run Time"
        private DateTime GetNextScheduledRunTime(int offsetMinutes = 0)
        {
            // Read configuration values, defaulting to 1:00 AM if missing or invalid
            int targetHour = 1;
            int targetMinute = 0;

            string hourSetting = ConfigurationManager.AppSettings["SQLLiteHour"];
            string minuteSetting = ConfigurationManager.AppSettings["SQLLiteMinute"];

            // Safely parse Hour (0-23)
            if (!string.IsNullOrWhiteSpace(hourSetting) && int.TryParse(hourSetting, out int parsedHour) && parsedHour >= 0 && parsedHour <= 23)
            {
                targetHour = parsedHour;
            }
            else
            {
                log.Warn($"SQLLiteHour is missing or invalid ('{hourSetting}'). Defaulting to 1 (1 AM).");
            }

            // Safely parse Minute (0-59)
            if (!string.IsNullOrWhiteSpace(minuteSetting) && int.TryParse(minuteSetting, out int parsedMinute) && parsedMinute >= 0 && parsedMinute <= 59)
            {
                targetMinute = parsedMinute;
            }
            else
            {
                log.Warn($"SQLLiteMinute is missing or invalid ('{minuteSetting}'). Defaulting to 0.");
            }

            DateTime now = DateTime.Now;

            // APPLY THE OFFSET: Add the staggered minutes to the base time
            DateTime nextRun = DateTime.Today.AddHours(targetHour).AddMinutes(targetMinute).AddMinutes(offsetMinutes);

            // Universal math: if current time is past the target time for today, schedule for tomorrow
            if (now >= nextRun)
            {
                nextRun = nextRun.AddDays(1);
            }

            return nextRun;
        }
        #endregion

        #region MakeNewUserFile
        public void MakeNewUserFile()
        {
            UserServices objUserServices = new UserServices();
            List<UserMaster> lstUsers = objUserServices.GetActiveUsers(x => x.UserFileName == null || x.UserFileName == string.Empty);
            if (lstUsers.Count > 0)
            {
                foreach (UserMaster objUserMaster in lstUsers)
                {
                    log.Info("UserId - " + objUserMaster.UserID + "; Started MakeDBFile for User With Null FileName");
                    IPadDBServices objIPADDBServices = new IPadDBServices();
                    objIPADDBServices.MakeTrimmedDBFile(objUserMaster, new DateTime(1900, 1, 1));
                    log.Info("UserId - " + objUserMaster.UserID + "; Completed MakeDBFile for User With Null FileName");
                }
            }

        }
        #endregion
    }
}
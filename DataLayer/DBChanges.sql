--Date 05/08/2015

Alter Table ScheduleRoutes 
Add CreatedDate DateTime not null Default [dbo].[GetCDate]()
GO


Alter Table ScheduleRoutes 
Add StartDate DateTime null 
GO


Alter Table ScheduleRoutes 
Add EndDate DateTime null 
GO
  
Alter PROCEDURE [dbo].[InsertCustomer]                               
@Mode INT = 0,                                
@AccountType INT = 0,                                
@Team INT = 0,                                
@StoreCount INT = 0,                                
@ImportedFrom INT = 0,                                
@IsExported BIT = 0,                                
                                
@CustomerName VARCHAR(500) = NULL,                                
@DistributorID varchar(500) = null,                      
@AccountResponsibility VARCHAR(250) = NULL,                                
@AccountClassification INT=0,                      
@Fax VARCHAR(100) = NULL,                                
@Phone VARCHAR(100) = NULL,                                
@EmailID VARCHAR(300) = NULL,                                
                                
@TerritoryID INT = NULL,                                
@Broker VARCHAR(500) = NULL,                                 
@AssociatedInternalSalesGuy varchar(500) = Null,    
@Buyer VARCHAR(500) = NULL,                                
@ContactName VARCHAR(200) = NULL,                                
@ContactRole VARCHAR(100) = NULL,                                
@ContactEmail VARCHAR(300) = NULL,                                
@ContactPhone VARCHAR(100) = NULL,                                
                                
@SupplyChainID BIGINT = NULL,                                
@ManagerName VARCHAR(500) = NULL,                                
@GeneralComments VARCHAR(500) = NULL,                                
                                
@DeviceCustomerID VARCHAR(200) = NULL,                                
                                
                                
@PhysicalAddress VARCHAR(1000) = NULL,                                
@PhysicalAddressCityID varchar(500) = null,                      
@PhysicalAddressStateID INT = NULL,                                
@PhysicalAddressZipCode VARCHAR(50) = NULL,                                
                                
@MailingAddress VARCHAR(1000) = NULL,                                
@MailingAddressCityID varchar(500) = null,                              
@MailingAddressStateID INT = NULL,                                
@MailingAddressZipCode VARCHAR(50) = NULL,                                
                                
@ShippingAddress VARCHAR(1000) = NULL,                                
@ShippingAddressCityID varchar(500) = null,                             
@ShippingAddressStateID INT = NULL,                                
@ShippingAddressZipCode VARCHAR(50) = NULL,                                
                                
@CreatedBy BIGINT = NULL,                                
@CustomerDocumentName VARCHAR(4000) = NULL,                            
@IsCreatePermanent  BIT=0,                            
@CustomerParentID VARCHAR(MAX) = '',                            
@CustomerId BIGINT = 0 OUTPUT,                                
@OutPutMessage VARCHAR(200) = NULL OUTPUT,                                
@DeviceDistributorCustomerID VARCHAR(200) = NULL ,                          
@SupplyChainIds varchar(max) = Null ,                
@CustomerNumber varchar(100) = null ,          
@ParentID bigint = 0,      
@Latitude Float = NULL,    
@Longitude Float = NULL,    
@Ranking varchar(5)=null,          
@IsDeleted bit,
@CustomerCreatedDate Datetime = null         
                                
AS                                
BEGIN                                
                                
  DECLARE @RegionID INT                              
  DECLARE @ZoneID INT                  
  Select  @RegionID = 0              
  Select  @ZoneID = 0                        
  Declare @SingleParentCustomerId Bigint                             
                            
  SELECT @RegionID = [dbo].[GetRegionID](@TerritoryID)                              
  SELECT @ZoneID = [dbo].[GetZoneID](@RegionID)                              
  Set @IsExported = 0  
       
                                    
    --Declare @GetPhysicalStateId int                            
    --Select @GetPhysicalStateId = IsNull(StateID,0) From CityMaster Where CityID = @PhysicalAddressCityID                            
                                
    --Declare @GetMailingAddressStateId int                            
    --Select @GetMailingAddressStateId = IsNull(StateID,0) From CityMaster Where CityID = @MailingAddressCityID                            
                                
    --Declare @GetShippingStateId int                            
    --Select @GetShippingStateId = IsNull(StateID,0) From CityMaster Where CityID = @ShippingAddressCityID                     
                                
                                
                                
Select @DistributorID = 0                                
SELECT @DistributorID = CustomerID From CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceDistributorCustomerID                                
                                
 BEGIN TRANSACTION                                
  BEGIN TRY                                
                                
IF (@Mode = 0)                                
   BEGIN                                
    IF NOT EXISTS (SELECT TOP 1                                
      *                                
     FROM CustomerMaster cm                                
     WHERE cm.DeviceCustomerID = @DeviceCustomerID)                           
    BEGIN                                
                                
                                
                                
                                
     INSERT INTO CustomerMaster (CustomerName, AccountType, DistributorID, AccountResponsibility,AccountClassification, Fax,                                
     Phone, EmailID, Team, TerritoryID,RegionID, ZoneID, [Broker],                                
     AssociatedInternalSalesGuy,Buyer, ContactName, ContactRole, ContactEmail, ContactPhone,                                
     StoreCount, SupplyChainID, ManagerName, GeneralComments, ImportedFrom,                                
     DeviceCustomerID, IsExported, PhysicalAddress, PhysicalAddressCity, PhysicalAddressStateID,                                
     PhysicalAddressZipCode, MailingAddress, MailingAddressCity, MailingAddressStateID,                                
      MailingAddressZipCode,ShippingAddress, ShippingAddressCity, ShippingAddressStateID,                                
       ShippingAddressZipCode, CreatedDate,CreatedBy, UpdatedBy,DeviceDistributorCustomerID,isCreatePermanent,Ranking,IsDeleted,Longitude,Latitude)                                
      VALUES (@CustomerName, @AccountType, @ParentID, @AccountResponsibility,@AccountClassification,@Fax,                                 
      @Phone, @EmailID, @Team, @TerritoryID, @RegionID, @ZoneID, @Broker, @AssociatedInternalSalesGuy,@Buyer                              
      ,@ContactName, @ContactRole, @ContactEmail, @ContactPhone, @StoreCount,                                
       @SupplyChainID, @ManagerName, @GeneralComments, @ImportedFrom, @DeviceCustomerID,                                 
       @IsExported, @PhysicalAddress, @PhysicalAddressCityID, @PhysicalAddressStateID,                                
        @PhysicalAddressZipCode, @MailingAddress, @MailingAddressCityID, @MailingAddressStateID,                                
         @MailingAddressZipCode, @ShippingAddress, @ShippingAddressCityID, @ShippingAddressStateID,                                
          @ShippingAddressZipCode, @CustomerCreatedDate, @CreatedBy,@CreatedBy,@DeviceDistributorCustomerID,@IsCreatePermanent,@Ranking,@IsDeleted,@Longitude,@Latitude)                                
                                
                                
     SELECT                                
      @CustomerId = SCOPE_IDENTITY()                             
                               
                             Update CustomerMaster Set DeviceCustomerID = CAST(CustomerID as varchar)  where DeviceCustomerID is null Or Len(DeviceCustomerID) = 0                    
--Update CustomerMaster Set CustomerNumber = CAST(CustomerID as varchar)  where CustomerNumber is null Or Len(CustomerNumber) = 0                                          
                     
                              
  --Set @CustomerParentID = '2,3'                               
  If(LEN(@SupplyChainIds) > 0)                          
  Begin                            
  Declare c1 Cursor Read_only                                 
  For              
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                                
  Open c1                                
  Fetch Next From c1 Into @SingleParentCustomerId                                
                                  
  While @@FETCH_STATUS = 0                             
  Begin                               
                                
  INSERT INTO dbo.[Supply_Chain]                              
          ( CustomerID ,                              
            CustomerParentID ,                              
            CreateDate ,                
            UpdateDate                              
          )                              
  VALUES  ( @CustomerId ,                            
            @SingleParentCustomerId ,                            
            [dbo].[GetCDate]() ,                            
           [dbo].[GetCDate]()                             
          )                             
                                        
  Fetch Next From c1 Into @SingleParentCustomerId                                
  End                                
  Close C1                                
  Deallocate C1                            
  End                                
     --INSERT INTO  dbo.AccountClassificationTypeMaster                               
     --        ( AccountClassificationName,                            
     --         UpdateDate)                              
     --VALUES  (@AccountClassification,                             
     --         [dbo].[GetCDate]() )                              
     --IF (LEN(@CustomerDocumentName) > 0)                                
     --BEGIN                                
     -- DECLARE @FileName VARCHAR(200)                                
     -- DECLARE C1 CURSOR READ_ONLY FOR                         
     -- SELECT                                
     --  items                                
     -- FROM [dbo].fnSplitString(@CustomerDocumentName, ',')                                
                                
     -- OPEN C1                                
     -- FETCH NEXT FROM C1 INTO @FileName                                
     -- WHILE @@fetch_status = 0                                
     -- BEGIN                                
     --  IF (LEN(@FileName) > 0  AND NOT EXISTS(SELECT TOP 1 CustomerDocumentID FROM CustomerDocument   WHERE CustomerID = @CustomerId AND OriginalFileName = @FileName))                                
     --  BEGIN                                
     --   INSERT INTO CustomerDocument (CustomerID, OriginalFileName, CustomerDocumentPath, ImportedFrom,                                
     --   IsExported, CreateDateTime)                                
     --    VALUES (@CustomerId, @FileName, @FileName, 3, 0, [dbo].[GetCDate]())                                
     --  END                                
     --  FETCH NEXT FROM C1 INTO @FileName                                
     -- END                                
     -- CLOSE C1                                
     -- DEALLOCATE C1                                
     --END                                
                          
     SELECT @OutPutMessage = 'Success'                                
    END                                
    ELSE                                
    BEGIN                                
     SELECT                            
      @OutPutMessage = ' Error : Customer With Same Device Customer ID already Exists '                                
    END                                
   END                                
ELSE IF(@Mode = 1)                                
   BEGIN                                
                                   
                               
    IF EXISTS (SELECT TOP 1                  
      *                                
     FROM CustomerMaster cm                                
     WHERE cm.DeviceCustomerID = @DeviceCustomerID)                                
    BEGIN                                
                                
    --                                
    UPDATE CustomerMaster SET CustomerName = @CustomerName,                             
    AccountType = @AccountType,DistributorID = @ParentID,                           AccountResponsibility = @AccountResponsibility,                                
    AccountClassification=@AccountClassification,                              
    Fax = @Fax,                                
    Phone = @Phone,EmailID = @EmailID,Team = @Team,                                
    TerritoryID = @TerritoryID,[Broker] = @Broker,                                
    Buyer=@Buyer,                              
    ContactName = @ContactName,ContactRole = @ContactRole,                                
    ContactEmail  = @ContactEmail, ContactPhone = @ContactPhone,                                
    StoreCount = @StoreCount, SupplyChainID = @SupplyChainID,                                
    ManagerName = @ManagerName,GeneralComments = @GeneralComments,           
    --ImportedFrom = @ImportedFrom,                                
    --DeviceCustomerID = @DeviceCustomerID                                
    --IsExported = @IsExported,                              
    PhysicalAddress = @PhysicalAddress,                                
    PhysicalAddressCity = @PhysicalAddressCityID, PhysicalAddressStateID = @PhysicalAddressStateID,                                
    PhysicalAddressZipCode = @PhysicalAddressZipCode,MailingAddress = @MailingAddress,                                
    MailingAddressCity = @MailingAddressCityID, MailingAddressStateID = @MailingAddressStateID,                                
    MailingAddressZipCode = @MailingAddressZipCode,ShippingAddress = @ShippingAddress,                                
    ShippingAddressCity = @ShippingAddressCityID,ShippingAddressStateID = @ShippingAddressStateID,                                
    ShippingAddressZipCode = @ShippingAddressZipCode,UpdatedDate = [dbo].[GetCDate](),                                
    DeviceDistributorCustomerID = @DeviceDistributorCustomerID,                                
    UpdatedBy = @CreatedBy,                            
    isCreatePermanent=@IsCreatePermanent,          
    Ranking=@Ranking,          
    IsDeleted =@IsDeleted       ,    
    Latitude = @Latitude ,    
    Longitude = @Longitude ,  
    IsExported =  0  
    WHERE DeviceCustomerID = @DeviceCustomerID                                
                     
   Update CustomerMaster Set DeviceCustomerID = CAST(CustomerID as varchar)  where DeviceCustomerID is null Or Len(DeviceCustomerID) = 0                    
--Update CustomerMaster Set CustomerNumber = CAST(CustomerID as varchar)  where CustomerNumber is null Or Len(CustomerNumber) = 0                                          
                             
    SELECT @OutPutMessage = 'Success'                                
    SELECT @CustomerId = CustomerID From CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerID                     
     --Added by shanil because need to send Supply_chain to sugar when ay customer update from ipad  
  Update Supply_Chain set UpdateDate = dbo.GetCDate() where  CustomerID=@CustomerId                            
    --                                
    --                              
    --UPDATE dbo.AccountClassificationTypeMaster SET AccountClassificationName = @AccountClassification                              
                              
   If(LEN(@SupplyChainIds) > 0)                          
  Begin                            
  Declare c1 Cursor Read_only                                 
  For                                
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                                
  Open c1                                
  Fetch Next From c1 Into @SingleParentCustomerId                                
                                  
  While @@FETCH_STATUS = 0                                
  Begin                               
                                
 if not exists( select top 1 * from supply_chain where CustomerID=@CustomerId and CustomerParentID=@SingleParentCustomerId)                            
                             
 begin                            
  INSERT INTO dbo.[Supply_Chain]                              
          ( CustomerID ,                              
            CustomerParentID ,                              
            CreateDate ,                              
            UpdateDate                              
          )                              
  VALUES  ( @CustomerId ,         
            @SingleParentCustomerId ,                            
            [dbo].[GetCDate]() ,                            
           [dbo].[GetCDate]()                             
          )                             
                                        
 end                            
                                        
  Fetch Next From c1 Into @SingleParentCustomerId                                
  End                                
  Close C1                                
  Deallocate C1                            
    End                                   
                   
     IF (LEN(@CustomerDocumentName) > 0)                                
     BEGIN                                
      DECLARE @FileNameEdit VARCHAR(200)                                
      DECLARE C1 CURSOR READ_ONLY FOR                                
      SELECT                                
       items                                
      FROM [dbo].fnSplitString(@CustomerDocumentName, ',')                                
                                
      OPEN C1                                
      FETCH NEXT FROM C1 INTO @FileNameEdit           
      WHILE @@fetch_status = 0                                
      BEGIN                                
     --  IF (LEN(@FileNameEdit) > 0 AND NOT EXISTS(SELECT TOP 1 CustomerDocumentID FROM CustomerDocument   WHERE CustomerID = @CustomerId AND OriginalFileName = @FileNameEdit))                                
     --  BEGIN                                
        INSERT INTO CustomerDocument (CustomerID, OriginalFileName, CustomerDocumentPath, ImportedFrom,                                
        IsExported, CreateDateTime)                                
         VALUES (@CustomerId, @FileNameEdit, @FileNameEdit, @ImportedFrom, 0, [dbo].[GetCDate]())                                
     --  END                                
       FETCH NEXT FROM C1 INTO @FileNameEdit                                
      END                              
      CLOSE C1                                
      DEALLOCATE C1                                
     END                                
                                     
    END                                
    ELSE                                
    BEGIN                                
    SELECT                                
      @OutPutMessage = ' Error : Customer With Device Customer ID Not Exists '                                
                                    
    END                                
                                    
                                   
   END                                
  COMMIT TRANSACTION                                
 END TRY                            
 BEGIN CATCH                                
  SELECT                                
   @OutPutMessage =  ERROR_MESSAGE()                                 
  ROLLBACK TRANSACTION                                
 END CATCH                                
                                
END   
GO
 
    
Alter PROCEDURE [dbo].[AddCallActivity]       
@Mode INT = 0,              
@DeviceCallActivityID VARCHAR(250) = NULL,              
@DeviceCustomerID VARCHAR(250) = NULL,              
@UserId BIGINT = 0,              
@CallDate DATETIME = NULL,              
@ActivityType varchar(500) = Null,            
@IsThisFromYourList BIT = 0,              
@GratisProductUsed VARCHAR(2500) = NULL,              
@CarSalesSold VARCHAR(2500) = NULL,              
@Amount DECIMAL(18, 2) = 0,              
@Objective VARCHAR(1000) = NULL,              
@Result VARCHAR(MAX) = NULL,              
@Comments VARCHAR(2500) = NULL,              
@ImportedFrom INT = 0,              
@CallActivityId BIGINT = 0 OUTPUT,              
@OutPutMessage VARCHAR(250) = NULL OUTPUT,            
@OrderId  varchar(250 ) = null ,
@CreateDateTime Datetime = null     
AS              
BEGIN              
      declare @MyOrderId  bigint =0        
 BEGIN TRANSACTION              
  BEGIN TRY              
              
   DECLARE @CustomerId BIGINT              
   SELECT              
    @CustomerId = 0              
   SELECT              
    @CustomerId = CustomerID              
   FROM CustomerMaster cm              
   WHERE cm.DeviceCustomerID = @DeviceCustomerID              
              
      select top 1 @MyOrderId  = orderid From ordermaster where deviceorderid = [dbo].[TRIM](@OrderId)      
              
      set @MyOrderId  = isnull(@MyOrderId,0)        
              
   --IF (@CustomerId <> 0)              
   --BEGIN              
    IF (@Mode = 0)              
    BEGIN              
     IF NOT EXISTS (SELECT TOP 1              
       CallActivityId              
      FROM CallActivity              
      WHERE DeviceCallActivityID = @DeviceCallActivityID)              
     BEGIN              
              
      INSERT INTO CallActivity (DeviceCallActivityID, DeviceCustomerID, CustomerID, UserId, CallDate, ActivityType,              
      IsThisFromYourList, GratisProductUsed, CarSalesSold, Amount, Objective,              
      Result, Comments, ImportedFrom, IsExported, CreateDate,              
      UpdateDate,OrderId)              
       VALUES (@DeviceCallActivityID, @DeviceCustomerID, @CustomerId, @UserId, @CallDate, @ActivityType, @IsThisFromYourList,            
        @GratisProductUsed, @CarSalesSold, @Amount, @Objective, @Result, @Comments, @ImportedFrom, 0,             
        @CreateDateTime, [dbo].[GetCDate](),@MyOrderId)              
              
      SELECT              
       @CallActivityId = SCOPE_IDENTITY()         
               
       Update CallActivity Set DeviceCallActivityID = CAST(CallActivityId as varchar)  where DeviceCallActivityID is null Or Len(DeviceCallActivityID) = 0            
                    
      SELECT              
       @OutPutMessage = 'Success'              
     END              
     ELSE              
     BEGIN              
      SELECT              
       @OutPutMessage = 'Same Call Activity With Same Device Call Activity ID already Exists.'              
     END              
    END              
    ELSE              
    BEGIN              
     IF EXISTS (SELECT TOP 1              
       CallActivityId              
      FROM CallActivity              
      WHERE DeviceCallActivityID = @DeviceCallActivityID)              
     BEGIN              
              
              
      UPDATE CallActivity              
      SET DeviceCustomerID = @DeviceCustomerID,              
       ActivityType = @ActivityType,              
       IsThisFromYourList = @IsThisFromYourList,              
       GratisProductUsed = @GratisProductUsed,              
       CarSalesSold = @CarSalesSold,              
       Amount = @Amount,              
       Objective = @Objective,              
       Result = @Result,              
       Comments = @Comments,              
       UpdateDate = [dbo].[GetCDate](),              
       CustomerID = @CustomerId ,    
       CallDate= @CallDate ,  
       IsExported = 0    
      WHERE DeviceCallActivityID = @DeviceCallActivityID           
              
              
      Update CallActivity Set DeviceCallActivityID = CAST(CallActivityId as varchar)  where DeviceCallActivityID is null Or Len(DeviceCallActivityID) = 0           
                  SELECT              
       @OutPutMessage = 'Success'              
     END              
     ELSE              
     BEGIN              
      SELECT              
       @OutPutMessage = 'Wrong Decive Customer Call Activity ID'              
     END              
    END              
   --END              
   --ELSE              
   --BEGIN              
   -- SELECT              
   --  @OutPutMessage = 'Wrong Decive Customer ID'          
   --END              
  COMMIT TRANSACTION              
 END TRY              
 BEGIN CATCH              
  SELECT              
   @OutPutMessage = ERROR_MESSAGE()              
  ROLLBACK TRANSACTION              
 END CATCH              
END   
 
GO
         
-- INSERT INTO dbo.ScheduleRoutes                       
--         ( RouteName,UserID,RouteDescription,PlannedDate,HouseNumber,StreetName,City,ZipCode,                      
--           Latitude,Longitude,AddressName,RouteType,UpdateDate                      
--         )                      
-- VALUES  ( '123sas',1,'123',getdate(),'123','123','123',            
--          '123','123','123','123','123',null               
--         )             
--Select * From UserMaster    
                     
            
--Exec [InsertSceduleRoute] 'route1',1,'123',null,'123',            
--      '123','city name', 'zip code','123','123',            
--      '123','route type',null,'1,2,4','123newedsdw','',0      
        
        
--      Update      dbo.ScheduleRoutes  Set  RouteName = '123' Where RouteID = 17638  
            
Alter PROCEDURE [dbo].[InsertSceduleRoute]                        
@RouteName    VARCHAR(250)='',                        
@UserID BIGINT = NULL,                        
@RouteDescription VARCHAR(5000)='',                        
@Plannedate DATETIME=NULL,                        
@HouseNumber VARCHAR(500)='',                        
@StreetName VARCHAR(1000)='',                        
@CityID varchar(200) =  Null,                  
@ZipCode VARCHAR(50),                        
@Latitude VARCHAR(50)='',                         
@Longitude  VARCHAR(50)='',                        
@ADDRESSName VARCHAR(500)='',                        
@RouteType VARCHAR(250)='',                        
@UpdateDate DATETIME=NULL,                        
@CustomerID VARCHAR(max) = '',               
@DeviceRouteID varchar(250) ='',                       
@OutPutMessage VARCHAR(200) = NULL OUTPUT,                        
@RouteID BIGINT = 0 OUTPUT ,  
@CreateDateTime DateTime = null,
@StartDateTime DateTime = null,
@EndDateTime DateTime = null
AS                        
BEGIN                        
                      
 BEGIN TRANSACTION                        
  BEGIN TRY             
              
        Print @DeviceRouteID           
 IF  EXISTS (SELECT TOP 1                
     1                       
     FROM dbo.ScheduleRoutes WHERE DeviceRouteID =@DeviceRouteID)               
                  
   BEGIN          
      Print '3'              
   SELECT @RouteID = RouteID from dbo.ScheduleRoutes  where DeviceRouteID =@DeviceRouteID            
   Print cast(@RouteID as varchar)    
     UPDATE  dbo.ScheduleRoutes  SET               
        RouteName = @RouteName,              
        UserID=@UserID,              
        RouteDescription=@RouteDescription,              
        PlannedDate=@Plannedate,              
        HouseNumber=@HouseNumber,              
        StreetName=@StreetName,              
        City=@CityID,              
        ZipCode=@ZipCode,                        
        Latitude=@Latitude,              
        Longitude=@Longitude,              
        AddressName=@ADDRESSName,              
        RouteType=@RouteType,              
        UpdateDate=[dbo].[GetCDate](),
        StartDate = @StartDateTime,
         EndDate =  @EndDateTime          
        where  RouteID = @RouteID    
                     
             if  exists( select top 1 * from RouteStations where RouteId=@RouteID)               
            begin             
       Delete from RouteStations where RouteId=@RouteID                  
            end             
                     
        If(LEN(@CustomerID) > 0)                              
        begin            
          Declare @SingleupdateCustomerId Bigint               
           --Set @CustromerID = '2,3'                     
           Declare c1 Cursor Read_only                         
           For                        
           Select items From [dbo].[fnSplitString] (@CustomerID,',')                        
           Open c1                        
           Fetch Next From c1 Into @SingleupdateCustomerId                                  
           While @@FETCH_STATUS = 0              
                                 
     Begin       
       Insert Into RouteStations (RouteId,UserID,CustomerID)                      
       values(@RouteID,@UserID,@SingleupdateCustomerId)               
                                
      Fetch Next From c1 Into @SingleupdateCustomerId                        
      End                        
               Close C1                        
               Deallocate C1                        
       end                
      SELECT @OutPutMessage = 'Success'              
                          
               
    END           
        
 IF NOT EXISTS (SELECT TOP 1 *                    
       FROM dbo.ScheduleRoutes WHERE DeviceRouteID =@DeviceRouteID)                         
     BEGIN             
     Print '1'               
   INSERT INTO dbo.ScheduleRoutes                         
     ( RouteName,UserID,RouteDescription,PlannedDate,HouseNumber,StreetName,City,ZipCode,                        
       Latitude,Longitude,AddressName,RouteType,UpdateDate,DeviceRouteID ,IsDeleted ,   CreatedDate,StartDate,EndDate                 
     )                        
   VALUES  ( @RouteName,@UserID,@RouteDescription,[dbo].[GetCDate](),@HouseNumber,@StreetName,@CityID,                        
      @ZipCode,@Latitude,@Longitude,@ADDRESSName,@RouteType,[dbo].[GetCDate](),@DeviceRouteID ,0 ,  @CreateDateTime,
        @StartDateTime,   @EndDateTime            
     )         
     Print '12'                         
      SELECT                         
      @RouteID = SCOPE_IDENTITY()         
      Print   @RouteID          
       If(LEN(@CustomerID) > 0)                              
    begin               
     Declare @SingleCustomerId Bigint               
     --Set @CustromerID = '2,3'                     
       Declare c1 Cursor Read_only                         
       For                        
       Select items From [dbo].[fnSplitString] (@CustomerID,',')                        
       Open c1                        
       Fetch Next From c1 Into @SingleCustomerId                        
                                     
       While @@FETCH_STATUS = 0                        
       Begin                       
        Insert Into RouteStations (RouteId,UserID,CustomerID)                      
        values(@RouteID,@UserID,@SingleCustomerId)                      
                                             
        Fetch Next From c1 Into @SingleCustomerId                        
      End                        
        Close C1                        
        Deallocate C1                  
     end              
     SELECT @OutPutMessage = 'Success'                
                   
    END              
               
ELSE               
              
        Print '2'               
                             
  COMMIT TRANSACTION                        
 END TRY                        
 BEGIN CATCH                        
  SELECT                        
   @OutPutMessage = ERROR_MESSAGE()                        
  ROLLBACK TRANSACTION                        
 END CATCH                        
                         
END   
GO
   
       
Alter PROCEDURE [dbo].[AddOrder]                                                      
 @CustomerComment VARCHAR(1000) =  Null,                                                      
 @CustomerDeviceDistributorID VARCHAR(500)= Null,                                                      
 @DeviceCustomerId VARCHAR(250) = NULL,                                                      
 @CustomerShippingCityID varchar(500) = null,                                
 @CustomerShippingZipCode VARCHAR(50) = NULL,                                                      
 @CustomerSignatureFileName VARCHAR(250) = NULL,                                                      
 @CustomStatement VARCHAR(1000) = NULL,                                                      
 @DeviseOrderID VARCHAR(250) = NULL,                                                      
 @OrderEmailReceipients VARCHAR(500) = NULL,                                                      
 @OrderAddress VARCHAR(1000) = NULL,                                                      
 @OrderCityID varchar(500) = null,                                
 @OrderZipCode VARCHAR(50) = NULL,                                                      
 @PreBookShipDate DATETIME = NULL,                                                      
 @RepublicSalesRepositoty VARCHAR(250) = NULL,                                                      
 @RetailerLicense VARCHAR(1000) = NULL,                                                      
 @RetailerSalesTaxCertificate VARCHAR(250) = NULL,                                                      
 @SalesType INT = 0,                                                      
 @ImportedFrom INT = 0,                                                      
 @IsOrderEmailSent BIT = 0,                                                      
 @IsOrderConfirmed BIT = 0,                                                      
 @CreatedBy BIGINT = 0,                                                      
 @UpdateBy BIGINT = 0,                                                      
 @OrderId BIGINT = 0 OUTPUT,                                                      
 @OutputMessage VARCHAR(500) = Null OUTPUT,                                                
 @CustomerName VARCHAR(500) = NULL,                                              
 @SellerName VARCHAR(500) = NULL,                                              
 @SellerRepTobaccoPermitNo VARCHAR(500) = null  ,                                            
 @OrderDetails VARCHAR(MAX) = null ,                                          
 @CustomerSignatureFilePath VARCHAR(250) = null ,                                        
 @OpenOrderstatus BIT=null,                                         
 @InvoiceNumber VARCHAR(50)='',                                        
 @OrderNumber VARCHAR(50)='',                                        
 @OrderStateId INT = 0,                                      
 @CustomerShippingStateID INT = 0,                                      
 @StateTobaccoLicense varchar(250) = '' ,                      
 @OrderDate DATETIME = NULL ,                    
 @ParentID bigint = 0,    
 @GrandTotal Decimal(18,2) = 0  ,
 @CreateDateTime Datetime = null                   
AS                                                      
BEGIN                                                      
                                                      
BEGIN TRANSACTION                                                          
  BEGIN TRY                                                         
                                                        
                                                   
  --DistributorDirectCustomer = 1,                                                  
  --InDirectCustomer = 2                                                  
                                                                   
 --SELECT * FROM CustomerMaster cm WHERE cm.AccountType = 2                                                  
                                          
DECLARE @TerritoryID Int                  
DECLARE @RegionID INT                                          
DECLARE @ZoneID INT            
                                
                                
                                          
Select @TerritoryID = 0            
Select @RegionID  = 0                          
Select @ZoneID  = 0                          
                                      
SELECT @TerritoryID = isnull(cm.TerritoryID,0) From CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerId                                        
SELECT @RegionID = [dbo].[GetRegionID](@TerritoryID)                                          
SELECT @ZoneID = [dbo].[GetZoneID](@RegionID)                                          
              
If(@RegionID is null)          
Begin          
 Set @RegionID = 0          
End                                            
          
If(@ZoneID is null)          
Begin          
 Set @ZoneID = 0          
End                                            
          
                                               
DECLARE @IsValid BIT                                                  
Select @IsValid  = 1                                                  
                                                  
Declare @AccountType Int                                                  
DECLARE @CustomerID BIGINT                                                     
DECLARE @DeviceDistributorID VARCHAR(200)                                                
SELECT @CustomerID = CustomerID, @AccountType = AccountType FROM CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerId                                                      
                                                      
                                                      
SELECT @DeviceDistributorID = cm.DeviceDistributorCustomerID FROM CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerId                                   
                                                  
DECLARE @DistributorID BIGINT                                                      
SELECT @DistributorID = 0                                                  
SELECT @DistributorID = CustomerID FROM CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceDistributorID                                                      
                                                   
--IF(@CustomerDeviceDistributorID IS NULL)                                                  
--BEGIN                                                  
--  SELECT @CustomerDeviceDistributorID = DeviceCustomerID From CustomerMaster cm WHERE cm.DeviceDistributorCustomerID = @DeviceDistributorID                                                  
--END                                                  
                                                       
--IF(@AccountType = 2 And @ParentID = 0)                                                  
--BEGIN                                                  
--  SELECT @OutputMessage = 'In case of Indirect Customer - Supplier id is required'                                                   
--  Select @IsValid  = 0                                                  
                                                    
                                                    
--END                                                  
--ELSE                                                  
--Begin            
        
--If (@OpenOrderstatus is null)        
--Begin        
-- Set @OpenOrderstatus = 0        
--End        
                                               
  INSERT INTO OrderMaster (CustomerID,CustomerDistributorID, CustomerDeviceDistributorID,DeviceOrderID,DeviceCustomerID,                                                      
  SalesType,ImportedFrom, OrderAddress, OrderCityId, OrderZipCode,                                                      
  RetailerLicense, RetailerSalesTaxCertificate, RepublicSalesRepository, CustomStatement, EmailRecipients,                                                      
  IsOrderEmailSent,IsOrderConfirmed,CreatedDate,CreatedBy,UpdatedDate,                                                      
  UpdatedBy,PrebookShipDate,CustomerName ,SellerName ,SellerRepTobaccoPermitNo, CustomerSignatureFilePath,                                        
  ZoneID, RegionID, TerritoryID,OpenOrderstatus,InvoiceNumber,OrderNumber ,OrderStateId,                                   
  CustomerShippingStateID, StateTobaccoLicense,  CustomerShippingCityID,CustomerComment,    
  CustomerShippingZipCode,OrderDate, GrandTotal , IsExported                               
  )                               
  VALUES(@CustomerID,@ParentID,@DeviceDistributorID,@DeviseOrderID,@DeviceCustomerId,                                                      
  @SalesType,@ImportedFrom,@OrderAddress, @OrderCityID, @OrderZipCode,                                                      
  @RetailerLicense, @RetailerSalesTaxCertificate, @RepublicSalesRepositoty, @CustomStatement,@OrderEmailReceipients,                                                      
  @IsOrderEmailSent,@IsOrderConfirmed, @CreateDateTime,@CreatedBy,[dbo].[GetCDate](),                                                      
  @UpdateBy,@PreBookShipDate,@CustomerName , @SellerName,  @SellerRepTobaccoPermitNo ,@CustomerSignatureFilePath,                                        
   @ZoneID,@RegionID,@TerritoryID,@OpenOrderstatus,@InvoiceNumber,@OrderNumber  ,@OrderStateId ,                                  
  @CustomerShippingStateID, @StateTobaccoLicense,@CustomerShippingCityID,@CustomerComment ,    
  @CustomerShippingZipCode,@OrderDate, @GrandTotal,0                      
  )                                                      
                                                        
   SELECT @OrderId = SCOPE_IDENTITY()                                                          
                                               
                                               
                                               
                                            
IF (LEN(@OrderDetails) > 0)                                            
BEGIN                                        
 DECLARE @SingleOrder VARCHAR(200)                                            
 DECLARE C1 CURSOR READ_ONLY FOR                                            
 SELECT                                            
  items                                            
 FROM [dbo].fnSplitString(@OrderDetails, '|')                                            
                                            
 OPEN C1                                            
 FETCH NEXT FROM C1 INTO @SingleOrder                                            
 WHILE @@fetch_status = 0                                            
 BEGIN                                            
                                            
  DECLARE @CategoryIdOrder BIGINT                                            
  DECLARE @BrandStyleIdOrder BIGINT                                            
  DECLARE @ProductIdOrder BIGINT                                            
  DECLARE @QuantityOrder INT                                            
  DECLARE @PriceOrder DECIMAL(18, 2)                                            
  DECLARE @Units varchar(10)        
  DECLARE @CounterOrder Int                                       
  SET @CounterOrder = 0                                            
                                              
  DECLARE @SingleItem VARCHAR(200)                                            
  DECLARE C2 CURSOR READ_ONLY FOR                                            
  SELECT                                            
   items                                            
  FROM [dbo].fnSplitString(@SingleOrder, ',')                                            
                                            
  OPEN C2                                            
  FETCH NEXT FROM C2 INTO @SingleItem                                            
  WHILE @@fetch_status = 0                    
  BEGIN                                            
   IF(@CounterOrder = 0)                                            
   BEGIN                                            
    SET @CategoryIdOrder = Cast(@SingleItem as Bigint)                                            
   END                                            
   ELSE IF(@CounterOrder = 1)                                            
   BEGIN                                            
    SET @BrandStyleIdOrder = Cast(@SingleItem as Bigint)                                            
   END                                            
   ELSE IF(@CounterOrder = 2)                                            
   BEGIN                                            
    SET @ProductIdOrder = Cast(@SingleItem as Bigint)                                            
   END                 ELSE IF(@CounterOrder = 3)                                            
   BEGIN                                            
    SET @QuantityOrder = Cast(@SingleItem as Int)                                            
   END              
   ELSE IF(@CounterOrder = 4)             
   BEGIN                                            
    SET @PriceOrder = Cast(@SingleItem as DECIMAL(18,2))                                            
   End                  
   ELSE IF(@CounterOrder = 5)                                            
   BEGIN                                            
    SET @Units = Cast(@SingleItem as varchar(10))                                            
   End                  
           
                                              
   SET @CounterOrder = @CounterOrder + 1                                            
   --PRINT CAST(@Counter AS VARCHAR)                                            
   --PRINT @SingleItem                 
   FETCH NEXT FROM C2 INTO @SingleItem                                            
  END                                            
  CLOSE C2                                            
  DEALLOCATE C2                                            
  PRINT 'catid' + CAST(@CategoryIdOrder AS VARCHAR)                                            
   PRINT 'brandid' + CAST(@BrandStyleIdOrder AS VARCHAR)                          
   PRINT 'producitd' + CAST(@ProductIdOrder AS VARCHAR)                                            
   PRINT 'Quantity' + CAST(@QuantityOrder AS VARCHAR)                                            
   PRINT 'Price' + CAST(@PriceOrder AS VARCHAR)                                            
   PRINT ('--')                                            
  --PRINT CAST(@CategoryId AS VARCHAR)                                            
            Select @CategoryIdOrder = Isnull(CatID,0) From ProductMaster Where ProductID = @ProductIdOrder                                     
  Select @BrandStyleIdOrder = Isnull(BrandID,0) From ProductMaster Where ProductID = @ProductIdOrder                                     
                    
  Declare @StyleId Bigint = 0                  
  Select @StyleId = Isnull(StyleID,0) From ProductMaster Where ProductID = @ProductIdOrder                   
                     
  INSERT Into OrderDetail(OrderId,CategoryID,BrandIStyleID,StyleID,ProductID,Quantity,                                                
 Price,CreatedDate,UpdatedDate,Units) values (@OrderId,@CategoryIdOrder,@BrandStyleIdOrder,@StyleId,@ProductIdOrder,@QuantityOrder,                                                
 @PriceOrder,[dbo].[GetCDate](),[dbo].[GetCDate](),@Units)                                           
                                              
   DECLARE @ProductID BIGINT=0                                        
 SET @ProductID=@ProductIdOrder                                        
   DECLARE @LastDistributionRecordDate DATETIME=NULL                                        
   DECLARE @CustomerDistributerID BIGINT = 0                                        
    SELECT @CustomerDistributerID = DistributorID FROM CustomerMaster cm WHERE cm.DeviceDistributorCustomerID = @DeviceDistributorID                                            
                          
                          
                          
   IF(@CustomerID != 0 And @AccountType = 2)                                        
    BEGIN                                        
  IF (NOT EXISTS(SELECT TOP 1 LastDistributionRecordDate FROM CustomerProduct WHERE  CustomerID=@CustomerID AND ProductID=@ProductID))                     
  BEGIN                                         
   INSERT INTO CustomerProduct(CustomerID, ProductID, LastDistributionRecordDate,UpdateDate)                                         
   VALUES(@CustomerID, @ProductID, @OrderDate,[dbo].[GetCDate]())                                         
  END                                         
  ELSE                                         
  BEGIN                                         
   SET @LastDistributionRecordDate=(SELECT TOP 1 LastDistributionRecordDate FROM CustomerProduct WHERE CustomerID=@CustomerID AND ProductID=@ProductID)                                        
   UPDATE  CustomerProduct                                    
   SET LastDistributionRecordDate = @LastDistributionRecordDate,                                        
    CustomerID=@CustomerID,                                        
    ProductID=@ProductID,                                        
    UpdateDate=[dbo].[GetCDate]()            
   WHERE CustomerID=@CustomerID                                        
  END                                           
    END                                        
                                            
                                                  
  FETCH NEXT FROM C1 INTO @SingleOrder                                            
 END                                           
 CLOSE C1                                            
 DEALLOCATE C1                                            
END                                            
 --  Update ordermaster set GrandTotal = (select sum(isnull(Quantity,0)*isnull(Price,0)) from orderdetail where orderid=@OrderId)                          
 --where orderid=@OrderId      
     
                            
   SELECT @OutputMessage = 'success'                                                    
   SELECT @CustomerName  = CustomerName FROM CustomerMaster cm  WHERE cm.CustomerID = @CustomerID                                                
--End                                                    
COMMIT TRANSACTION                                                         
END TRY                                                          
BEGIN CATCH                                                          
SELECT @OutputMessage = ERROR_MESSAGE()                                              
                                                     
    ROLLBACK TRANSACTION                                                          
                                              
END CATCH                                                          
END   
GO

  
          
Alter PROCEDURE [dbo].[INSERTSugarCustomerNew]          
          
@Mode INT = 0,                  
@AccountType INT = 0,                  
@Team INT = 0,                  
@StoreCount INT = 0,                  
@ImportedFrom INT = 0,                  
@IsExported BIT = 0,                   
@CustomerName VARCHAR(500) = NULL,                  
@DistributorID BIGINT = NULL,                  
@AccountResponsibility VARCHAR(250) = NULL,                  
@AccountClassification int = 0,        
@Fax VARCHAR(100) = NULL,                  
@Phone VARCHAR(100) = NULL,                  
@EmailID VARCHAR(300) = NULL,                 
@CrmTerritoryID VARCHAR(40) = NULL,                  
@Broker VARCHAR(500) = NULL,                   
@AssociatedInternalSalesGuy BIGINT = NULL,                 
@Buyer VARCHAR(500) = NULL,                  
@ContactName VARCHAR(200) = NULL,                  
@ContactRole VARCHAR(100) = NULL,                  
@ContactEmail VARCHAR(300) = NULL,                  
@ContactPhone VARCHAR(100) = NULL,                 
@SupplyChainID BIGINT = NULL,                  
@ManagerName VARCHAR(500) = NULL,                  
@GeneralComments VARCHAR(500) = NULL,              
@PhysicalAddress VARCHAR(1000) = NULL,                  
@PhysicalAddressCity NVARCHAR(50) = NULL,                  
@PhysicalAddressStateID INT = NULL,                  
@PhysicalAddressZipCode VARCHAR(50) = NULL,               
@MailingAddress VARCHAR(1000) = NULL,                  
@MailingAddressCity NVARCHAR(50) = NULL,                  
@MailingAddressStateID INT = NULL,                  
@MailingAddressZipCode VARCHAR(50) = NULL,                  
@ShippingAddress VARCHAR(1000) = NULL,                  
@ShippingAddressCity NVARCHAR(50) = NULL,                  
@ShippingAddressStateID INT = NULL,                  
@ShippingAddressZipCode VARCHAR(50) = NULL,                  
@CreatedBy BIGINT = NULL,           
@UpdatedBy BIGINT = NULL,                 
@CustomerDocumentName VARCHAR(4000) = NULL,              
@IsCreatePermanent  BIT=0,              
@CustomerParentID VARCHAR(MAX) = '',              
@CustomerId BIGINT = 0 OUTPUT,                  
@OutPutMessage VARCHAR(200) = NULL OUTPUT,          
@SupplyChainIds varchar(max) = Null,          
@SugarCustomerId varchar(max) = Null  ,  
@CustomerNumber varchar(10)=null,  
@Ranking varchar(5)=null,  
@Latitude Float = NULL,  
@Longitude Float = NULL,  
@IsDeleted bit,
@CreateDateTime Datetime = null  
AS           
 BEGIN          
  DECLARE @RegionID INT                
  DECLARE @ZoneID INT                
  DECLARE @SingleParentCustomerId Bigint               
 DECLARE @TerritoryID  INT                
    
  SELECT @TerritoryID = isnull([dbo].[GetTerriotryIdFromSugarId](@CrmTerritoryID),0)            
    
  SELECT @RegionID = isnull([dbo].[GetRegionID](@TerritoryID),0)                
  SELECT @ZoneID = isnull([dbo].[GetZoneID](@RegionID),0)  
    
    
                  
        BEGIN TRANSACTION                  
    BEGIN TRY           
          
    IF (@Mode = 0)                  
  BEGIN            
     IF NOT EXISTS (SELECT TOP 1                  
        1                  
         FROM CustomerMaster cm                  
         WHERE cm.EmailID = @EmailID AND CustomerId = @CustomerId)           
    BEGIN           
      INSERT INTO CustomerMaster (CustomerName,AccountType,DistributorID,AccountResponsibility,AccountClassification,Fax,          
      Phone,EmailID,Team,ZoneID,RegionID,TerritoryID,Broker,AssociatedInternalSalesGuy,Buyer,ContactName,          
      ContactRole,ContactEmail,ContactPhone,StoreCount,SupplyChainID,ManagerName,GeneralComments,          
      ImportedFrom,IsExported,PhysicalAddress,PhysicalAddressCity,PhysicalAddressStateID,          
      PhysicalAddressZipCode,MailingAddress,MailingAddressCity,MailingAddressStateID,MailingAddressZipCode,          
      ShippingAddress,ShippingAddressCity,ShippingAddressStateID,ShippingAddressZipCode,          
      CreatedDate,CreatedBy,UpdatedDate,UpdatedBy,SugarCustomerId,isCreatePermanent,CustomerNumber,ranking,IsDeleted,Longitude,Latitude   )          
      VALUES (@CustomerName,@AccountType,@DistributorID,@AccountResponsibility,@AccountClassification,@Fax,          
      @Phone,@EmailID,@Team,@ZoneID,@RegionID,@TerritoryID,@Broker,@AssociatedInternalSalesGuy,@Buyer,@ContactName,          
      @ContactRole,@ContactEmail,@ContactPhone,@StoreCount,@SupplyChainID,@ManagerName,@GeneralComments,          
      @ImportedFrom,@IsExported,@PhysicalAddress,@PhysicalAddressCity,@PhysicalAddressStateID,          
      @PhysicalAddressZipCode,@MailingAddress,@MailingAddressCity,@MailingAddressStateID,@MailingAddressZipCode,          
      @ShippingAddress,@ShippingAddressCity,@ShippingAddressStateID,@ShippingAddressZipCode,          
      @CreateDateTime,@CreatedBy,[dbo].[GetCDate](),@UpdatedBy,@SugarCustomerId,@isCreatePermanent,@CustomerNumber,@Ranking,@IsDeleted,@Longitude,@Latitude    )          
                      
       SELECT @CustomerId = SCOPE_IDENTITY()            
                 
       If(LEN(@SupplyChainIds) > 0)            
        Begin              
        Declare c1 Cursor Read_only                   
        For                  
        Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                  
        Open c1                  
        Fetch Next From c1 Into @SingleParentCustomerId                  
                          
        While @@FETCH_STATUS = 0                  
        Begin                 
                        
        INSERT INTO dbo.[Supply_Chain]                
          ( CustomerID ,                
         CustomerParentID ,                
         CreateDate ,                
         UpdateDate                
          )                
        VALUES  ( @CustomerId ,              
         @SingleParentCustomerId ,              
         @CreateDateTime ,              
           [dbo].[GetCDate]()               
          )               
                                
        Fetch Next From c1 Into @SingleParentCustomerId                  
        End                  
        Close C1                  
        Deallocate C1              
        End             
         SELECT @OutPutMessage = 'Success'          
                              
                
    END          
        ELSE                  
    BEGIN                  
     SELECT                  
      @OutPutMessage = ' Error : Customer With Same Email Id Already Exists '                  
    END           
                     
  END          
  ELSE IF(@Mode = 1)                  
   BEGIN                
     IF  EXISTS (SELECT TOP 1                  
     1                  
      FROM CustomerMaster cm                  
      WHERE cm.EmailID = @EmailID AND CustomerId = @CustomerId)                  
    BEGIN          
     UPDATE CustomerMaster SET CustomerName = @CustomerName,                  
             AccountType = @AccountType,DistributorID = @DistributorID,                  
                   AccountResponsibility = @AccountResponsibility,                  
             AccountClassification=@AccountClassification,                
          Fax = @Fax,                  
          Phone = @Phone,EmailID = @EmailID,Team = @Team,                  
          TerritoryID = @TerritoryID,[Broker] = @Broker,                  
          AssociatedInternalSalesGuy = @AssociatedInternalSalesGuy,                  
          Buyer=@Buyer,                
          ContactName = @ContactName,ContactRole = @ContactRole,                  
          ContactEmail  = @ContactEmail, ContactPhone = @ContactPhone,                  
             StoreCount = @StoreCount, SupplyChainID = @SupplyChainID,                  
           ManagerName = @ManagerName,GeneralComments = @GeneralComments,                  
    --ImportedFrom = @ImportedFrom,                  
    --DeviceCustomerID = @DeviceCustomerID                  
    --IsExported = @IsExported,                
          PhysicalAddress = @PhysicalAddress,                  
          PhysicalAddressCity = @PhysicalAddressCity, PhysicalAddressStateID = @PhysicalAddressStateID,                  
          PhysicalAddressZipCode = @PhysicalAddressZipCode,MailingAddress = @MailingAddress,                  
          MailingAddressCity = @MailingAddressCity, MailingAddressStateID = @MailingAddressStateID,                  
          MailingAddressZipCode = @MailingAddressZipCode,ShippingAddress = @ShippingAddress,                  
          ShippingAddressCity = @ShippingAddressCity,ShippingAddressStateID = @ShippingAddressStateID,                  
          ShippingAddressZipCode = @ShippingAddressZipCode,UpdatedDate = [dbo].[GetCDate](),           
                  UpdatedBy = @CreatedBy,          
          isCreatePermanent=@IsCreatePermanent,  
          CustomerNumber = @CustomerNumber,  
          SugarCustomerId =@SugarCustomerId,  
          Ranking =@Ranking ,  
          IsDeleted =@IsDeleted
           WHERE CustomerId = @CustomerId       
                      
    SELECT @OutPutMessage = 'Success'             
              
 --Added by shanil because need to send Supply_chain to sugar when ay customer update from ipad  
  Update Supply_Chain set UpdateDate = dbo.GetCDate() where  CustomerID=@CustomerId               
  
       If(LEN(@SupplyChainIds) > 0)              
  Begin                
Declare c1 Cursor Read_only                     
  For                    
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                    
  Open c1                    
  Fetch Next From c1 Into @SingleParentCustomerId                    
                      
  While @@FETCH_STATUS = 0                    
  Begin                   
                    
 if not exists( select top 1 * from supply_chain where CustomerID=@CustomerId and CustomerParentID=@SingleParentCustomerId)                
                 
 begin                
  INSERT INTO dbo.[Supply_Chain]                  
          ( CustomerID ,                  
            CustomerParentID ,                  
            CreateDate ,                  
            UpdateDate                  
          )                  
  VALUES  ( @CustomerId ,                
            @SingleParentCustomerId ,                
            @CreateDateTime ,                
           [dbo].[GetCDate]()                 
          )                 
                            
 end                
                            
  Fetch Next From c1 Into @SingleParentCustomerId                    
  End                    
  Close C1                    
  Deallocate C1                
    End               
     --IF (LEN(@CustomerDocumentName) > 0)                    
     --BEGIN                    
     -- DECLARE @FileNameEdit VARCHAR(200)                    
     -- DECLARE C1 CURSOR READ_ONLY FOR                    
     -- SELECT                    
     --  items                    
     -- FROM [dbo].fnSplitString(@CustomerDocumentName, ',')                    
                    
     -- OPEN C1                    
     -- FETCH NEXT FROM C1 INTO @FileNameEdit                    
     -- WHILE @@fetch_status = 0                    
     -- BEGIN                    
     ----  IF (LEN(@FileNameEdit) > 0 AND NOT EXISTS(SELECT TOP 1 CustomerDocumentID FROM CustomerDocument   WHERE CustomerID = @CustomerId AND OriginalFileName = @FileNameEdit))                    
     ----  BEGIN                    
     --   INSERT INTO CustomerDocument (CustomerID, OriginalFileName, CustomerDocumentPath, ImportedFrom,                    
     --   IsExported, CreateDateTime)                    
     --    VALUES (@CustomerId, @FileNameEdit, @FileNameEdit, 3, 0, [dbo].[GetCDate]())                    
     ----  END                    
     --  FETCH NEXT FROM C1 INTO @FileNameEdit                    
     -- END                  
     -- CLOSE C1                    
     -- DEALLOCATE C1                    
     --END                    
                         
    END                    
  ELSE                    
    BEGIN                    
    SELECT                    
     @OutPutMessage = ' Error : Customer With Same Email Id Already Exists '                    
              ----------------------------        
               UPDATE CustomerMaster SET CustomerName = @CustomerName,                  
             AccountType = @AccountType,DistributorID = @DistributorID,                  
                   AccountResponsibility = @AccountResponsibility,                  
             AccountClassification=@AccountClassification,                
          Fax = @Fax,                  
          Phone = @Phone,EmailID = @EmailID,Team = @Team,                  
          TerritoryID = @TerritoryID,[Broker] = @Broker,                  
          AssociatedInternalSalesGuy = @AssociatedInternalSalesGuy,                  
          Buyer=@Buyer,                
          ContactName = @ContactName,ContactRole = @ContactRole,                  
          ContactEmail  = @ContactEmail, ContactPhone = @ContactPhone,                  
             StoreCount = @StoreCount, SupplyChainID = @SupplyChainID,                  
           ManagerName = @ManagerName,GeneralComments = @GeneralComments,                  
    --ImportedFrom = @ImportedFrom,                  
    --DeviceCustomerID = @DeviceCustomerID                  
    --IsExported = @IsExported,                
          PhysicalAddress = @PhysicalAddress,                  
          PhysicalAddressCity = @PhysicalAddressCity, PhysicalAddressStateID = @PhysicalAddressStateID,                  
          PhysicalAddressZipCode = @PhysicalAddressZipCode,MailingAddress = @MailingAddress,             
          MailingAddressCity = @MailingAddressCity, MailingAddressStateID = @MailingAddressStateID,                  
          MailingAddressZipCode = @MailingAddressZipCode,ShippingAddress = @ShippingAddress,                  
          ShippingAddressCity = @ShippingAddressCity,ShippingAddressStateID = @ShippingAddressStateID,                  
          ShippingAddressZipCode = @ShippingAddressZipCode,UpdatedDate = [dbo].[GetCDate](),                  
                  UpdatedBy = @CreatedBy,          
          isCreatePermanent=@IsCreatePermanent,  
          SugarCustomerId =@SugarCustomerId ,  
          Ranking =@Ranking ,  
          IsDeleted =@IsDeleted   
           WHERE CustomerId = @CustomerId                 
                      
    SELECT @OutPutMessage = 'Success'             
              
       If(LEN(@SupplyChainIds) > 0)              
  Begin                
  Declare c1 Cursor Read_only                     
  For                    
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                    
  Open c1                    
  Fetch Next From c1 Into @SingleParentCustomerId                    
                      
  While @@FETCH_STATUS = 0                    
  Begin                   
                    
 if not exists( select top 1 * from supply_chain where CustomerID=@CustomerId and CustomerParentID=@SingleParentCustomerId)                
                 
 begin                
  INSERT INTO dbo.[Supply_Chain]                  
          ( CustomerID ,                  
            CustomerParentID ,                  
            CreateDate ,                  
            UpdateDate                  
          )                  
  VALUES  ( @CustomerId ,                
            @SingleParentCustomerId ,                
            @CreateDateTime ,                
           [dbo].[GetCDate]()                 
          )                 
                            
 end                
                            
  Fetch Next From c1 Into @SingleParentCustomerId                    
  End                    
  Close C1                    
  Deallocate C1                
    End               
                      
              -------------------------------          
    END            
                           
    END           
              
  --END   
   COMMIT TRANSACTION                  
 END TRY                  
 BEGIN CATCH                  
  SELECT                  
   @OutPutMessage =  ERROR_MESSAGE()                   
  ROLLBACK TRANSACTION                  
 END CATCH                  
                  
END             
GO

Alter PROCEDURE [dbo].[InsertSugarSceduleRoute]     
@Mode INT = 0,         
@RouteName    VARCHAR(250)='',              
@UserID BIGINT = NULL,              
@RouteDescription VARCHAR(5000)='',              
@Plannedate DATETIME=NULL,              
@HouseNumber VARCHAR(500)='',              
@StreetName VARCHAR(1000)='',              
@CityID varchar(210) = null,        
@ZipCode VARCHAR(50),              
@Latitude VARCHAR(50)='',               
@Longitude  VARCHAR(50)='',              
@ADDRESSName VARCHAR(500)='',              
@RouteType VARCHAR(250)='',             
@CustomerID VARCHAR(max) = '',           
@SugarRouteId varchar(max)='',             
@OutPutMessage VARCHAR(200) = NULL OUTPUT,              
@RouteID BIGINT = 0 OUTPUT,
@CreateDateTime Datetime = null
AS              
BEGIN              
            
 BEGIN TRANSACTION              
  BEGIN TRY        
   IF (@Mode = 0)     
   BEGIN          
     IF NOT EXISTS (SELECT TOP 1            
     1             
     FROM dbo.ScheduleRoutes WHERE Sugar_Ids =@SugarRouteId)               
     BEGIN            
     INSERT INTO dbo.ScheduleRoutes               
      ( RouteName,UserID,RouteDescription,PlannedDate,HouseNumber,StreetName,City,ZipCode,              
        Latitude,Longitude,AddressName,RouteType,UpdateDate,Sugar_Ids,CreatedDate             
      )              
     VALUES  ( @RouteName,@UserID,@RouteDescription,@Plannedate,@HouseNumber,@StreetName,@CityID,              
       @ZipCode,@Latitude,@Longitude,@ADDRESSName,@RouteType,[dbo].[GetCDate](),@SugarRouteId ,  @CreateDateTime         
      )                
       SELECT               
       @RouteID = SCOPE_IDENTITY()     
           If(LEN(@CustomerID) > 0)                    
        begin     
        Declare @SingleCustomerId Bigint     
        --Set @CustromerID = '2,3'           
          Declare c1 Cursor Read_only               
          For              
          Select items From [dbo].[fnSplitString] (@CustomerID,',')              
          Open c1              
          Fetch Next From c1 Into @SingleCustomerId              
                        
          While @@FETCH_STATUS = 0              
          Begin             
         Insert Into RouteStations (RouteId,UserID,CustomerID)            
         values(@RouteID,@UserID,@SingleCustomerId)            
                              
         Fetch Next From c1 Into @SingleCustomerId              
          End              
          Close C1              
          Deallocate C1        
         end    
     SELECT @OutPutMessage = 'Success'      
         
    END    
   END    
ELSE     
    IF (@Mode = 1)          
  BEGIN    
     IF  EXISTS (SELECT TOP 1            
     1             
      FROM dbo.ScheduleRoutes WHERE Sugar_Ids =@SugarRouteId)     
   BEGIN     
     UPDATE  dbo.ScheduleRoutes  SET     
        RouteName = @RouteName,    
        UserID=@UserID,    
        RouteDescription=@RouteDescription,    
        PlannedDate=@Plannedate,    
        HouseNumber=@HouseNumber,    
        StreetName=@StreetName,    
        City=@CityID,    
        ZipCode=@ZipCode,              
        Latitude=@Latitude,    
        Longitude=@Longitude,    
        AddressName=@ADDRESSName,    
        RouteType=@RouteType,    
        UpdateDate=[dbo].[GetCDate]()
        where  Sugar_Ids =@SugarRouteId   
           
             if  exists( select top 1 * from RouteStations where RouteId=@RouteID)     
            begin   
       Delete from RouteStations where RouteId=@RouteID        
            end   
           
        If(LEN(@CustomerID) > 0)                    
        begin     
         
          Declare @SingleupdateCustomerId Bigint     
           --Set @CustromerID = '2,3'           
           Declare c1 Cursor Read_only               
           For              
           Select items From [dbo].[fnSplitString] (@CustomerID,',')              
           Open c1              
           Fetch Next From c1 Into @SingleupdateCustomerId              
                         
           While @@FETCH_STATUS = 0              
         Begin       
                
           Insert Into RouteStations (RouteId,UserID,CustomerID)            
           values(@RouteID,@UserID,@SingleupdateCustomerId)     
                    
          Fetch Next From c1 Into @SingleupdateCustomerId              
        End              
           Close C1              
           Deallocate C1              
       end      
      SELECT @OutPutMessage = 'Success'    
                
   END    
    END            
             
           
  COMMIT TRANSACTION              
 END TRY              
 BEGIN CATCH              
  SELECT              
   @OutPutMessage = ERROR_MESSAGE()              
  ROLLBACK TRANSACTION              
 END CATCH              
               
END
GO
  
  
Alter PROCEDURE [dbo].[AddSugarCallActivity]         
@Mode INT = 0,        
@DeviceCallActivityID VARCHAR(250) = NULL,          
@DeviceCustomerID VARCHAR(250) = NULL,          
@SugarUserId varchar(40)=NULL,          
@CallDate DATETIME = NULL,          
@ActivityType varchar(500) = Null,        
@IsThisFromYourList BIT = 0,          
@GratisProductUsed VARCHAR(2500) = NULL,          
@CarSalesSold VARCHAR(2500) = NULL,          
@Amount DECIMAL(18,2) = 0,          
@Objective VARCHAR(1000) = NULL,          
@Result VARCHAR(MAX) = NULL,          
@Comments VARCHAR(2500) = NULL,          
@ImportedFrom INT = 0,          
@SugarCallActivityID  VARCHAR(MAX) = NULL,          
@SugarCustomerId varchar(40)=NULL,          
@SugarOrderId VARCHAR(40) = NULL,          
@CallActivityId BIGINT = 0 OUTPUT,        
@OutPutMessage VARCHAR(250) = NULL OUTPUT  ,  
@CreateDateTime Datetime = null        
AS          
BEGIN          
          
declare @customerId int    
declare @userId int    
declare @orderId int    
          
select @customerId  = dbo.[GetCustomerIdFromSugarId](@SugarCustomerId)    
select @userId  = dbo.[GetUserIdFromSugarId](@SugarUserId)    
select @orderId  = dbo.[GetOrderIdFromSugarId](@SugarOrderId)    
          
          
 BEGIN TRANSACTION          
  BEGIN TRY           
        
    IF (@Mode = 0)          
    BEGIN          
  IF NOT EXISTS (SELECT TOP 1          
  1          
  FROM CallActivity          
  WHERE CallActivityId = @CallActivityId)          
  BEGIN         
     INSERT INTO CallActivity (DeviceCallActivityID, DeviceCustomerID, CustomerID, UserId, CallDate, ActivityType,          
     IsThisFromYourList, GratisProductUsed, CarSalesSold, Amount, Objective,          
     Result, Comments, ImportedFrom, IsExported, CreateDate,          
     UpdateDate,SugarCallActivityID,OrderId)          
      VALUES (@DeviceCallActivityID, @DeviceCustomerID, @customerId, @userId, @CallDate, @ActivityType, @IsThisFromYourList,        
    @GratisProductUsed, @CarSalesSold, @Amount, @Objective, @Result, @Comments, @ImportedFrom, 0,         
    @CreateDateTime, [dbo].[GetCDate](),@SugarCallActivityID,@orderId)          
          
   SELECT          
    @CallActivityId = SCOPE_IDENTITY()          
   SELECT          
    @OutPutMessage = 'Success'          
   END          
   END        
    ELSE            
    IF (@Mode = 1)          
    BEGIN          
  IF EXISTS (SELECT TOP 1          
       1          
       FROM CallActivity          
     WHERE CallActivityId = @CallActivityId)          
     BEGIN           
    UPDATE CallActivity          
    SET             
    CustomerID = @CustomerId,        
    UserId = @UserId,         
    CallDate=@CallDate,        
    ActivityType = @ActivityType,          
    IsThisFromYourList = @IsThisFromYourList,          
    GratisProductUsed = @GratisProductUsed,          
    CarSalesSold = @CarSalesSold,          
    Amount = @Amount,          
    Objective = @Objective,          
    Result = @Result,          
    Comments = @Comments,         
    ImportedFrom=@ImportedFrom,        
    UpdateDate = [dbo].[GetCDate]() ,    
    OrderId  = @orderId   
    WHERE CallActivityId = @CallActivityId           
    SELECT          
      @OutPutMessage = 'Success'          
               
    END        
  END          
   --END          
         
 COMMIT TRANSACTION          
 END TRY          
 BEGIN CATCH          
  SELECT          
   @OutPutMessage = ERROR_MESSAGE()          
  ROLLBACK TRANSACTION          
 END CATCH          
END    
GO

Alter PROCEDURE [dbo].[GetSugarScheduleRouteForSugarPagging]     
@Pagging int= 0             
as            
Begin          
         
 declare @startPage int = @Pagging * 500  
declare @endPage int = (@Pagging * 500) + 500  
  
 Declare @dtLastSunc DateTime               
   Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'RouteList'              
      
      SELECT  *  
FROM    (  
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.RouteID ) AS RowNum,*   
  from    
   (            
 Select   
 sr.RouteID,   
 sr.RouteName,   
 sr.PlannedDate,  
 sr.Sugar_Ids as ScheduleRoutesSugarId,  
 sr.RouteDescription,        
 (Select [dbo].[fnGetCustomerFromScheduleRoutes](sr.RouteID) ) as SugarCustomerId,      
 UM.sugar_userid as AssignedUserId    ,  
 sr.userid ,  
   sr.IsDeleted as Deleted,
   sr.CreatedDate as CreatedDate,
   sr.StartDate as StartDate,
   sr.EndDate as EndDate
 FRom scheduleroutes as sr            
 left outer join usermaster UM ON UM.userid = sr.userid   
  Where (sr.UpdateDate >= @dtLastSunc or sr.UpdateDate is null)) t  
  ) AS RowConstrainedResult  
WHERE   RowNum >= @startPage  
    AND RowNum < @endPage   
ORDER BY RowNum  
END          
GO

Alter Procedure [dbo].[GetOrderDetailsForSugarPagging]   
           @Pagging int= 0               
as                      
Begin             
declare @startPage int = @Pagging * 500          
declare @endPage int = (@Pagging * 500) + 500          
                   
                      
  Declare @dtLastSunc DateTime                     
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Orders'                    
                      
  SELECT  *          
FROM    (          
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.orderid ) AS RowNum,*           
  from            
   (Select om.OrderID,               
 om.Ordernumber,          
  UM.UserName as UserName,                      
  UM.sugar_userid as SugarUserId,          
  CM.SugarCustomerID as SugarCustomerID,          
  CM.CustomerID, om.SellerName, om.CustomerName, om.SellerRepTobaccoPermitNo , om.OrderAddress,                      
 om.OrderCityId   as OrderAddressCity,                      
 SM.StateCode as OrderAddressState,            
    om.OrderZipCode as OrderPostalCode,                      
     (Select Top 1 SugarCustomerId From CustomerMaster Where CustomerId = om.CustomerDistributorID) as Distributor,          
  om.SalesType,  
  StateTobaccoLicense as StateTobaccoLicense,                      
  om.RetailerLicense as  RetailerLicense,           
  om.CustomerShippingCityID as  CustomerPhysicalCityName,                    
            
  SM1.StateCode as CustomerPhysicalStateName,                      
            
  om.CustomerShippingZipCode as CustomerPhysicalAddressZipCode,           
                       
  om.RetailerSalesTaxCertificate as RetailerSalesTaxCertificate,                      
  om.CustomStatement as CustomStatement,                      
  om.SellerRepTobaccoPermitNo as RepublicTobaccoPermit,                      
  om.RepublicSalesRepository as RepublicSalesRepository,              
  om.EmailRecipients as EmailTo,                      
  om.CustomerSignatureFilePath as CustomerSignature,                      
  om.CustomerComment as Comment,                      
  0 as Discount,                      
  isnull(om.InvoiceNumber,0) as InvoiceNumber,          
  om.GrandTotal,          
  om.SugarCRMOrderID,    
  om.OrderDate,    
  om.PrebookShipdate,    
  om.OpenOrderstatus,
  om.CreatedDate   
  From OrderMaster as om                      
 inner join CustomerMaster as CM on cm.CustomerID = om.CustomerID                      
 left outer join CustomerMaster as DCM on DCM.CustomerID = CM.DistributorID                      
 left outer join UserMaster UM on UM.USerID = om.createdby          
 left outer join StateMaster SM on SM.StateId= om.OrderStateId          
 left outer join StateMaster SM1 on SM1.StateId= om.CustomerShippingStateID          
           
 Where  ( (om.UpdatedDate >= @dtLastSunc))) t          
  ) AS RowConstrainedResult          
WHERE   RowNum >= @startPage          
    AND RowNum < @endPage           
ORDER BY RowNum          
END    
Go

Alter Procedure [dbo].[GetCallActivityForSugarPagging]          
        @Pagging int= 0    
as          
Begin          
declare @startPage int = @Pagging * 500  
declare @endPage int = (@Pagging * 500) + 500  
  Declare @dtLastSunc DateTime         
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'CallActivity'        
          
     SELECT  *  
FROM    (  
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CallActivityId ) AS RowNum,*   
  from    
   (Select  
     ca.CallActivityId,   
     ca.Comments,  
     ca.CallDate,  
     ca.ActivityType,  
     ca.IsThisFromYourList,  
     ca.GratisProductUsed,  
     CarSalesSold,    
     ca.Amount,  
     ca.Objective,  
     ca.Result,  
     ca.ImportedFrom,  
     ca.IsExported,  
     ca.SugarCallActivityID,      
     CM.CustomerName as CustomerName ,    
     UM.sugar_userid as AssignedUserId,    
     CM.SugarCustomerId as SugarCustomerId ,  
     ODR.SugarCRMorderid as SugarOrderId ,  
     ca.IsDeleted as Deleted,
     ca.CreateDate  
    From CallActivity ca   
    left outer join CustomerMaster as CM on CM.CustomerID = ca.CustomerID     
    left outer join UserMaster as UM on UM.userid = ca.userid     
    left outer join OrderMaster as ODR on ODR.orderid = ca.orderid  
         
  Where  (ca.UpdateDate >= @dtLastSunc)) t  
  ) AS RowConstrainedResult  
WHERE   RowNum >= @startPage  
    AND RowNum < @endPage   
ORDER BY RowNum  
END 
GO
        
          
  
Alter PROCEDURE [dbo].[InsertSugarSceduleRoute]       
@Mode INT = 0,           
@RouteName    VARCHAR(250)='',                
@UserID BIGINT = NULL,                
@RouteDescription VARCHAR(5000)='',                
@Plannedate DATETIME=NULL,                
@HouseNumber VARCHAR(500)='',                
@StreetName VARCHAR(1000)='',                
@CityID varchar(210) = null,          
@ZipCode VARCHAR(50),                
@Latitude VARCHAR(50)='',                 
@Longitude  VARCHAR(50)='',                
@ADDRESSName VARCHAR(500)='',                
@RouteType VARCHAR(250)='',               
@CustomerID VARCHAR(max) = '',             
@SugarRouteId varchar(max)='',               
@OutPutMessage VARCHAR(200) = NULL OUTPUT,                
@RouteID BIGINT = 0 OUTPUT,  
@CreateDateTime Datetime = null ,
@StartDateTime Datetime = null,
@EndDateTime Datetime  = null
AS                
BEGIN                
              
 BEGIN TRANSACTION                
  BEGIN TRY          
   IF (@Mode = 0)       
   BEGIN            
     IF NOT EXISTS (SELECT TOP 1              
     1               
     FROM dbo.ScheduleRoutes WHERE Sugar_Ids =@SugarRouteId)                 
     BEGIN              
     INSERT INTO dbo.ScheduleRoutes                 
      ( RouteName,UserID,RouteDescription,PlannedDate,HouseNumber,StreetName,City,ZipCode,                
        Latitude,Longitude,AddressName,RouteType,UpdateDate,Sugar_Ids,CreatedDate,StartDate, EndDate             
      )                
     VALUES  ( @RouteName,@UserID,@RouteDescription,@Plannedate,@HouseNumber,@StreetName,@CityID,                
       @ZipCode,@Latitude,@Longitude,@ADDRESSName,@RouteType,[dbo].[GetCDate](),@SugarRouteId ,  @CreateDateTime,
       @StartDateTime,  @EndDateTime          
      )                  
       SELECT                 
       @RouteID = SCOPE_IDENTITY()       
           If(LEN(@CustomerID) > 0)                      
        begin       
        Declare @SingleCustomerId Bigint       
        --Set @CustromerID = '2,3'             
          Declare c1 Cursor Read_only                 
          For                
          Select items From [dbo].[fnSplitString] (@CustomerID,',')                
          Open c1                
          Fetch Next From c1 Into @SingleCustomerId                
                          
          While @@FETCH_STATUS = 0                
          Begin               
         Insert Into RouteStations (RouteId,UserID,CustomerID)              
         values(@RouteID,@UserID,@SingleCustomerId)              
                                
         Fetch Next From c1 Into @SingleCustomerId                
          End                
          Close C1                
          Deallocate C1          
         end      
     SELECT @OutPutMessage = 'Success'        
           
    END      
   END      
ELSE       
    IF (@Mode = 1)            
  BEGIN      
     IF  EXISTS (SELECT TOP 1              
     1               
      FROM dbo.ScheduleRoutes WHERE Sugar_Ids =@SugarRouteId)       
   BEGIN       
     UPDATE  dbo.ScheduleRoutes  SET       
        RouteName = @RouteName,      
        UserID=@UserID,      
        RouteDescription=@RouteDescription,      
        PlannedDate=@Plannedate,      
        HouseNumber=@HouseNumber,      
        StreetName=@StreetName,      
        City=@CityID,      
        ZipCode=@ZipCode,                
        Latitude=@Latitude,      
        Longitude=@Longitude,      
        AddressName=@ADDRESSName,      
        RouteType=@RouteType,      
        UpdateDate=[dbo].[GetCDate](),
        StartDate = @StartDateTime,
        EndDate = @EndDateTime  
        where  Sugar_Ids =@SugarRouteId     
             
             if  exists( select top 1 * from RouteStations where RouteId=@RouteID)       
            begin     
       Delete from RouteStations where RouteId=@RouteID          
            end     
             
        If(LEN(@CustomerID) > 0)                      
        begin       
           
          Declare @SingleupdateCustomerId Bigint       
           --Set @CustromerID = '2,3'             
           Declare c1 Cursor Read_only                 
           For                
           Select items From [dbo].[fnSplitString] (@CustomerID,',')                
           Open c1                
           Fetch Next From c1 Into @SingleupdateCustomerId                
                           
           While @@FETCH_STATUS = 0                
         Begin         
                  
           Insert Into RouteStations (RouteId,UserID,CustomerID)              
           values(@RouteID,@UserID,@SingleupdateCustomerId)       
                      
          Fetch Next From c1 Into @SingleupdateCustomerId                
        End                
           Close C1                
           Deallocate C1                
       end        
      SELECT @OutPutMessage = 'Success'      
                  
   END      
    END              
               
             
  COMMIT TRANSACTION                
 END TRY                
 BEGIN CATCH                
  SELECT                
   @OutPutMessage = ERROR_MESSAGE()                
  ROLLBACK TRANSACTION                
 END CATCH                
                 
END  
GO
  
 

--05/18/2015

USE [DRLNew]
GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_UserId]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_UserId]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_IsPartialSync]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_IsPartialSync]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_SyncDateTime]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_SyncDateTime]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginCategory]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginCategory]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginBrand]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginBrand]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginStyle]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginStyle]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginProduct]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginProduct]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginProductDocument]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginProductDocument]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginRole]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginRole]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginRecordResourceType]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginRecordResourceType]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginState]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginState]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginCity]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginCity]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginZone]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginZone]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginRegion]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginRegion]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginTerritory]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginTerritory]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginCustomer]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginCustomer]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginCustomerDocument]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginCustomerDocument]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginOrder]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginOrder]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginOrderDetails]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginOrderDetails]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginCallActivity]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginCallActivity]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginScheduleRoutes]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginScheduleRoutes]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginRouteStations]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginRouteStations]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginCustomerProduct]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginCustomerProduct]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginSupplyChain]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginSupplyChain]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_LoginAccountClassification]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_LoginAccountClassification]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_AddEditCustomer]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_AddEditCustomer]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_AddOrder]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_AddOrder]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_AddCallActivity]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_AddCallActivity]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_AddScheduleRoute]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_AddScheduleRoute]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_AddCustomerDocument]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_AddCustomerDocument]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_DeleteCustomerDocument]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_DeleteCustomerDocument]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_DeleteCallActivity]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_DeleteCallActivity]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_DeleteScheduleRoutes]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_DeleteScheduleRoutes]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_ForgotPassword]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_ForgotPassword]
END

GO

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF_IPADSyncData_ChangePIN]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[IPADSyncData] DROP CONSTRAINT [DF_IPADSyncData_ChangePIN]
END

GO

USE [DRLNew]
GO

/****** Object:  Table [dbo].[IPADSyncData]    Script Date: 05/18/2015 18:38:12 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[IPADSyncData]') AND type in (N'U'))
DROP TABLE [dbo].[IPADSyncData]
GO

USE [DRLNew]
GO

/****** Object:  Table [dbo].[IPADSyncData]    Script Date: 05/18/2015 18:38:13 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[IPADSyncData](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[UserId] [bigint] NOT NULL,
	[IsPartialSync] [bit] NOT NULL,
	[PartialSyncFromDateTimeSendByIPAD] [datetime] NULL,
	[SyncCurrentDateTime] [datetime] NOT NULL,
	[LoginCategory] [bigint] NOT NULL,
	[LoginBrand] [bigint] NOT NULL,
	[LoginStyle] [bigint] NOT NULL,
	[LoginProduct] [bigint] NOT NULL,
	[LoginProductDocument] [bigint] NOT NULL,
	[LoginRole] [int] NOT NULL,
	[LoginRecordResourceType] [int] NOT NULL,
	[LoginState] [int] NOT NULL,
	[LoginCity] [int] NOT NULL,
	[LoginZone] [int] NOT NULL,
	[LoginRegion] [int] NOT NULL,
	[LoginTerritory] [int] NOT NULL,
	[LoginCustomer] [bigint] NOT NULL,
	[LoginCustomerDocument] [bigint] NOT NULL,
	[LoginOrder] [bigint] NOT NULL,
	[LoginOrderDetails] [bigint] NOT NULL,
	[LoginCallActivity] [bigint] NOT NULL,
	[LoginScheduleRoutes] [bigint] NOT NULL,
	[LoginRouteStations] [bigint] NOT NULL,
	[LoginCustomerProduct] [bigint] NOT NULL,
	[LoginSupplyChain] [bigint] NOT NULL,
	[LoginAccountClassification] [int] NOT NULL,
	[AddEditCustomer] [int] NOT NULL,
	[AddOrder] [int] NOT NULL,
	[AddEditCallActivity] [int] NOT NULL,
	[AddEditScheduleRoute] [int] NOT NULL,
	[AddCustomerDocument] [int] NOT NULL,
	[DeleteCustomerDocument] [int] NOT NULL,
	[DeleteCallActivity] [int] NOT NULL,
	[DeleteScheduleRoutes] [int] NOT NULL,
	[IsForgotPassword] [bit] NOT NULL,
	[IsChangePIN] [bit] NOT NULL,
	[ErrorMsg] [varchar](1000) NULL,
 CONSTRAINT [PK_IPADSyncData] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_UserId]  DEFAULT ((0)) FOR [UserId]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_IsPartialSync]  DEFAULT ((0)) FOR [IsPartialSync]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_SyncDateTime]  DEFAULT ([dbo].[GetCDate]()) FOR [SyncCurrentDateTime]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginCategory]  DEFAULT ((0)) FOR [LoginCategory]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginBrand]  DEFAULT ((0)) FOR [LoginBrand]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginStyle]  DEFAULT ((0)) FOR [LoginStyle]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginProduct]  DEFAULT ((0)) FOR [LoginProduct]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginProductDocument]  DEFAULT ((0)) FOR [LoginProductDocument]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginRole]  DEFAULT ((0)) FOR [LoginRole]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginRecordResourceType]  DEFAULT ((0)) FOR [LoginRecordResourceType]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginState]  DEFAULT ((0)) FOR [LoginState]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginCity]  DEFAULT ((0)) FOR [LoginCity]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginZone]  DEFAULT ((0)) FOR [LoginZone]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginRegion]  DEFAULT ((0)) FOR [LoginRegion]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginTerritory]  DEFAULT ((0)) FOR [LoginTerritory]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginCustomer]  DEFAULT ((0)) FOR [LoginCustomer]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginCustomerDocument]  DEFAULT ((0)) FOR [LoginCustomerDocument]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginOrder]  DEFAULT ((0)) FOR [LoginOrder]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginOrderDetails]  DEFAULT ((0)) FOR [LoginOrderDetails]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginCallActivity]  DEFAULT ((0)) FOR [LoginCallActivity]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginScheduleRoutes]  DEFAULT ((0)) FOR [LoginScheduleRoutes]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginRouteStations]  DEFAULT ((0)) FOR [LoginRouteStations]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginCustomerProduct]  DEFAULT ((0)) FOR [LoginCustomerProduct]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginSupplyChain]  DEFAULT ((0)) FOR [LoginSupplyChain]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_LoginAccountClassification]  DEFAULT ((0)) FOR [LoginAccountClassification]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_AddEditCustomer]  DEFAULT ((0)) FOR [AddEditCustomer]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_AddOrder]  DEFAULT ((0)) FOR [AddOrder]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_AddCallActivity]  DEFAULT ((0)) FOR [AddEditCallActivity]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_AddScheduleRoute]  DEFAULT ((0)) FOR [AddEditScheduleRoute]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_AddCustomerDocument]  DEFAULT ((0)) FOR [AddCustomerDocument]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_DeleteCustomerDocument]  DEFAULT ((0)) FOR [DeleteCustomerDocument]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_DeleteCallActivity]  DEFAULT ((0)) FOR [DeleteCallActivity]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_DeleteScheduleRoutes]  DEFAULT ((0)) FOR [DeleteScheduleRoutes]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_ForgotPassword]  DEFAULT ((0)) FOR [IsForgotPassword]
GO

ALTER TABLE [dbo].[IPADSyncData] ADD  CONSTRAINT [DF_IPADSyncData_ChangePIN]  DEFAULT ((0)) FOR [IsChangePIN]
GO


Alter PROCEDURE [dbo].[GetCustomerDetailForSugarPagging] --0     
     @Pagging int= 0 ,      
     @CurrentUTCDate DateTime = null,
     @SkipCustomerids varchar(max) = null
AS        
BEGIN        
declare @startPage int = @Pagging * 500    
declare @endPage int = (@Pagging * 500) + 500    
    
Declare @dtLastSunc DateTime           
   Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Users'          
           
  SELECT  *    
FROM    (    
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CustomerID ) AS RowNum,*     
  from      
   (select c.[CustomerID]      
      ,c.[CustomerName]      
      ,c.[CustomerNumber]      
      ,c.[AccountType]      
      ,c.[DeviceCustomerID]      
      ,cm.[SugarCustomerId] as [DistributorID]      
      ,c.[DeviceDistributorCustomerID]      
      ,c.[AccountResponsibility]      
      ,ac.AccountClassificationName as AccountClassification      
      ,c.[Fax]      
      ,c.[Phone]      
      ,c.[EmailID]      
      ,c.[Team]      
      ,zm.sugarzoneid as [ZoneID]      
      ,rm.Sugar_regionid as [RegionID]      
      ,TM.Sugar_territoryid  as TerritoryID      
      ,c.[Broker]      
      ,c.[AssociatedInternalSalesGuy]      
      ,c.[Buyer]      
      ,c.[ContactName]      
      ,c.[ContactRole]      
      ,c.[ContactEmail]      
      ,c.[ContactPhone]      
      ,c.[StoreCount]      
      ,cm1.[SugarCustomerId] as [SupplyChainID]      
      ,c.[ManagerName]      
      ,c.[GeneralComments]      
      ,c.[ImportedFrom]      
      ,c.[IsExported]      
      ,c.[PhysicalAddress]      
      ,c.[PhysicalAddressCity]      
      ,SM1.StateCode as [PhysicalAddressState]      
      ,c.[PhysicalAddressZipCode]      
      ,c.[MailingAddress]      
      ,c.[MailingAddressCity]      
      ,SM.StateCode as [MailingAddressState]      
      ,c.[MailingAddressZipCode]      
      ,c.[ShippingAddress]      
      ,c.[ShippingAddressCity]      
      ,SM2.StateCode as[ShippingAddressState]      
      ,c.[ShippingAddressZipCode]      
      ,c.[CreatedDate]      
      ,(select dbo.[fnGetCustomerAssignToByTerritory](c.TerritoryID)) as [CreatedBy]      
      ,c.[UpdatedDate]      
      ,umu.sugar_userid as [UpdatedBy]      
      ,c.[SugarCustomerId]      
      ,c.[isCreatePermanent]      
   ,c.ranking    
   ,c.IsDeleted    
  FRom customermaster as c      
  left outer join AccountClassificationTypeMaster ac ON ac.AccountClassificationID= c.AccountClassification    
  left outer join usermaster umu ON umu.userid = c.UpdatedBy    
  left outer join  Supply_chain  sc ON sc.customerid = c.SupplyChainID    
   left outer join  customermaster  cm ON cm.Customerid = c.[DistributorID]    
   left outer join  customermaster  cm1 ON cm1.Customerid = sc.customerid    
    left outer join  territorymaster TM ON TM.territoryid= c.TerritoryID     
      
      
  left outer join regionmaster rm ON rm.regionid = c.RegionID    
  left outer join zonemaster zm ON zm.Zoneid = c.Zoneid    
  left outer join stateMaster SM ON SM.StateId = c.MailingAddressStateID    
  left outer join stateMaster SM1 ON SM1.StateId = c.PhysicalAddressStateID    
  left outer  join stateMaster SM2 ON SM2.StateId = c.ShippingAddressStateID    
      
      
  Where  (c.[DistributorID] is NOT null and c.[DistributorID] <>'' 
  and c.[DistributorID] <>0 ) 
  --AND (c.UpdatedDate > @dtLastSunc)
  And c.UpdatedDate <= @CurrentUTCDate
  And c.IsExported = 0
  And c.CustomerID not in (Select items from [dbo].[fnSplitString](@SkipCustomerids,','))
  ) t    
  ) AS RowConstrainedResult    
WHERE   RowNum >= @startPage    
    AND RowNum < @endPage     
ORDER BY RowNum    
END       
GO
 
        
  
Alter Procedure [dbo].[GetOrderDetailsForSugarPagging]     
           @Pagging int= 0 ,
           @CurrentUTCDate DateTime = null ,
           @SkipOrderids varchar(max) = null               
as                        
Begin               
declare @startPage int = @Pagging * 500            
declare @endPage int = (@Pagging * 500) + 500            
                     
                        
  Declare @dtLastSunc DateTime                       
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Orders'                      
                        
  SELECT  *            
FROM    (            
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.orderid ) AS RowNum,*             
  from              
   (Select om.OrderID,                 
 om.Ordernumber,            
  UM.UserName as UserName,                        
  UM.sugar_userid as SugarUserId,            
  CM.SugarCustomerID as SugarCustomerID,            
  CM.CustomerID, om.SellerName, om.CustomerName, om.SellerRepTobaccoPermitNo , om.OrderAddress,                        
 om.OrderCityId   as OrderAddressCity,                        
 SM.StateCode as OrderAddressState,              
    om.OrderZipCode as OrderPostalCode,                        
     (Select Top 1 SugarCustomerId From CustomerMaster Where CustomerId = om.CustomerDistributorID) as Distributor,            
  om.SalesType,    
  StateTobaccoLicense as StateTobaccoLicense,                        
  om.RetailerLicense as  RetailerLicense,             
  om.CustomerShippingCityID as  CustomerPhysicalCityName,                      
              
  SM1.StateCode as CustomerPhysicalStateName,                        
              
  om.CustomerShippingZipCode as CustomerPhysicalAddressZipCode,             
                         
  om.RetailerSalesTaxCertificate as RetailerSalesTaxCertificate,                        
  om.CustomStatement as CustomStatement,                        
  om.SellerRepTobaccoPermitNo as RepublicTobaccoPermit,                        
  om.RepublicSalesRepository as RepublicSalesRepository,                
  om.EmailRecipients as EmailTo,                        
  om.CustomerSignatureFilePath as CustomerSignature,                        
  om.CustomerComment as Comment,                        
  0 as Discount,                        
  isnull(om.InvoiceNumber,0) as InvoiceNumber,            
  om.GrandTotal,            
  om.SugarCRMOrderID,      
  om.OrderDate,      
  om.PrebookShipdate,      
  om.OpenOrderstatus,  
  om.CreatedDate     
  From OrderMaster as om                        
 inner join CustomerMaster as CM on cm.CustomerID = om.CustomerID                        
 left outer join CustomerMaster as DCM on DCM.CustomerID = CM.DistributorID                        
 left outer join UserMaster UM on UM.USerID = om.createdby            
 left outer join StateMaster SM on SM.StateId= om.OrderStateId            
 left outer join StateMaster SM1 on SM1.StateId= om.CustomerShippingStateID            
             
 Where  (  
	om.UpdatedDate <= @CurrentUTCDate
	And om.IsExported = 0
	And om.OrderID not in(Select items from [dbo].[fnSplitString](@SkipOrderids,','))
 )) t            
  ) AS RowConstrainedResult            
WHERE   RowNum >= @startPage            
    AND RowNum < @endPage             
ORDER BY RowNum            
END      
GO



--05/25/2015 - New 
    
            


Alter PROCEDURE [dbo].[INSERTSugarCustomerNew]            
            
@Mode INT = 0,                    
@AccountType INT = 0,                    
@Team INT = 0,                    
@StoreCount INT = 0,                    
@ImportedFrom INT = 0,                    
@IsExported BIT = 0,                     
@CustomerName VARCHAR(500) = NULL,                    
@DistributorID BIGINT = NULL,                    
@AccountResponsibility VARCHAR(250) = NULL,                    
@AccountClassification int = 0,          
@Fax VARCHAR(100) = NULL,                    
@Phone VARCHAR(100) = NULL,                    
@EmailID VARCHAR(300) = NULL,                   
@CrmTerritoryID VARCHAR(40) = NULL,                    
@Broker VARCHAR(500) = NULL,                     
@AssociatedInternalSalesGuy BIGINT = NULL,                   
@Buyer VARCHAR(500) = NULL,                    
@ContactName VARCHAR(200) = NULL,                    
@ContactRole VARCHAR(100) = NULL,                    
@ContactEmail VARCHAR(300) = NULL,                    
@ContactPhone VARCHAR(100) = NULL,                   
@SupplyChainID BIGINT = NULL,                    
@ManagerName VARCHAR(500) = NULL,                    
@GeneralComments VARCHAR(500) = NULL,                
@PhysicalAddress VARCHAR(1000) = NULL,                    
@PhysicalAddressCity NVARCHAR(50) = NULL,                    
@PhysicalAddressStateID INT = NULL,                    
@PhysicalAddressZipCode VARCHAR(50) = NULL,                 
@MailingAddress VARCHAR(1000) = NULL,                    
@MailingAddressCity NVARCHAR(50) = NULL,                    
@MailingAddressStateID INT = NULL,                    
@MailingAddressZipCode VARCHAR(50) = NULL,                    
@ShippingAddress VARCHAR(1000) = NULL,                    
@ShippingAddressCity NVARCHAR(50) = NULL,                    
@ShippingAddressStateID INT = NULL,                    
@ShippingAddressZipCode VARCHAR(50) = NULL,                    
@CreatedBy BIGINT = NULL,             
@UpdatedBy BIGINT = NULL,                   
@CustomerDocumentName VARCHAR(4000) = NULL,                
@IsCreatePermanent  BIT=0,                
@CustomerParentID VARCHAR(MAX) = '',                
@CustomerId BIGINT = 0 OUTPUT,                    
@OutPutMessage VARCHAR(200) = NULL OUTPUT,            
@SupplyChainIds varchar(max) = Null,            
@SugarCustomerId varchar(max) = Null  ,    
@CustomerNumber varchar(10)=null,    
@Ranking varchar(5)=null,    
@Latitude Float = NULL,    
@Longitude Float = NULL,    
@IsDeleted bit,  
@CreateDateTime Datetime = null    
AS             
 BEGIN            
  DECLARE @RegionID INT                  
  DECLARE @ZoneID INT                  
  DECLARE @SingleParentCustomerId Bigint                 
 DECLARE @TerritoryID  INT                  
      
  SELECT @TerritoryID = isnull([dbo].[GetTerriotryIdFromSugarId](@CrmTerritoryID),0)              
      
  SELECT @RegionID = isnull([dbo].[GetRegionID](@TerritoryID),0)                  
  SELECT @ZoneID = isnull([dbo].[GetZoneID](@RegionID),0)    
      
      
                    
        BEGIN TRANSACTION                    
    BEGIN TRY             
            
    IF (@Mode = 0)                    
  BEGIN              
     IF NOT EXISTS (SELECT TOP 1                    
        1                    
         FROM CustomerMaster cm                    
         WHERE cm.EmailID = @EmailID AND CustomerId = @CustomerId)             
    BEGIN             
      INSERT INTO CustomerMaster (CustomerName,AccountType,DistributorID,AccountResponsibility,AccountClassification,Fax,            
      Phone,EmailID,Team,ZoneID,RegionID,TerritoryID,Broker,AssociatedInternalSalesGuy,Buyer,ContactName,            
      ContactRole,ContactEmail,ContactPhone,StoreCount,SupplyChainID,ManagerName,GeneralComments,            
      ImportedFrom,IsExported,PhysicalAddress,PhysicalAddressCity,PhysicalAddressStateID,            
      PhysicalAddressZipCode,MailingAddress,MailingAddressCity,MailingAddressStateID,MailingAddressZipCode,            
      ShippingAddress,ShippingAddressCity,ShippingAddressStateID,ShippingAddressZipCode,            
      CreatedDate,CreatedBy,UpdatedDate,UpdatedBy,SugarCustomerId,isCreatePermanent,CustomerNumber,ranking,IsDeleted,Longitude,Latitude   )            
      VALUES (@CustomerName,@AccountType,@DistributorID,@AccountResponsibility,@AccountClassification,@Fax,            
      @Phone,@EmailID,@Team,@ZoneID,@RegionID,@TerritoryID,@Broker,@AssociatedInternalSalesGuy,@Buyer,@ContactName,            
      @ContactRole,@ContactEmail,@ContactPhone,@StoreCount,@SupplyChainID,@ManagerName,@GeneralComments,            
      @ImportedFrom,@IsExported,@PhysicalAddress,@PhysicalAddressCity,@PhysicalAddressStateID,            
      @PhysicalAddressZipCode,@MailingAddress,@MailingAddressCity,@MailingAddressStateID,@MailingAddressZipCode,            
      @ShippingAddress,@ShippingAddressCity,@ShippingAddressStateID,@ShippingAddressZipCode,            
      @CreateDateTime,@CreatedBy,[dbo].[GetCDate](),@UpdatedBy,@SugarCustomerId,@isCreatePermanent,@CustomerNumber,@Ranking,@IsDeleted,@Longitude,@Latitude    )            
                        
       SELECT @CustomerId = SCOPE_IDENTITY()              
                   
       If(LEN(@SupplyChainIds) > 0)              
        Begin                
        Declare c1 Cursor Read_only                     
        For                    
        Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                    
        Open c1                    
        Fetch Next From c1 Into @SingleParentCustomerId                    
                            
        While @@FETCH_STATUS = 0                    
        Begin                   
                          
        INSERT INTO dbo.[Supply_Chain]                  
          ( CustomerID ,                  
         CustomerParentID ,                  
         CreateDate ,                  
         UpdateDate                  
          )                  
        VALUES  ( @CustomerId ,                
         @SingleParentCustomerId ,                
         @CreateDateTime ,                
           [dbo].[GetCDate]()                 
          )                 
                                  
        Fetch Next From c1 Into @SingleParentCustomerId                    
        End                    
        Close C1                    
        Deallocate C1                
        End               
         SELECT @OutPutMessage = 'Success'            
                                
                  
    END            
        ELSE                    
    BEGIN                    
     SELECT                    
      @OutPutMessage = ' Error : Customer With Same Email Id Already Exists '                    
    END             
                       
  END            
  ELSE IF(@Mode = 1)                    
   BEGIN                  
     IF  EXISTS (SELECT TOP 1                    
     1                    
      FROM CustomerMaster cm                    
      WHERE cm.EmailID = @EmailID AND CustomerId = @CustomerId)                    
    BEGIN            
     UPDATE CustomerMaster SET CustomerName = @CustomerName,                    
             AccountType = @AccountType,DistributorID = @DistributorID,                    
                   AccountResponsibility = @AccountResponsibility,                    
             AccountClassification=@AccountClassification,                  
          Fax = @Fax,                    
          Phone = @Phone,EmailID = @EmailID,Team = @Team,                    
          TerritoryID = @TerritoryID,[Broker] = @Broker,                    
          AssociatedInternalSalesGuy = @AssociatedInternalSalesGuy,                    
          Buyer=@Buyer,                  
          ContactName = @ContactName,ContactRole = @ContactRole,                    
          ContactEmail  = @ContactEmail, ContactPhone = @ContactPhone,                    
             StoreCount = @StoreCount, SupplyChainID = @SupplyChainID,                    
       ManagerName = @ManagerName,GeneralComments = @GeneralComments,                    
    --ImportedFrom = @ImportedFrom,                    
    --DeviceCustomerID = @DeviceCustomerID                    
    IsExported = @IsExported,                  
          PhysicalAddress = @PhysicalAddress,                    
          PhysicalAddressCity = @PhysicalAddressCity, PhysicalAddressStateID = @PhysicalAddressStateID,                    
          PhysicalAddressZipCode = @PhysicalAddressZipCode,MailingAddress = @MailingAddress,                    
          MailingAddressCity = @MailingAddressCity, MailingAddressStateID = @MailingAddressStateID,                    
          MailingAddressZipCode = @MailingAddressZipCode,ShippingAddress = @ShippingAddress,                    
          ShippingAddressCity = @ShippingAddressCity,ShippingAddressStateID = @ShippingAddressStateID,                    
          ShippingAddressZipCode = @ShippingAddressZipCode,UpdatedDate = [dbo].[GetCDate](),             
                  UpdatedBy = @CreatedBy,            
          isCreatePermanent=@IsCreatePermanent,    
          CustomerNumber = @CustomerNumber,    
          SugarCustomerId =@SugarCustomerId,    
          Ranking =@Ranking ,    
          IsDeleted =@IsDeleted  
           WHERE CustomerId = @CustomerId         
                        
    SELECT @OutPutMessage = 'Success'               
                
 --Added by shanil because need to send Supply_chain to sugar when ay customer update from ipad    
  Update Supply_Chain set UpdateDate = dbo.GetCDate(), IsExport = 0 where  CustomerID=@CustomerId                 
    
       If(LEN(@SupplyChainIds) > 0)                
  Begin                  
Declare c1 Cursor Read_only                       
  For                      
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                      
  Open c1                      
  Fetch Next From c1 Into @SingleParentCustomerId                      
                        
  While @@FETCH_STATUS = 0                      
  Begin                     
                      
 if not exists( select top 1 * from supply_chain where CustomerID=@CustomerId and CustomerParentID=@SingleParentCustomerId)                  
                   
 begin                  
  INSERT INTO dbo.[Supply_Chain]                    
          ( CustomerID ,                    
            CustomerParentID ,                    
            CreateDate ,                    
            UpdateDate                    
          )                    
  VALUES  ( @CustomerId ,                  
            @SingleParentCustomerId ,                  
            @CreateDateTime ,                  
           [dbo].[GetCDate]()                   
          )                   
                              
 end                  
                              
  Fetch Next From c1 Into @SingleParentCustomerId                      
  End                      
  Close C1                      
  Deallocate C1                  
    End                 
     --IF (LEN(@CustomerDocumentName) > 0)                      
     --BEGIN                      
     -- DECLARE @FileNameEdit VARCHAR(200)                      
     -- DECLARE C1 CURSOR READ_ONLY FOR                      
     -- SELECT                      
     --  items                      
     -- FROM [dbo].fnSplitString(@CustomerDocumentName, ',')                      
                      
     -- OPEN C1                      
     -- FETCH NEXT FROM C1 INTO @FileNameEdit                      
     -- WHILE @@fetch_status = 0                      
     -- BEGIN                      
     ----  IF (LEN(@FileNameEdit) > 0 AND NOT EXISTS(SELECT TOP 1 CustomerDocumentID FROM CustomerDocument   WHERE CustomerID = @CustomerId AND OriginalFileName = @FileNameEdit))                      
     ----  BEGIN                      
     --   INSERT INTO CustomerDocument (CustomerID, OriginalFileName, CustomerDocumentPath, ImportedFrom,                      
     --   IsExported, CreateDateTime)                      
     --    VALUES (@CustomerId, @FileNameEdit, @FileNameEdit, 3, 0, [dbo].[GetCDate]())                      
     ----  END                      
     --  FETCH NEXT FROM C1 INTO @FileNameEdit                      
     -- END                    
     -- CLOSE C1                      
     -- DEALLOCATE C1                      
     --END                      
                           
    END                      
  ELSE                      
    BEGIN                      
    SELECT                      
     @OutPutMessage = ' Error : Customer With Same Email Id Already Exists '                      
              ----------------------------          
               UPDATE CustomerMaster SET CustomerName = @CustomerName,                    
             AccountType = @AccountType,DistributorID = @DistributorID,                    
                   AccountResponsibility = @AccountResponsibility,                    
             AccountClassification=@AccountClassification,                  
          Fax = @Fax,                    
          Phone = @Phone,EmailID = @EmailID,Team = @Team,                    
          TerritoryID = @TerritoryID,[Broker] = @Broker,                    
          AssociatedInternalSalesGuy = @AssociatedInternalSalesGuy,                    
          Buyer=@Buyer,                  
          ContactName = @ContactName,ContactRole = @ContactRole,                    
          ContactEmail  = @ContactEmail, ContactPhone = @ContactPhone,                    
             StoreCount = @StoreCount, SupplyChainID = @SupplyChainID,                    
           ManagerName = @ManagerName,GeneralComments = @GeneralComments,                    
    --ImportedFrom = @ImportedFrom,                    
    --DeviceCustomerID = @DeviceCustomerID                    
    IsExported = @IsExported,                  
          PhysicalAddress = @PhysicalAddress,                    
          PhysicalAddressCity = @PhysicalAddressCity, PhysicalAddressStateID = @PhysicalAddressStateID,                    
          PhysicalAddressZipCode = @PhysicalAddressZipCode,MailingAddress = @MailingAddress,               
          MailingAddressCity = @MailingAddressCity, MailingAddressStateID = @MailingAddressStateID,                    
          MailingAddressZipCode = @MailingAddressZipCode,ShippingAddress = @ShippingAddress,                    
          ShippingAddressCity = @ShippingAddressCity,ShippingAddressStateID = @ShippingAddressStateID,                    
          ShippingAddressZipCode = @ShippingAddressZipCode,UpdatedDate = [dbo].[GetCDate](),                    
                  UpdatedBy = @CreatedBy,            
          isCreatePermanent=@IsCreatePermanent,    
          SugarCustomerId =@SugarCustomerId ,    
          Ranking =@Ranking ,    
          IsDeleted =@IsDeleted     
           WHERE CustomerId = @CustomerId                   
                        
    SELECT @OutPutMessage = 'Success'               
                
       If(LEN(@SupplyChainIds) > 0)                
  Begin                  
  Declare c1 Cursor Read_only                       
  For                      
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                      
  Open c1                      
  Fetch Next From c1 Into @SingleParentCustomerId                      
                        
  While @@FETCH_STATUS = 0                      
  Begin                     
                      
 if not exists( select top 1 * from supply_chain where CustomerID=@CustomerId and CustomerParentID=@SingleParentCustomerId)                  
                   
 begin                  
  INSERT INTO dbo.[Supply_Chain]                    
          ( CustomerID ,                    
            CustomerParentID ,                    
            CreateDate ,                    
            UpdateDate                    
          )                    
  VALUES  ( @CustomerId ,                  
            @SingleParentCustomerId ,                  
            @CreateDateTime ,                  
           [dbo].[GetCDate]()                   
          )                   
                              
 end                  
                              
  Fetch Next From c1 Into @SingleParentCustomerId                      
  End                      
  Close C1                      
  Deallocate C1                  
    End                 
                        
              -------------------------------            
    END              
                             
    END             
                
  --END     
   COMMIT TRANSACTION                    
 END TRY                    
 BEGIN CATCH                    
  SELECT                    
   @OutPutMessage =  ERROR_MESSAGE()                     
  ROLLBACK TRANSACTION                    
 END CATCH                    
                    
END    
Go
           


Alter Procedure [dbo].[GetOrderDetailsForSugarPagging]     
           @Pagging int= 0 ,
           @CurrentUTCDate DateTime = null ,
           @SkipOrderids varchar(max) = null               
as                        
Begin               
declare @startPage int = @Pagging * 500            
declare @endPage int = (@Pagging * 500) + 500            
                     
                        
  Declare @dtLastSunc DateTime                       
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Orders'                      
                        
  SELECT  *            
FROM    (            
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.orderid ) AS RowNum,*             
  from              
   (Select om.OrderID,                 
 om.Ordernumber,            
  UM.UserName as UserName,                        
  UM.sugar_userid as SugarUserId,            
  CM.SugarCustomerID as SugarCustomerID,            
  CM.CustomerID, om.SellerName, om.CustomerName, om.SellerRepTobaccoPermitNo , om.OrderAddress,                        
 om.OrderCityId   as OrderAddressCity,                        
 SM.StateCode as OrderAddressState,              
    om.OrderZipCode as OrderPostalCode,                        
     (Select Top 1 SugarCustomerId From CustomerMaster Where CustomerId = om.CustomerDistributorID) as Distributor,            
  om.SalesType,    
  StateTobaccoLicense as StateTobaccoLicense,                        
  om.RetailerLicense as  RetailerLicense,             
  om.CustomerShippingCityID as  CustomerPhysicalCityName,                      
              
  SM1.StateCode as CustomerPhysicalStateName,                        
              
  om.CustomerShippingZipCode as CustomerPhysicalAddressZipCode,             
                         
  om.RetailerSalesTaxCertificate as RetailerSalesTaxCertificate,                        
  om.CustomStatement as CustomStatement,                        
  om.SellerRepTobaccoPermitNo as RepublicTobaccoPermit,                        
  om.RepublicSalesRepository as RepublicSalesRepository,                
  om.EmailRecipients as EmailTo,                        
  om.CustomerSignatureFilePath as CustomerSignature,                        
  om.CustomerComment as Comment,                        
  0 as Discount,                        
  isnull(om.InvoiceNumber,0) as InvoiceNumber,            
  om.GrandTotal,            
  om.SugarCRMOrderID,      
  om.OrderDate,      
  om.PrebookShipdate,      
  om.OpenOrderstatus,  
  om.CreatedDate     
  From OrderMaster as om                        
 inner join CustomerMaster as CM on cm.CustomerID = om.CustomerID                        
 left outer join CustomerMaster as DCM on DCM.CustomerID = CM.DistributorID                        
 left outer join UserMaster UM on UM.USerID = om.createdby            
 left outer join StateMaster SM on SM.StateId= om.OrderStateId            
 left outer join StateMaster SM1 on SM1.StateId= om.CustomerShippingStateID            
             
 Where  (  
	om.UpdatedDate <= @CurrentUTCDate
	And om.IsExported = 0
	And om.OrderID not in(Select items from [dbo].[fnSplitString](@SkipOrderids,','))
 )) t            
  ) AS RowConstrainedResult            
WHERE   RowNum >= @startPage            
    AND RowNum < @endPage             
ORDER BY RowNum            
END      
GO

--Alter Table scheduleroutes
--Add IsExported bit not null Default(0)

Alter PROCEDURE [dbo].[GetSugarScheduleRouteForSugarPagging]       
@Pagging int= 0 ,
@CurrentUTCDate DateTime = null ,
@SkipRouteids varchar(max) = null               
                         
as              
Begin            
           
 declare @startPage int = @Pagging * 500    
declare @endPage int = (@Pagging * 500) + 500    
    
 Declare @dtLastSunc DateTime                 
   Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'RouteList'                
        
      SELECT  *    
FROM    (    
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.RouteID ) AS RowNum,*     
  from      
   (              
 Select     
 sr.RouteID,     
 sr.RouteName,     
 sr.PlannedDate,    
 sr.Sugar_Ids as ScheduleRoutesSugarId,    
 sr.RouteDescription,          
 (Select [dbo].[fnGetCustomerFromScheduleRoutes](sr.RouteID) ) as SugarCustomerId,        
 UM.sugar_userid as AssignedUserId    ,    
 sr.userid ,    
   sr.IsDeleted as Deleted,  
   sr.CreatedDate as CreatedDate,  
   sr.StartDate as StartDate,  
   sr.EndDate as EndDate  
 FRom scheduleroutes as sr              
 left outer join usermaster UM ON UM.userid = sr.userid     
  Where (
  sr.IsExported = 0 And  (sr.UpdateDate <= @CurrentUTCDate or sr.UpdateDate is null)
  And sr.RouteID not in(Select items from [dbo].[fnSplitString](@SkipRouteids,','))
  )
  ) t    
  ) AS RowConstrainedResult    
WHERE   RowNum >= @startPage    
    AND RowNum < @endPage     
ORDER BY RowNum    
END    
GO


Alter Procedure [dbo].[GetCallActivityForSugarPagging]            
        @Pagging int= 0 ,
        @CurrentUTCDate DateTime = null ,
@SkipCallActivityid varchar(max) = null     
as            
Begin            
declare @startPage int = @Pagging * 500    
declare @endPage int = (@Pagging * 500) + 500    
  Declare @dtLastSunc DateTime           
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'CallActivity'          
            
     SELECT  *    
FROM    (    
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CallActivityId ) AS RowNum,*     
  from      
   (Select    
     ca.CallActivityId,     
     ca.Comments,    
     ca.CallDate,    
     ca.ActivityType,    
     ca.IsThisFromYourList,    
     ca.GratisProductUsed,    
     CarSalesSold,      
     ca.Amount,    
     ca.Objective,    
     ca.Result,    
     ca.ImportedFrom,    
     ca.IsExported,    
     ca.SugarCallActivityID,        
     CM.CustomerName as CustomerName ,      
     UM.sugar_userid as AssignedUserId,      
     CM.SugarCustomerId as SugarCustomerId ,    
     ODR.SugarCRMorderid as SugarOrderId ,    
     ca.IsDeleted as Deleted,  
     ca.CreateDate    
    From CallActivity ca     
    left outer join CustomerMaster as CM on CM.CustomerID = ca.CustomerID       
    left outer join UserMaster as UM on UM.userid = ca.userid       
    left outer join OrderMaster as ODR on ODR.orderid = ca.orderid    
           
  Where  
  ca.UpdateDate <= @CurrentUTCDate And 
  ca.IsExported = 0 And
  ca.CallActivityId not in (Select items from [dbo].[fnSplitString](@SkipCallActivityid,',')
  )
  ) t    
  ) AS RowConstrainedResult    
WHERE   RowNum >= @startPage    
    AND RowNum < @endPage     
ORDER BY RowNum    
END   
GO

Alter PROCEDURE [dbo].[GetSupplyChainForSugarPagging]     
     @Pagging int= 0 ,
     @CurrentUTCDate DateTime = null 
AS        
BEGIN        
declare @startPage int = @Pagging * 500    
declare @endPage int = (@Pagging * 500) + 500    
    
  SELECT  *    
FROM    (SELECT  ROW_NUMBER() OVER ( ORDER BY t.Sugarcustomerid ) AS RowNum,    
  *     
  from (    
      
    
select tbl.CustomerId,CM2.Sugarcustomerid, (select CM1.Sugarcustomerid +','    
            from supply_chain itbl    
            inner join CustomerMaster CM on CM.Customerid = itbl.Customerid    
            inner join CustomerMaster CM1 on CM1.CustomerId = itbl.CustomerParentid     
            where itbl.CustomerId=tbl.CustomerId    
            for xml path('')) parentSugarId    
from supply_chain tbl    
inner join CustomerMaster CM2 on CM2.Customerid = tbl.Customerid    
inner join CustomerMaster CM3 on CM3.CustomerId = tbl.CustomerParentid     
where ( tbl.IsExport=0 And cm2.SugarCustomerId is not null And tbl.UpdateDate <=@CurrentUTCDate)    
group by tbl.CustomerId,CM2.Sugarcustomerid    
      
  ) t    
  ) AS RowConstrainedResult    
WHERE    RowNum >= @startPage    
    AND RowNum < @endPage     
ORDER BY RowNum    
END    
GO


Create Procedure [dbo].[UpdateSupplyChain]
	@SugarCustomerid varchar(max) = null,
	@DtCurrentUTCTime DateTime = null
as
begin

	Declare @Customerid bigint
	Select @Customerid = isnull(CustomerID,0) From CustomerMAster Where SugarCustomerId = @SugarCustomerid
	
	if(@Customerid > 0)
	Begin
		Update supply_chain Set IsExport = 1 Where  CustomerID = @Customerid And UpdateDate <= @DtCurrentUTCTime
	End

End
GO



    
Alter PROCEDURE [dbo].[InsertSugarSceduleRoute]         
@Mode INT = 0,             
@RouteName    VARCHAR(250)='',                  
@UserID BIGINT = NULL,                  
@RouteDescription VARCHAR(5000)='',                  
@Plannedate DATETIME=NULL,                  
@HouseNumber VARCHAR(500)='',                  
@StreetName VARCHAR(1000)='',                  
@CityID varchar(210) = null,            
@ZipCode VARCHAR(50),                  
@Latitude VARCHAR(50)='',                   
@Longitude  VARCHAR(50)='',                  
@ADDRESSName VARCHAR(500)='',                  
@RouteType VARCHAR(250)='',                 
@CustomerID VARCHAR(max) = '',               
@SugarRouteId varchar(max)='',                 
@OutPutMessage VARCHAR(200) = NULL OUTPUT,                  
@RouteID BIGINT = 0 OUTPUT,    
@CreateDateTime Datetime = null ,  
@StartDateTime Datetime = null,  
@EndDateTime Datetime  = null  
AS                  
BEGIN                  
                
 BEGIN TRANSACTION                  
  BEGIN TRY            
   IF (@Mode = 0)         
   BEGIN              
     IF NOT EXISTS (SELECT TOP 1                
     1                 
     FROM dbo.ScheduleRoutes WHERE Sugar_Ids =@SugarRouteId)                   
     BEGIN                
     INSERT INTO dbo.ScheduleRoutes                   
      ( RouteName,UserID,RouteDescription,PlannedDate,HouseNumber,StreetName,City,ZipCode,                  
        Latitude,Longitude,AddressName,RouteType,UpdateDate,Sugar_Ids,CreatedDate,StartDate, EndDate,IsExported               
      )                  
     VALUES  ( @RouteName,@UserID,@RouteDescription,@Plannedate,@HouseNumber,@StreetName,@CityID,                  
       @ZipCode,@Latitude,@Longitude,@ADDRESSName,@RouteType,[dbo].[GetCDate](),@SugarRouteId ,  @CreateDateTime,  
       @StartDateTime,  @EndDateTime,1          
      )                    
       SELECT                   
       @RouteID = SCOPE_IDENTITY()         
           If(LEN(@CustomerID) > 0)                        
        begin         
        Declare @SingleCustomerId Bigint         
        --Set @CustromerID = '2,3'               
          Declare c1 Cursor Read_only                   
          For                  
          Select items From [dbo].[fnSplitString] (@CustomerID,',')                  
          Open c1                  
          Fetch Next From c1 Into @SingleCustomerId                  
                            
          While @@FETCH_STATUS = 0                  
          Begin                 
         Insert Into RouteStations (RouteId,UserID,CustomerID)                
         values(@RouteID,@UserID,@SingleCustomerId)                
                                  
         Fetch Next From c1 Into @SingleCustomerId                  
          End                  
          Close C1                  
          Deallocate C1            
         end        
     SELECT @OutPutMessage = 'Success'          
             
    END        
   END        
ELSE         
    IF (@Mode = 1)              
  BEGIN        
     IF  EXISTS (SELECT TOP 1                
     1                 
      FROM dbo.ScheduleRoutes WHERE Sugar_Ids =@SugarRouteId)         
   BEGIN         
     UPDATE  dbo.ScheduleRoutes  SET         
        RouteName = @RouteName,        
        UserID=@UserID,        
        RouteDescription=@RouteDescription,        
        PlannedDate=@Plannedate,        
        HouseNumber=@HouseNumber,        
        StreetName=@StreetName,        
        City=@CityID,        
        ZipCode=@ZipCode,                  
        Latitude=@Latitude,        
        Longitude=@Longitude,        
        AddressName=@ADDRESSName,        
        RouteType=@RouteType,        
        UpdateDate=[dbo].[GetCDate](),  
        StartDate = @StartDateTime,  
        EndDate = @EndDateTime,
        IsExported = 1    
        where  Sugar_Ids =@SugarRouteId       
               
             if  exists( select top 1 * from RouteStations where RouteId=@RouteID)         
            begin       
       Delete from RouteStations where RouteId=@RouteID            
            end       
               
        If(LEN(@CustomerID) > 0)                        
        begin         
             
          Declare @SingleupdateCustomerId Bigint         
           --Set @CustromerID = '2,3'               
           Declare c1 Cursor Read_only                   
           For                  
           Select items From [dbo].[fnSplitString] (@CustomerID,',')                  
           Open c1                  
           Fetch Next From c1 Into @SingleupdateCustomerId                  
                             
           While @@FETCH_STATUS = 0                  
         Begin           
                    
           Insert Into RouteStations (RouteId,UserID,CustomerID)                
           values(@RouteID,@UserID,@SingleupdateCustomerId)         
                        
          Fetch Next From c1 Into @SingleupdateCustomerId                  
        End                  
           Close C1                  
           Deallocate C1                  
       end          
      SELECT @OutPutMessage = 'Success'        
                    
   END        
    END                
                 
               
  COMMIT TRANSACTION                  
 END TRY                  
 BEGIN CATCH                  
  SELECT                  
   @OutPutMessage = ERROR_MESSAGE()                  
  ROLLBACK TRANSACTION                  
 END CATCH                  
                   
END    
GO



        
    
Alter PROCEDURE [dbo].[AddSugarCallActivity]           
@Mode INT = 0,          
@DeviceCallActivityID VARCHAR(250) = NULL,            
@DeviceCustomerID VARCHAR(250) = NULL,            
@SugarUserId varchar(40)=NULL,            
@CallDate DATETIME = NULL,            
@ActivityType varchar(500) = Null,          
@IsThisFromYourList BIT = 0,            
@GratisProductUsed VARCHAR(2500) = NULL,            
@CarSalesSold VARCHAR(2500) = NULL,            
@Amount DECIMAL(18,2) = 0,            
@Objective VARCHAR(1000) = NULL,            
@Result VARCHAR(MAX) = NULL,            
@Comments VARCHAR(2500) = NULL,            
@ImportedFrom INT = 0,            
@SugarCallActivityID  VARCHAR(MAX) = NULL,            
@SugarCustomerId varchar(40)=NULL,            
@SugarOrderId VARCHAR(40) = NULL,            
@CallActivityId BIGINT = 0 OUTPUT,          
@OutPutMessage VARCHAR(250) = NULL OUTPUT  ,    
@CreateDateTime Datetime = null          
AS            
BEGIN            
            
declare @customerId int      
declare @userId int      
declare @orderId int      
            
select @customerId  = dbo.[GetCustomerIdFromSugarId](@SugarCustomerId)      
select @userId  = dbo.[GetUserIdFromSugarId](@SugarUserId)      
select @orderId  = dbo.[GetOrderIdFromSugarId](@SugarOrderId)      
            
            
 BEGIN TRANSACTION            
  BEGIN TRY             
          
    IF (@Mode = 0)            
    BEGIN            
  IF NOT EXISTS (SELECT TOP 1            
  1            
  FROM CallActivity            
  WHERE CallActivityId = @CallActivityId)            
  BEGIN           
     INSERT INTO CallActivity (DeviceCallActivityID, DeviceCustomerID, CustomerID, UserId, CallDate, ActivityType,            
     IsThisFromYourList, GratisProductUsed, CarSalesSold, Amount, Objective,            
     Result, Comments, ImportedFrom, IsExported, CreateDate,            
     UpdateDate,SugarCallActivityID,OrderId)            
      VALUES (@DeviceCallActivityID, @DeviceCustomerID, @customerId, @userId, @CallDate, @ActivityType, @IsThisFromYourList,          
    @GratisProductUsed, @CarSalesSold, @Amount, @Objective, @Result, @Comments, @ImportedFrom, 1,           
    @CreateDateTime, [dbo].[GetCDate](),@SugarCallActivityID,@orderId)            
            
   SELECT            
    @CallActivityId = SCOPE_IDENTITY()            
   SELECT            
    @OutPutMessage = 'Success'            
   END            
   END          
    ELSE              
    IF (@Mode = 1)            
    BEGIN            
  IF EXISTS (SELECT TOP 1            
       1            
       FROM CallActivity            
     WHERE CallActivityId = @CallActivityId)            
     BEGIN             
    UPDATE CallActivity            
    SET               
    CustomerID = @CustomerId,          
    UserId = @UserId,           
    CallDate=@CallDate,          
    ActivityType = @ActivityType,            
    IsThisFromYourList = @IsThisFromYourList,            
    GratisProductUsed = @GratisProductUsed,            
    CarSalesSold = @CarSalesSold,            
    Amount = @Amount,            
    Objective = @Objective,            
    Result = @Result,            
    Comments = @Comments,           
    ImportedFrom=@ImportedFrom,          
    UpdateDate = [dbo].[GetCDate]() ,      
    OrderId  = @orderId ,
    IsExported =1 
    WHERE CallActivityId = @CallActivityId             
    SELECT            
      @OutPutMessage = 'Success'            
                 
    END          
  END            
   --END            
           
 COMMIT TRANSACTION            
 END TRY            
 BEGIN CATCH            
  SELECT            
   @OutPutMessage = ERROR_MESSAGE()            
  ROLLBACK TRANSACTION            
 END CATCH            
END      
GO

--05/26/2015

Alter Table CallActivity
Add Hours int not null Default(1)
GO

  
Alter Procedure [dbo].[GetCallActivityLogin]      
 @UserId bigint = 0,      
 @LastUpdaetDate DateTime = null,  
 @CurrentUTC datetime = null   
as      
begin      
      
      
        
    DECLARE @TerritoryId VARCHAR(MAX)                            
    SELECT @TerritoryId = um.TerritoryID From UserMaster um WHERE um.UserID = @UserId                             
                          
 Declare @CustomerList varchar(max)                        
 Select @CustomerList = [dbo].[fnGetCustomerBasedOnTerriotory](@TerritoryId,',')                        
        
IF EXISTS (SELECT 1 FROM UserCustomer WHERE UserId = @UserId )        
BEGIN        
  Declare @KAMCustomerList varchar(max)                        
  Select @KAMCustomerList = CustomerId FROM UserCustomer WHERE UserId = @UserId         
  set @CustomerList = @KAMCustomerList+ ',' +  @CustomerList         
END        
    
        
        
 Select call.*,        
 (Select TOp 1 IsNull(DeviceOrderID,'') From OrderMaster Where OrderID = call.OrderId And call.OrderId is not null And Call.OrderId > 0) as DeviceOrderID        
  From CallActivity as Call        
  Where call.Customerid in (Select items from [dbo].[fnSplitString](@CustomerList ,','))   
  And call.UpdateDate > @LastUpdaetDate   And Call.UpdateDate <= @CurrentUTC      
 union    
 Select call.*,        
 (Select TOp 1 IsNull(DeviceOrderID,'') From OrderMaster Where OrderID = call.OrderId And call.OrderId is not null And Call.OrderId > 0) as DeviceOrderID        
  From CallActivity as Call        
  Where call.Customerid =0 AND call.userid=@userid  And call.UpdateDate > @LastUpdaetDate            
    And Call.UpdateDate <= @CurrentUTC  
      
      
End   
GO


    
  
  
       
Alter PROCEDURE [dbo].[AddCallActivity]         
@Mode INT = 0,                
@DeviceCallActivityID VARCHAR(250) = NULL,                
@DeviceCustomerID VARCHAR(250) = NULL,                
@UserId BIGINT = 0,                
@CallDate DATETIME = NULL,                
@ActivityType varchar(500) = Null,              
@IsThisFromYourList BIT = 0,                
@GratisProductUsed VARCHAR(2500) = NULL,                
@CarSalesSold VARCHAR(2500) = NULL,                
@Amount DECIMAL(18, 2) = 0,                
@Objective VARCHAR(1000) = NULL,                
@Result VARCHAR(MAX) = NULL,                
@Comments VARCHAR(2500) = NULL,                
@ImportedFrom INT = 0,                
@CallActivityId BIGINT = 0 OUTPUT,                
@OutPutMessage VARCHAR(250) = NULL OUTPUT,              
@OrderId  varchar(250 ) = null ,  
@CreateDateTime Datetime = null,
@Hours int = 0     
AS                
BEGIN                
      declare @MyOrderId  bigint =0          
 BEGIN TRANSACTION                
  BEGIN TRY                
                
   DECLARE @CustomerId BIGINT                
   SELECT                
    @CustomerId = 0                
   SELECT                
    @CustomerId = CustomerID                
   FROM CustomerMaster cm                
   WHERE cm.DeviceCustomerID = @DeviceCustomerID                
                
      select top 1 @MyOrderId  = orderid From ordermaster where deviceorderid = [dbo].[TRIM](@OrderId)        
                
      set @MyOrderId  = isnull(@MyOrderId,0)          
                
   --IF (@CustomerId <> 0)                
   --BEGIN                
    IF (@Mode = 0)                
    BEGIN                
     IF NOT EXISTS (SELECT TOP 1                
       CallActivityId                
      FROM CallActivity                
      WHERE DeviceCallActivityID = @DeviceCallActivityID)                
     BEGIN                
                
      INSERT INTO CallActivity (DeviceCallActivityID, DeviceCustomerID, CustomerID, UserId, CallDate, ActivityType,                
      IsThisFromYourList, GratisProductUsed, CarSalesSold, Amount, Objective,                
      Result, Comments, ImportedFrom, IsExported, CreateDate,                
      UpdateDate,OrderId,[Hours])                
       VALUES (@DeviceCallActivityID, @DeviceCustomerID, @CustomerId, @UserId, @CallDate, @ActivityType, @IsThisFromYourList,              
        @GratisProductUsed, @CarSalesSold, @Amount, @Objective, @Result, @Comments, @ImportedFrom, 0,               
        @CreateDateTime, [dbo].[GetCDate](),@MyOrderId,@Hours)                
                
      SELECT                
       @CallActivityId = SCOPE_IDENTITY()           
                 
       Update CallActivity Set DeviceCallActivityID = CAST(CallActivityId as varchar)  where DeviceCallActivityID is null Or Len(DeviceCallActivityID) = 0              
                      
      SELECT                
       @OutPutMessage = 'Success'                
     END                
     ELSE                
     BEGIN                
      SELECT                
       @OutPutMessage = 'Same Call Activity With Same Device Call Activity ID already Exists.'                
     END                
    END                
    ELSE                
    BEGIN                
     IF EXISTS (SELECT TOP 1                
       CallActivityId                
      FROM CallActivity                
      WHERE DeviceCallActivityID = @DeviceCallActivityID)                
     BEGIN                
                
                
      UPDATE CallActivity                
      SET DeviceCustomerID = @DeviceCustomerID,                
       ActivityType = @ActivityType,                
       IsThisFromYourList = @IsThisFromYourList,                
       GratisProductUsed = @GratisProductUsed,                
       CarSalesSold = @CarSalesSold,                
       Amount = @Amount,                
       Objective = @Objective,                
       Result = @Result,                
       Comments = @Comments,           
       UpdateDate = [dbo].[GetCDate](),                
       CustomerID = @CustomerId ,      
       CallDate= @CallDate ,    
       IsExported = 0  ,
       [Hours] = @Hours
      WHERE DeviceCallActivityID = @DeviceCallActivityID             
                
                
      Update CallActivity Set DeviceCallActivityID = CAST(CallActivityId as varchar)  where DeviceCallActivityID is null Or Len(DeviceCallActivityID) = 0             
                  SELECT                
       @OutPutMessage = 'Success'                
     END                
     ELSE                
     BEGIN                
      SELECT                
       @OutPutMessage = 'Wrong Decive Customer Call Activity ID'                
     END                
    END                
   --END                
   --ELSE                
   --BEGIN                
   -- SELECT                
   --  @OutPutMessage = 'Wrong Decive Customer ID'            
   --END                
  COMMIT TRANSACTION                
 END TRY                
 BEGIN CATCH                
  SELECT                
   @OutPutMessage = ERROR_MESSAGE()                
  ROLLBACK TRANSACTION                
 END CATCH                
END    
GO
 
    

        
Alter PROCEDURE [dbo].[AddSugarCallActivity]           
@Mode INT = 0,          
@DeviceCallActivityID VARCHAR(250) = NULL,            
@DeviceCustomerID VARCHAR(250) = NULL,            
@SugarUserId varchar(40)=NULL,            
@CallDate DATETIME = NULL,            
@ActivityType varchar(500) = Null,          
@IsThisFromYourList BIT = 0,            
@GratisProductUsed VARCHAR(2500) = NULL,            
@CarSalesSold VARCHAR(2500) = NULL,            
@Amount DECIMAL(18,2) = 0,            
@Objective VARCHAR(1000) = NULL,            
@Result VARCHAR(MAX) = NULL,            
@Comments VARCHAR(2500) = NULL,            
@ImportedFrom INT = 0,            
@SugarCallActivityID  VARCHAR(MAX) = NULL,            
@SugarCustomerId varchar(40)=NULL,            
@SugarOrderId VARCHAR(40) = NULL,            
@CallActivityId BIGINT = 0 OUTPUT,          
@OutPutMessage VARCHAR(250) = NULL OUTPUT  ,    
@CreateDateTime Datetime = null ,
@Hours int = 0         
AS            
BEGIN            
            
declare @customerId int      
declare @userId int      
declare @orderId int      
            
select @customerId  = dbo.[GetCustomerIdFromSugarId](@SugarCustomerId)      
select @userId  = dbo.[GetUserIdFromSugarId](@SugarUserId)      
select @orderId  = dbo.[GetOrderIdFromSugarId](@SugarOrderId)      
            
            
 BEGIN TRANSACTION            
  BEGIN TRY             
          
    IF (@Mode = 0)            
    BEGIN            
  IF NOT EXISTS (SELECT TOP 1            
  1            
  FROM CallActivity            
  WHERE CallActivityId = @CallActivityId)            
  BEGIN           
     INSERT INTO CallActivity (DeviceCallActivityID, DeviceCustomerID, CustomerID, UserId, CallDate, ActivityType,            
     IsThisFromYourList, GratisProductUsed, CarSalesSold, Amount, Objective,            
     Result, Comments, ImportedFrom, IsExported, CreateDate,            
     UpdateDate,SugarCallActivityID,OrderId,[Hours])            
      VALUES (@DeviceCallActivityID, @DeviceCustomerID, @customerId, @userId, @CallDate, @ActivityType, @IsThisFromYourList,          
    @GratisProductUsed, @CarSalesSold, @Amount, @Objective, @Result, @Comments, @ImportedFrom, 0,           
    @CreateDateTime, [dbo].[GetCDate](),@SugarCallActivityID,@orderId,@Hours)            
            
   SELECT            
    @CallActivityId = SCOPE_IDENTITY()            
   SELECT            
    @OutPutMessage = 'Success'            
   END            
   END          
    ELSE              
    IF (@Mode = 1)            
    BEGIN            
  IF EXISTS (SELECT TOP 1            
       1            
       FROM CallActivity            
     WHERE CallActivityId = @CallActivityId)            
     BEGIN             
    UPDATE CallActivity            
    SET               
    CustomerID = @CustomerId,          
    UserId = @UserId,           
    CallDate=@CallDate,          
    ActivityType = @ActivityType,            
    IsThisFromYourList = @IsThisFromYourList,            
    GratisProductUsed = @GratisProductUsed,            
    CarSalesSold = @CarSalesSold,            
    Amount = @Amount,            
    Objective = @Objective,            
    Result = @Result,            
    Comments = @Comments,           
    ImportedFrom=@ImportedFrom,          
    UpdateDate = [dbo].[GetCDate]() ,      
    OrderId  = @orderId ,
    [Hours] = @Hours    
    WHERE CallActivityId = @CallActivityId             
    SELECT            
      @OutPutMessage = 'Success'            
                 
    END          
  END            
   --END            
           
 COMMIT TRANSACTION            
 END TRY            
 BEGIN CATCH            
  SELECT            
   @OutPutMessage = ERROR_MESSAGE()            
  ROLLBACK TRANSACTION            
 END CATCH            
END    
GO
  

Alter Procedure [dbo].[GetCallActivityForSugarPagging]            
        @Pagging int= 0      
as            
Begin            
declare @startPage int = @Pagging * 500    
declare @endPage int = (@Pagging * 500) + 500    
  Declare @dtLastSunc DateTime           
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'CallActivity'          
            
     SELECT  *    
FROM    (    
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CallActivityId ) AS RowNum,*     
  from      
   (Select    
     ca.CallActivityId,     
     ca.Comments,    
     ca.CallDate,    
     ca.ActivityType,    
     ca.IsThisFromYourList,    
     ca.GratisProductUsed,    
     CarSalesSold,      
     ca.Amount,    
     ca.Objective,    
     ca.Result,    
     ca.ImportedFrom,    
     ca.IsExported,    
     ca.SugarCallActivityID,        
     CM.CustomerName as CustomerName ,      
     UM.sugar_userid as AssignedUserId,      
     CM.SugarCustomerId as SugarCustomerId ,    
     ODR.SugarCRMorderid as SugarOrderId ,    
     ca.IsDeleted as Deleted,  
     ca.CreateDate ,
     ca.Hours   
    From CallActivity ca     
    left outer join CustomerMaster as CM on CM.CustomerID = ca.CustomerID       
    left outer join UserMaster as UM on UM.userid = ca.userid       
    left outer join OrderMaster as ODR on ODR.orderid = ca.orderid    
           
  Where  (ca.UpdateDate >= @dtLastSunc)) t    
  ) AS RowConstrainedResult    
WHERE   RowNum >= @startPage    
    AND RowNum < @endPage     
ORDER BY RowNum    
END   
GO


--05/28/2015


Alter Table CustomerMaster
Add YTDCurrentYear Decimal(18,2) Null,
YTDLastYear Decimal(18,2) null,
YTDCasesCurrentYear int null,
YTDCasesLastYear int null,
VarianceYTD Decimal(18,2) null,
VarianceMTD Decimal(18,2) null
GO

  
    
    
      
Alter PROCEDURE [dbo].[InsertCustomer]                                   
@Mode INT = 0,                                    
@AccountType INT = 0,                                    
@Team INT = 0,                                    
@StoreCount INT = 0,                                    
@ImportedFrom INT = 0,                                    
@IsExported BIT = 0,                                    
                                    
@CustomerName VARCHAR(500) = NULL,                                    
@DistributorID varchar(500) = null,                          
@AccountResponsibility VARCHAR(250) = NULL,                                    
@AccountClassification INT=0,                          
@Fax VARCHAR(100) = NULL,                                    
@Phone VARCHAR(100) = NULL,                                    
@EmailID VARCHAR(300) = NULL,                                    
                                    
@TerritoryID INT = NULL,                                    
@Broker VARCHAR(500) = NULL,                                     
@AssociatedInternalSalesGuy varchar(500) = Null,        
@Buyer VARCHAR(500) = NULL,                                    
@ContactName VARCHAR(200) = NULL,                                    
@ContactRole VARCHAR(100) = NULL,                                    
@ContactEmail VARCHAR(300) = NULL,                                    
@ContactPhone VARCHAR(100) = NULL,                                    
                                    
@SupplyChainID BIGINT = NULL,                                    
@ManagerName VARCHAR(500) = NULL,                                    
@GeneralComments VARCHAR(500) = NULL,                                    
                                    
@DeviceCustomerID VARCHAR(200) = NULL,                                    
                                    
                                    
@PhysicalAddress VARCHAR(1000) = NULL,                                    
@PhysicalAddressCityID varchar(500) = null,                          
@PhysicalAddressStateID INT = NULL,                                    
@PhysicalAddressZipCode VARCHAR(50) = NULL,                                    
                                    
@MailingAddress VARCHAR(1000) = NULL,                                    
@MailingAddressCityID varchar(500) = null,                                  
@MailingAddressStateID INT = NULL,                                    
@MailingAddressZipCode VARCHAR(50) = NULL,                                    
                                    
@ShippingAddress VARCHAR(1000) = NULL,                                    
@ShippingAddressCityID varchar(500) = null,                                 
@ShippingAddressStateID INT = NULL,                                    
@ShippingAddressZipCode VARCHAR(50) = NULL,                                    
                                    
@CreatedBy BIGINT = NULL,                                    
@CustomerDocumentName VARCHAR(4000) = NULL,                                
@IsCreatePermanent  BIT=0,                                
@CustomerParentID VARCHAR(MAX) = '',                                
@CustomerId BIGINT = 0 OUTPUT,                                    
@OutPutMessage VARCHAR(200) = NULL OUTPUT,                                    
@DeviceDistributorCustomerID VARCHAR(200) = NULL ,                              
@SupplyChainIds varchar(max) = Null ,                    
@CustomerNumber varchar(100) = null ,              
@ParentID bigint = 0,          
@Latitude Float = NULL,        
@Longitude Float = NULL,        
@Ranking varchar(5)=null,              
@IsDeleted bit,    
@CustomerCreatedDate Datetime = null, 
 
@YTDCurrentYear Decimal(18,2) =  null,
@YTDLastYear Decimal(18,2) =  null,  
@YTDCasesCurrentYear int = null,  
@YTDCasesLastYear int =  null,  
@VarianceYTD Decimal(18,2) =  null,  
@VarianceMTD Decimal(18,2) = null     
AS                                    
BEGIN                                    
      
  DECLARE @RegionID INT                                  
  DECLARE @ZoneID INT                      
  Select  @RegionID = 0                  
  Select  @ZoneID = 0                            
  Declare @SingleParentCustomerId Bigint                                 
                                
  SELECT @RegionID = [dbo].[GetRegionID](@TerritoryID)                                  
  SELECT @ZoneID = [dbo].[GetZoneID](@RegionID)                                  
      
           
                                        
    --Declare @GetPhysicalStateId int                                
    --Select @GetPhysicalStateId = IsNull(StateID,0) From CityMaster Where CityID = @PhysicalAddressCityID                                
                                    
    --Declare @GetMailingAddressStateId int                                
    --Select @GetMailingAddressStateId = IsNull(StateID,0) From CityMaster Where CityID = @MailingAddressCityID                                
                                    
    --Declare @GetShippingStateId int                                
    --Select @GetShippingStateId = IsNull(StateID,0) From CityMaster Where CityID = @ShippingAddressCityID                         
                                    
                                    
                                    
Select @DistributorID = 0                                    
SELECT @DistributorID = CustomerID From CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceDistributorCustomerID                                    
                                    
 BEGIN TRANSACTION                                    
  BEGIN TRY                                    
                                    
IF (@Mode = 0)                                    
   BEGIN                                    
    IF NOT EXISTS (SELECT TOP 1                                    
      *                                    
     FROM CustomerMaster cm                                    
     WHERE cm.DeviceCustomerID = @DeviceCustomerID)                               
    BEGIN                                    
                                    
     Set @IsExported = 0                              
                                    
                                    
     INSERT INTO CustomerMaster (CustomerName, AccountType, DistributorID, AccountResponsibility,AccountClassification, Fax,                                    
     Phone, EmailID, Team, TerritoryID,RegionID, ZoneID, [Broker],                                    
     AssociatedInternalSalesGuy,Buyer, ContactName, ContactRole, ContactEmail, ContactPhone,                                    
     StoreCount, SupplyChainID, ManagerName, GeneralComments, ImportedFrom,                                    
     DeviceCustomerID, IsExported, PhysicalAddress, PhysicalAddressCity, PhysicalAddressStateID,                                    
     PhysicalAddressZipCode, MailingAddress, MailingAddressCity, MailingAddressStateID,                                    
      MailingAddressZipCode,ShippingAddress, ShippingAddressCity, ShippingAddressStateID,                                    
       ShippingAddressZipCode, CreatedDate,CreatedBy, UpdatedBy,DeviceDistributorCustomerID,isCreatePermanent,Ranking,IsDeleted,Longitude,Latitude)
       
      VALUES (@CustomerName, @AccountType, @ParentID, @AccountResponsibility,@AccountClassification,@Fax,                                     
      @Phone, @EmailID, @Team, @TerritoryID, @RegionID, @ZoneID, @Broker, @AssociatedInternalSalesGuy,@Buyer                                  
      ,@ContactName, @ContactRole, @ContactEmail, @ContactPhone, @StoreCount,                                    
       @SupplyChainID, @ManagerName, @GeneralComments, @ImportedFrom, @DeviceCustomerID,                                     
       @IsExported, @PhysicalAddress, @PhysicalAddressCityID, @PhysicalAddressStateID,                                    
        @PhysicalAddressZipCode, @MailingAddress, @MailingAddressCityID, @MailingAddressStateID,                                    
         @MailingAddressZipCode, @ShippingAddress, @ShippingAddressCityID, @ShippingAddressStateID,                                    
          @ShippingAddressZipCode, @CustomerCreatedDate, @CreatedBy,@CreatedBy,@DeviceDistributorCustomerID,@IsCreatePermanent,@Ranking,@IsDeleted,@Longitude,@Latitude)
                                            
                                    
                                    
     SELECT                                    
      @CustomerId = SCOPE_IDENTITY()                                 
                                   
                             Update CustomerMaster Set DeviceCustomerID = CAST(CustomerID as varchar)  where DeviceCustomerID is null Or Len(DeviceCustomerID) = 0                        
--Update CustomerMaster Set CustomerNumber = CAST(CustomerID as varchar)  where CustomerNumber is null Or Len(CustomerNumber) = 0                                              
                         
                                  
  --Set @CustomerParentID = '2,3'                                   
  If(LEN(@SupplyChainIds) > 0)                              
  Begin                                
  Declare c1 Cursor Read_only                                     
  For                  
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                                    
  Open c1                                    
  Fetch Next From c1 Into @SingleParentCustomerId                                    
                                      
  While @@FETCH_STATUS = 0                                 
  Begin                                   
                                    
  INSERT INTO dbo.[Supply_Chain]                                  
          ( CustomerID ,                                  
            CustomerParentID ,                                  
            CreateDate ,                    
            UpdateDate                                  
          )                                  
  VALUES  ( @CustomerId ,                                
            @SingleParentCustomerId ,                                
            [dbo].[GetCDate]() ,                                
           [dbo].[GetCDate]()                                 
          )                                 
                                            
  Fetch Next From c1 Into @SingleParentCustomerId                                    
  End                                    
  Close C1                                    
  Deallocate C1                                
  End                                    
     --INSERT INTO  dbo.AccountClassificationTypeMaster                                   
     --        ( AccountClassificationName,                                
     --         UpdateDate)                                  
     --VALUES  (@AccountClassification,                                 
     --         [dbo].[GetCDate]() )                                  
     --IF (LEN(@CustomerDocumentName) > 0)                                    
     --BEGIN                                    
     -- DECLARE @FileName VARCHAR(200)                                    
     -- DECLARE C1 CURSOR READ_ONLY FOR                             
     -- SELECT                                    
     --  items                                    
     -- FROM [dbo].fnSplitString(@CustomerDocumentName, ',')                                    
                                    
     -- OPEN C1                                    
     -- FETCH NEXT FROM C1 INTO @FileName                                    
     -- WHILE @@fetch_status = 0                                    
     -- BEGIN                
     --  IF (LEN(@FileName) > 0  AND NOT EXISTS(SELECT TOP 1 CustomerDocumentID FROM CustomerDocument   WHERE CustomerID = @CustomerId AND OriginalFileName = @FileName))                                    
     --  BEGIN                                    
     --   INSERT INTO CustomerDocument (CustomerID, OriginalFileName, CustomerDocumentPath, ImportedFrom,                                    
     --   IsExported, CreateDateTime)                                    
     --    VALUES (@CustomerId, @FileName, @FileName, 3, 0, [dbo].[GetCDate]())                                    
     --  END                                    
     --  FETCH NEXT FROM C1 INTO @FileName                                    
     -- END                       
     -- CLOSE C1                                    
     -- DEALLOCATE C1                                    
     --END                                    
                              
     SELECT @OutPutMessage = 'Success'                                    
    END                                    
    ELSE                                    
    BEGIN                                    
     SELECT                                
      @OutPutMessage = ' Error : Customer With Same Device Customer ID already Exists '                                    
    END                                    
   END                                    
ELSE IF(@Mode = 1)                                    
   BEGIN                                    
                                       
                                   
    IF EXISTS (SELECT TOP 1                      
      *                                    
     FROM CustomerMaster cm                                    
     WHERE cm.DeviceCustomerID = @DeviceCustomerID)                                    
    BEGIN                                    
                                    
    --                                    
    UPDATE CustomerMaster SET CustomerName = @CustomerName,                                 
    AccountType = @AccountType,DistributorID = @ParentID,                           AccountResponsibility = @AccountResponsibility,                                    
    AccountClassification=@AccountClassification,                                  
    Fax = @Fax,                                    
    Phone = @Phone,EmailID = @EmailID,Team = @Team,                                    
    TerritoryID = @TerritoryID,[Broker] = @Broker,                                    
    Buyer=@Buyer,                                  
    ContactName = @ContactName,ContactRole = @ContactRole,                                    
    ContactEmail  = @ContactEmail, ContactPhone = @ContactPhone,                                    
    StoreCount = @StoreCount, SupplyChainID = @SupplyChainID,                                    
    ManagerName = @ManagerName,GeneralComments = @GeneralComments,               
    --ImportedFrom = @ImportedFrom,                                    
    --DeviceCustomerID = @DeviceCustomerID                                    
    --IsExported = @IsExported,                                  
    PhysicalAddress = @PhysicalAddress,                                    
    PhysicalAddressCity = @PhysicalAddressCityID, PhysicalAddressStateID = @PhysicalAddressStateID,                                    
    PhysicalAddressZipCode = @PhysicalAddressZipCode,MailingAddress = @MailingAddress,                                    
    MailingAddressCity = @MailingAddressCityID, MailingAddressStateID = @MailingAddressStateID,                                    
    MailingAddressZipCode = @MailingAddressZipCode,ShippingAddress = @ShippingAddress,                                    
    ShippingAddressCity = @ShippingAddressCityID,ShippingAddressStateID = @ShippingAddressStateID,                                    
    ShippingAddressZipCode = @ShippingAddressZipCode,UpdatedDate = [dbo].[GetCDate](),                                    
    DeviceDistributorCustomerID = @DeviceDistributorCustomerID,                                    
    UpdatedBy = @CreatedBy,                                
    isCreatePermanent=@IsCreatePermanent,              
    Ranking=@Ranking,              
    IsDeleted =@IsDeleted       ,        
    Latitude = @Latitude ,        
    Longitude = @Longitude ,      
    IsExported =  0 
    WHERE DeviceCustomerID = @DeviceCustomerID                                    
                         
   Update CustomerMaster Set DeviceCustomerID = CAST(CustomerID as varchar)  where DeviceCustomerID is null Or Len(DeviceCustomerID) = 0                        
--Update CustomerMaster Set CustomerNumber = CAST(CustomerID as varchar)  where CustomerNumber is null Or Len(CustomerNumber) = 0                                              
                                 
    SELECT @OutPutMessage = 'Success'                                    
    SELECT @CustomerId = CustomerID From CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerID                         
     --Added by shanil because need to send Supply_chain to sugar when ay customer update from ipad      
  Update Supply_Chain set UpdateDate = dbo.GetCDate() where  CustomerID=@CustomerId                                
    --                                    
    --                                  
    --UPDATE dbo.AccountClassificationTypeMaster SET AccountClassificationName = @AccountClassification                                  
                                  
   If(LEN(@SupplyChainIds) > 0)                              
  Begin                                
  Declare c1 Cursor Read_only                                     
  For                                    
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                                    
  Open c1                                    
  Fetch Next From c1 Into @SingleParentCustomerId                                    
                                      
  While @@FETCH_STATUS = 0                                    
  Begin                                   
                                    
 if not exists( select top 1 * from supply_chain where CustomerID=@CustomerId and CustomerParentID=@SingleParentCustomerId)                                
                                 
 begin                                
  INSERT INTO dbo.[Supply_Chain]                                  
          ( CustomerID ,                                  
            CustomerParentID ,                                  
            CreateDate ,                                  
            UpdateDate                                  
          )                                  
  VALUES  ( @CustomerId ,             
            @SingleParentCustomerId ,                                
            [dbo].[GetCDate]() ,                                
           [dbo].[GetCDate]()                                 
          )                                 
                                            
 end                                
                                            
  Fetch Next From c1 Into @SingleParentCustomerId                                    
  End                                    
  Close C1                                    
  Deallocate C1                                
    End                                       
                       
     IF (LEN(@CustomerDocumentName) > 0)                                    
     BEGIN                                    
      DECLARE @FileNameEdit VARCHAR(200)                                    
      DECLARE C1 CURSOR READ_ONLY FOR                                    
      SELECT                                    
       items                                    
      FROM [dbo].fnSplitString(@CustomerDocumentName, ',')                                    
                                    
      OPEN C1                                    
      FETCH NEXT FROM C1 INTO @FileNameEdit               
      WHILE @@fetch_status = 0                                    
      BEGIN                                    
     --  IF (LEN(@FileNameEdit) > 0 AND NOT EXISTS(SELECT TOP 1 CustomerDocumentID FROM CustomerDocument   WHERE CustomerID = @CustomerId AND OriginalFileName = @FileNameEdit))                                    
     --  BEGIN                                    
        INSERT INTO CustomerDocument (CustomerID, OriginalFileName, CustomerDocumentPath, ImportedFrom,                                    
        IsExported, CreateDateTime)                                    
         VALUES (@CustomerId, @FileNameEdit, @FileNameEdit, @ImportedFrom, 0, [dbo].[GetCDate]())                                    
     --  END                                    
       FETCH NEXT FROM C1 INTO @FileNameEdit                                    
      END                                  
      CLOSE C1                                    
      DEALLOCATE C1          
     END                                    
                                         
    END                                    
    ELSE                                    
    BEGIN                                    
    SELECT                                    
      @OutPutMessage = ' Error : Customer With Device Customer ID Not Exists '                                    
                                        
    END                                    
                                        
                                       
   END                                    
  COMMIT TRANSACTION                                    
 END TRY                                
 BEGIN CATCH                                    
  SELECT                                    
   @OutPutMessage =  ERROR_MESSAGE()                                     
  ROLLBACK TRANSACTION                                    
 END CATCH                                    
                                    
END       
GO




Alter PROCEDURE [dbo].[GetCustomerDetailForSugarPagging] --0     
     @Pagging int= 0        
AS        
BEGIN        
declare @startPage int = @Pagging * 500    
declare @endPage int = (@Pagging * 500) + 500    
    
Declare @dtLastSunc DateTime           
   Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Users'          
           
  SELECT  *    
FROM    (    
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CustomerID ) AS RowNum,*     
  from      
   (select c.[CustomerID]      
      ,c.[CustomerName]      
      ,c.[CustomerNumber]      
      ,c.[AccountType]      
      ,c.[DeviceCustomerID]      
      ,cm.[SugarCustomerId] as [DistributorID]      
      ,c.[DeviceDistributorCustomerID]      
      ,c.[AccountResponsibility]      
      ,ac.AccountClassificationName as AccountClassification      
      ,c.[Fax]      
      ,c.[Phone]      
      ,c.[EmailID]      
      ,c.[Team]      
      ,zm.sugarzoneid as [ZoneID]      
      ,rm.Sugar_regionid as [RegionID]      
      ,TM.Sugar_territoryid  as TerritoryID      
      ,c.[Broker]      
      ,c.[AssociatedInternalSalesGuy]      
      ,c.[Buyer]      
      ,c.[ContactName]      
      ,c.[ContactRole]      
      ,c.[ContactEmail]      
      ,c.[ContactPhone]      
      ,c.[StoreCount]      
      ,cm1.[SugarCustomerId] as [SupplyChainID]      
      ,c.[ManagerName]      
      ,c.[GeneralComments]      
      ,c.[ImportedFrom]      
      ,c.[IsExported]      
      ,c.[PhysicalAddress]      
      ,c.[PhysicalAddressCity]      
      ,SM1.StateCode as [PhysicalAddressState]      
      ,c.[PhysicalAddressZipCode]      
      ,c.[MailingAddress]      
      ,c.[MailingAddressCity]      
      ,SM.StateCode as [MailingAddressState]      
      ,c.[MailingAddressZipCode]      
      ,c.[ShippingAddress]      
      ,c.[ShippingAddressCity]      
      ,SM2.StateCode as[ShippingAddressState]      
      ,c.[ShippingAddressZipCode]      
      ,c.[CreatedDate]      
      ,(select dbo.[fnGetCustomerAssignToByTerritory](c.TerritoryID)) as [CreatedBy]      
      ,c.[UpdatedDate]      
      ,umu.sugar_userid as [UpdatedBy]      
      ,c.[SugarCustomerId]      
      ,c.[isCreatePermanent]      
   ,c.ranking    
   ,c.IsDeleted 
   ,c.YTDCurrentYear
,c.YTDLastYear
,c.YTDCasesCurrentYear
,c.YTDCasesLastYear
,c.VarianceYTD
,c.VarianceMTD
  FRom customermaster as c      
  left outer join AccountClassificationTypeMaster ac ON ac.AccountClassificationID= c.AccountClassification    
  left outer join usermaster umu ON umu.userid = c.UpdatedBy    
  left outer join  Supply_chain  sc ON sc.customerid = c.SupplyChainID    
   left outer join  customermaster  cm ON cm.Customerid = c.[DistributorID]    
   left outer join  customermaster  cm1 ON cm1.Customerid = sc.customerid    
    left outer join  territorymaster TM ON TM.territoryid= c.TerritoryID     
      
      
  left outer join regionmaster rm ON rm.regionid = c.RegionID    
  left outer join zonemaster zm ON zm.Zoneid = c.Zoneid    
  left outer join stateMaster SM ON SM.StateId = c.MailingAddressStateID    
  left outer join stateMaster SM1 ON SM1.StateId = c.PhysicalAddressStateID    
  left outer  join stateMaster SM2 ON SM2.StateId = c.ShippingAddressStateID    
      
      
  Where  (c.[DistributorID] is NOT null and c.[DistributorID] <>'' and c.[DistributorID] <>0 ) AND (c.UpdatedDate > @dtLastSunc)) t    
  ) AS RowConstrainedResult    
WHERE   RowNum >= @startPage    
    AND RowNum < @endPage     
ORDER BY RowNum    
END   
GO
     
  
Alter PROCEDURE [dbo].[GetParentCustomerDetailForSugarPagging]-- 0     
     @Pagging int= 0        
AS        
BEGIN        
declare @startPage int = @Pagging * 500    
declare @endPage int = (@Pagging * 500) + 500    
    
Declare @dtLastSunc DateTime           
   Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Users'          
           
  SELECT  *    
FROM    (    
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CustomerID ) AS RowNum,*     
  from      
   (select c.[CustomerID]      
      ,c.[CustomerName]      
      ,c.[CustomerNumber]      
      ,c.[AccountType]      
      ,c.[DeviceCustomerID]      
      ,cm.[SugarCustomerId] as [DistributorID]      
      ,c.[DeviceDistributorCustomerID]      
      ,c.[AccountResponsibility]      
      ,ac.AccountClassificationName as AccountClassification      
      ,c.[Fax]      
      ,c.[Phone]      
      ,c.[EmailID]      
      ,c.[Team]      
      ,zm.sugarzoneid as [ZoneID]      
      ,rm.Sugar_regionid as [RegionID]      
      ,TM.Sugar_territoryid  as TerritoryID      
      ,c.[Broker]      
      ,c.[AssociatedInternalSalesGuy]      
      ,c.[Buyer]      
      ,c.[ContactName]      
      ,c.[ContactRole]      
      ,c.[ContactEmail]      
      ,c.[ContactPhone]      
      ,c.[StoreCount]      
      ,cm1.[SugarCustomerId] as [SupplyChainID]      
      ,c.[ManagerName]      
      ,c.[GeneralComments]      
      ,c.[ImportedFrom]      
      ,c.[IsExported]      
      ,c.[PhysicalAddress]      
      ,c.[PhysicalAddressCity]      
      ,SM1.StateCode as [PhysicalAddressState]      
      ,c.[PhysicalAddressZipCode]      
      ,c.[MailingAddress]      
      ,c.[MailingAddressCity]      
      ,SM.StateCode as [MailingAddressState]      
      ,c.[MailingAddressZipCode]      
      ,c.[ShippingAddress]      
      ,c.[ShippingAddressCity]      
      ,SM2.StateCode as[ShippingAddressState]      
      ,c.[ShippingAddressZipCode]      
      ,c.[CreatedDate]      
      ,(select dbo.[fnGetCustomerAssignToByTerritory](c.TerritoryID)) as [CreatedBy]      
      ,c.[UpdatedDate]      
      ,umu.sugar_userid as [UpdatedBy]      
      ,c.[SugarCustomerId]      
      ,c.[isCreatePermanent]      
    ,c.ranking    
    ,c.IsDeleted 
       ,c.YTDCurrentYear
,c.YTDLastYear
,c.YTDCasesCurrentYear
,c.YTDCasesLastYear
,c.VarianceYTD
,c.VarianceMTD   
  FRom customermaster as c      
  left outer join AccountClassificationTypeMaster ac ON ac.AccountClassificationID= c.AccountClassification    
  left outer join usermaster umu ON umu.userid = c.UpdatedBy    
  left outer join  Supply_chain  sc ON sc.customerid = c.SupplyChainID    
   left outer join  customermaster  cm ON cm.Customerid = c.[DistributorID]    
   left outer join  customermaster  cm1 ON cm1.Customerid = sc.customerid    
    left outer join  territorymaster TM ON TM.territoryid= c.TerritoryID     
      
      
  left outer join regionmaster rm ON rm.regionid = c.RegionID    
  left outer join zonemaster zm ON zm.Zoneid = c.Zoneid    
  left outer join stateMaster SM ON SM.StateId = c.MailingAddressStateID    
  left outer join stateMaster SM1 ON SM1.StateId = c.PhysicalAddressStateID    
  left outer  join stateMaster SM2 ON SM2.StateId = c.ShippingAddressStateID    
      
      
      
  Where (c.[DistributorID] is null or c.[DistributorID] ='' OR c.[DistributorID] =0 )  and (c.UpdatedDate > @dtLastSunc )) t    
  ) AS RowConstrainedResult    
WHERE   RowNum >= @startPage    
    AND RowNum < @endPage     
ORDER BY RowNum    
END        
  
  GO
  
  Alter Table OrderMaster
Add PurchaseOrderNumber varchar(500)
GO


     
         
Alter PROCEDURE [dbo].[AddOrder]                                                        
 @CustomerComment VARCHAR(1000) =  Null,                                                        
 @CustomerDeviceDistributorID VARCHAR(500)= Null,                                                        
 @DeviceCustomerId VARCHAR(250) = NULL,                                                        
 @CustomerShippingCityID varchar(500) = null,                                  
 @CustomerShippingZipCode VARCHAR(50) = NULL,                                                        
 @CustomerSignatureFileName VARCHAR(250) = NULL,                                                        
 @CustomStatement VARCHAR(1000) = NULL,                                                        
 @DeviseOrderID VARCHAR(250) = NULL,                                                        
 @OrderEmailReceipients VARCHAR(500) = NULL,                                                        
 @OrderAddress VARCHAR(1000) = NULL,                                                        
 @OrderCityID varchar(500) = null,                                  
 @OrderZipCode VARCHAR(50) = NULL,                                                        
 @PreBookShipDate DATETIME = NULL,                                                        
 @RepublicSalesRepositoty VARCHAR(250) = NULL,                                                        
 @RetailerLicense VARCHAR(1000) = NULL,                                                        
 @RetailerSalesTaxCertificate VARCHAR(250) = NULL,                                                        
 @SalesType INT = 0,                                                        
 @ImportedFrom INT = 0,                                                        
 @IsOrderEmailSent BIT = 0,                                                        
 @IsOrderConfirmed BIT = 0,                                                        
 @CreatedBy BIGINT = 0,                                                        
 @UpdateBy BIGINT = 0,                                                        
 @OrderId BIGINT = 0 OUTPUT,                                                        
 @OutputMessage VARCHAR(500) = Null OUTPUT,                                                  
 @CustomerName VARCHAR(500) = NULL,                                                
 @SellerName VARCHAR(500) = NULL,                                                
 @SellerRepTobaccoPermitNo VARCHAR(500) = null  ,                                              
 @OrderDetails VARCHAR(MAX) = null ,                                            
 @CustomerSignatureFilePath VARCHAR(250) = null ,                                          
 @OpenOrderstatus BIT=null,                                           
 @InvoiceNumber VARCHAR(50)='',                                          
 @OrderNumber VARCHAR(50)='',                                          
 @OrderStateId INT = 0,                                        
 @CustomerShippingStateID INT = 0,                                        
 @StateTobaccoLicense varchar(250) = '' ,                        
 @OrderDate DATETIME = NULL ,                      
 @ParentID bigint = 0,      
 @GrandTotal Decimal(18,2) = 0  ,  
 @CreateDateTime Datetime = null,
 @PurchaseOrderNumber varchar(500) = null
                    
AS                                                        
BEGIN                                                        
                                                        
BEGIN TRANSACTION                                                            
  BEGIN TRY                                                           
                                                          
                                                     
  --DistributorDirectCustomer = 1,                                                    
  --InDirectCustomer = 2                                                    
                                                                     
 --SELECT * FROM CustomerMaster cm WHERE cm.AccountType = 2                                                    
                                            
DECLARE @TerritoryID Int                    
DECLARE @RegionID INT                                            
DECLARE @ZoneID INT              
                                  
                                  
                                            
Select @TerritoryID = 0              
Select @RegionID  = 0                            
Select @ZoneID  = 0                            
                                        
SELECT @TerritoryID = isnull(cm.TerritoryID,0) From CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerId                                          
SELECT @RegionID = [dbo].[GetRegionID](@TerritoryID)                                            
SELECT @ZoneID = [dbo].[GetZoneID](@RegionID)                                            
                
If(@RegionID is null)            
Begin            
 Set @RegionID = 0            
End                                              
            
If(@ZoneID is null)            
Begin            
 Set @ZoneID = 0            
End                                              
            
                                                 
DECLARE @IsValid BIT                                                    
Select @IsValid  = 1                                                    
                                                    
Declare @AccountType Int                                                    
DECLARE @CustomerID BIGINT                                                       
DECLARE @DeviceDistributorID VARCHAR(200)                                                  
SELECT @CustomerID = CustomerID, @AccountType = AccountType FROM CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerId                                                        
                                                        
                                                        
SELECT @DeviceDistributorID = cm.DeviceDistributorCustomerID FROM CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerId                                     
                                                    
DECLARE @DistributorID BIGINT                                                        
SELECT @DistributorID = 0                                                    
SELECT @DistributorID = CustomerID FROM CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceDistributorID                                                        
                                                     
--IF(@CustomerDeviceDistributorID IS NULL)                                                    
--BEGIN                                                    
--  SELECT @CustomerDeviceDistributorID = DeviceCustomerID From CustomerMaster cm WHERE cm.DeviceDistributorCustomerID = @DeviceDistributorID                                                    
--END                                                    
                                                         
--IF(@AccountType = 2 And @ParentID = 0)                                                    
--BEGIN                                                    
--  SELECT @OutputMessage = 'In case of Indirect Customer - Supplier id is required'                                                     
--  Select @IsValid  = 0                                                    
                                                      
                                                      
--END                                                    
--ELSE                                                    
--Begin              
          
--If (@OpenOrderstatus is null)          
--Begin          
-- Set @OpenOrderstatus = 0          
--End          
                                                 
  INSERT INTO OrderMaster (CustomerID,CustomerDistributorID, CustomerDeviceDistributorID,DeviceOrderID,DeviceCustomerID,                                                        
  SalesType,ImportedFrom, OrderAddress, OrderCityId, OrderZipCode,                                                        
  RetailerLicense, RetailerSalesTaxCertificate, RepublicSalesRepository, CustomStatement, EmailRecipients,                                                        
  IsOrderEmailSent,IsOrderConfirmed,CreatedDate,CreatedBy,UpdatedDate,                                                        
  UpdatedBy,PrebookShipDate,CustomerName ,SellerName ,SellerRepTobaccoPermitNo, CustomerSignatureFilePath,                                          
  ZoneID, RegionID, TerritoryID,OpenOrderstatus,InvoiceNumber,OrderNumber ,OrderStateId,                                     
  CustomerShippingStateID, StateTobaccoLicense,  CustomerShippingCityID,CustomerComment,      
  CustomerShippingZipCode,OrderDate, GrandTotal , IsExported , PurchaseOrderNumber                                
  )                                 
  VALUES(@CustomerID,@ParentID,@DeviceDistributorID,@DeviseOrderID,@DeviceCustomerId,                                                        
  @SalesType,@ImportedFrom,@OrderAddress, @OrderCityID, @OrderZipCode,                                                        
  @RetailerLicense, @RetailerSalesTaxCertificate, @RepublicSalesRepositoty, @CustomStatement,@OrderEmailReceipients,                                                        
  @IsOrderEmailSent,@IsOrderConfirmed, @CreateDateTime,@CreatedBy,[dbo].[GetCDate](),                                                        
  @UpdateBy,@PreBookShipDate,@CustomerName , @SellerName,  @SellerRepTobaccoPermitNo ,@CustomerSignatureFilePath,                                          
   @ZoneID,@RegionID,@TerritoryID,@OpenOrderstatus,@InvoiceNumber,@OrderNumber  ,@OrderStateId ,                                    
  @CustomerShippingStateID, @StateTobaccoLicense,@CustomerShippingCityID,@CustomerComment ,      
  @CustomerShippingZipCode,@OrderDate, @GrandTotal,0 ,@PurchaseOrderNumber                       
  )                                                        
                                                          
   SELECT @OrderId = SCOPE_IDENTITY()                                                            
                                                 
                                                 
                                                 
                                              
IF (LEN(@OrderDetails) > 0)                                              
BEGIN                                          
 DECLARE @SingleOrder VARCHAR(200)                                              
 DECLARE C1 CURSOR READ_ONLY FOR                                              
 SELECT                                              
  items                                              
 FROM [dbo].fnSplitString(@OrderDetails, '|')                                              
                                              
 OPEN C1                                              
 FETCH NEXT FROM C1 INTO @SingleOrder                                              
 WHILE @@fetch_status = 0                                              
 BEGIN                                              
                                              
  DECLARE @CategoryIdOrder BIGINT                                              
  DECLARE @BrandStyleIdOrder BIGINT                                              
  DECLARE @ProductIdOrder BIGINT                                              
  DECLARE @QuantityOrder INT                                              
  DECLARE @PriceOrder DECIMAL(18, 2)                                              
  DECLARE @Units varchar(10)          
  DECLARE @CounterOrder Int                                         
  SET @CounterOrder = 0                                              
                                                
  DECLARE @SingleItem VARCHAR(200)                                              
  DECLARE C2 CURSOR READ_ONLY FOR                                              
  SELECT                                              
   items                         
  FROM [dbo].fnSplitString(@SingleOrder, ',')                                              
                                              
  OPEN C2                                              
  FETCH NEXT FROM C2 INTO @SingleItem                                              
  WHILE @@fetch_status = 0                      
  BEGIN                                              
   IF(@CounterOrder = 0)                                              
   BEGIN                                              
    SET @CategoryIdOrder = Cast(@SingleItem as Bigint)                                              
   END                                              
   ELSE IF(@CounterOrder = 1)                                              
   BEGIN                                              
    SET @BrandStyleIdOrder = Cast(@SingleItem as Bigint)                                              
   END                                              
   ELSE IF(@CounterOrder = 2)                                              
   BEGIN                                              
    SET @ProductIdOrder = Cast(@SingleItem as Bigint)                                              
   END                 ELSE IF(@CounterOrder = 3)                                              
   BEGIN                                              
    SET @QuantityOrder = Cast(@SingleItem as Int)                                              
   END                
   ELSE IF(@CounterOrder = 4)               
   BEGIN                                              
    SET @PriceOrder = Cast(@SingleItem as DECIMAL(18,2))                                              
   End                    
   ELSE IF(@CounterOrder = 5)                                              
   BEGIN                                              
    SET @Units = Cast(@SingleItem as varchar(10))                                              
   End                    
             
                                                
   SET @CounterOrder = @CounterOrder + 1                                              
   --PRINT CAST(@Counter AS VARCHAR)                                              
   --PRINT @SingleItem                   
   FETCH NEXT FROM C2 INTO @SingleItem                                              
  END                                              
  CLOSE C2                                              
  DEALLOCATE C2                                              
  PRINT 'catid' + CAST(@CategoryIdOrder AS VARCHAR)                                              
   PRINT 'brandid' + CAST(@BrandStyleIdOrder AS VARCHAR)                            
   PRINT 'producitd' + CAST(@ProductIdOrder AS VARCHAR)                                              
   PRINT 'Quantity' + CAST(@QuantityOrder AS VARCHAR)                                              
   PRINT 'Price' + CAST(@PriceOrder AS VARCHAR)                                              
   PRINT ('--')                                              
  --PRINT CAST(@CategoryId AS VARCHAR)                                              
            Select @CategoryIdOrder = Isnull(CatID,0) From ProductMaster Where ProductID = @ProductIdOrder                                       
  Select @BrandStyleIdOrder = Isnull(BrandID,0) From ProductMaster Where ProductID = @ProductIdOrder                                       
                      
  Declare @StyleId Bigint = 0                    
  Select @StyleId = Isnull(StyleID,0) From ProductMaster Where ProductID = @ProductIdOrder                     
                       
  INSERT Into OrderDetail(OrderId,CategoryID,BrandIStyleID,StyleID,ProductID,Quantity,                                                  
 Price,CreatedDate,UpdatedDate,Units) values (@OrderId,@CategoryIdOrder,@BrandStyleIdOrder,@StyleId,@ProductIdOrder,@QuantityOrder,                                                  
 @PriceOrder,[dbo].[GetCDate](),[dbo].[GetCDate](),@Units)                                             
                           
   DECLARE @ProductID BIGINT=0                                          
 SET @ProductID=@ProductIdOrder                                          
   DECLARE @LastDistributionRecordDate DATETIME=NULL                                          
   DECLARE @CustomerDistributerID BIGINT = 0                                          
    SELECT @CustomerDistributerID = DistributorID FROM CustomerMaster cm WHERE cm.DeviceDistributorCustomerID = @DeviceDistributorID                                              
                            
                            
                            
   IF(@CustomerID != 0 And @AccountType = 2)                                          
    BEGIN                                          
  IF (NOT EXISTS(SELECT TOP 1 LastDistributionRecordDate FROM CustomerProduct WHERE  CustomerID=@CustomerID AND ProductID=@ProductID))                       
  BEGIN                                           
   INSERT INTO CustomerProduct(CustomerID, ProductID, LastDistributionRecordDate,UpdateDate)                                           
   VALUES(@CustomerID, @ProductID, @OrderDate,[dbo].[GetCDate]())                                           
  END                                           
  ELSE                                           
  BEGIN                                           
   SET @LastDistributionRecordDate=(SELECT TOP 1 LastDistributionRecordDate FROM CustomerProduct WHERE CustomerID=@CustomerID AND ProductID=@ProductID)                                          
   UPDATE  CustomerProduct                                      
   SET LastDistributionRecordDate = @LastDistributionRecordDate,                                          
    CustomerID=@CustomerID,                                          
    ProductID=@ProductID,                                          
    UpdateDate=[dbo].[GetCDate]()              
   WHERE CustomerID=@CustomerID                                          
  END                                             
    END                                          
                                              
                                                    
  FETCH NEXT FROM C1 INTO @SingleOrder                                              
 END                                             
 CLOSE C1                                              
 DEALLOCATE C1                                              
END                                              
 --  Update ordermaster set GrandTotal = (select sum(isnull(Quantity,0)*isnull(Price,0)) from orderdetail where orderid=@OrderId)                            
 --where orderid=@OrderId        
       
                              
   SELECT @OutputMessage = 'success'                                                      
   SELECT @CustomerName  = CustomerName FROM CustomerMaster cm  WHERE cm.CustomerID = @CustomerID                                                  
--End                                                      
COMMIT TRANSACTION                                                           
END TRY                                                            
BEGIN CATCH                                                            
SELECT @OutputMessage = ERROR_MESSAGE()                                                
                                                       
    ROLLBACK TRANSACTION                                                            
                                                
END CATCH                                                            
END     
GO

Alter Procedure [dbo].[GetOrderDetailsForSugarPagging]     
           @Pagging int= 0                 
as                        
Begin               
declare @startPage int = @Pagging * 500            
declare @endPage int = (@Pagging * 500) + 500            
                     
                        
  Declare @dtLastSunc DateTime                       
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Orders'                      
                        
  SELECT  *            
FROM    (            
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.orderid ) AS RowNum,*             
  from              
   (Select om.OrderID,                 
 om.Ordernumber,            
  UM.UserName as UserName,                        
  UM.sugar_userid as SugarUserId,            
  CM.SugarCustomerID as SugarCustomerID,            
  CM.CustomerID, om.SellerName, om.CustomerName, om.SellerRepTobaccoPermitNo , om.OrderAddress,                        
 om.OrderCityId   as OrderAddressCity,                        
 SM.StateCode as OrderAddressState,              
    om.OrderZipCode as OrderPostalCode,                        
     (Select Top 1 SugarCustomerId From CustomerMaster Where CustomerId = om.CustomerDistributorID) as Distributor,            
  om.SalesType,    
  StateTobaccoLicense as StateTobaccoLicense,                        
  om.RetailerLicense as  RetailerLicense,             
  om.CustomerShippingCityID as  CustomerPhysicalCityName,                      
              
  SM1.StateCode as CustomerPhysicalStateName,                        
              
  om.CustomerShippingZipCode as CustomerPhysicalAddressZipCode,             
                         
  om.RetailerSalesTaxCertificate as RetailerSalesTaxCertificate,                        
  om.CustomStatement as CustomStatement,                        
  om.SellerRepTobaccoPermitNo as RepublicTobaccoPermit,                        
  om.RepublicSalesRepository as RepublicSalesRepository,                
  om.EmailRecipients as EmailTo,                        
  om.CustomerSignatureFilePath as CustomerSignature,                        
  om.CustomerComment as Comment,                        
  0 as Discount,                        
  isnull(om.InvoiceNumber,0) as InvoiceNumber,            
  om.GrandTotal,            
  om.SugarCRMOrderID,      
  om.OrderDate,      
  om.PrebookShipdate,      
  om.OpenOrderstatus,  
  om.CreatedDate ,
  om.PurchaseOrderNumber   
  From OrderMaster as om                        
 inner join CustomerMaster as CM on cm.CustomerID = om.CustomerID                        
 left outer join CustomerMaster as DCM on DCM.CustomerID = CM.DistributorID                        
 left outer join UserMaster UM on UM.USerID = om.createdby            
 left outer join StateMaster SM on SM.StateId= om.OrderStateId            
 left outer join StateMaster SM1 on SM1.StateId= om.CustomerShippingStateID            
             
 Where  ( (om.UpdatedDate >= @dtLastSunc))) t            
  ) AS RowConstrainedResult            
WHERE   RowNum >= @startPage            
    AND RowNum < @endPage             
ORDER BY RowNum            
END      
GO


--Window Service Changes --05/28/2015


Alter Table Supply_Chain 
Add IsExport bit Not null Default(0)
Go

      
        
Alter PROCEDURE [dbo].[InsertCustomer]                                     
@Mode INT = 0,                                      
@AccountType INT = 0,                                      
@Team INT = 0,                                      
@StoreCount INT = 0,                                      
@ImportedFrom INT = 0,                                      
@IsExported BIT = 0,                                      
                                      
@CustomerName VARCHAR(500) = NULL,                                      
@DistributorID varchar(500) = null,                            
@AccountResponsibility VARCHAR(250) = NULL,                                      
@AccountClassification INT=0,                            
@Fax VARCHAR(100) = NULL,                                      
@Phone VARCHAR(100) = NULL,                                      
@EmailID VARCHAR(300) = NULL,                                      
                                      
@TerritoryID INT = NULL,                                      
@Broker VARCHAR(500) = NULL,                                       
@AssociatedInternalSalesGuy varchar(500) = Null,          
@Buyer VARCHAR(500) = NULL,                                      
@ContactName VARCHAR(200) = NULL,                                      
@ContactRole VARCHAR(100) = NULL,                                      
@ContactEmail VARCHAR(300) = NULL,                                      
@ContactPhone VARCHAR(100) = NULL,                                      
                                      
@SupplyChainID BIGINT = NULL,                                      
@ManagerName VARCHAR(500) = NULL,                                      
@GeneralComments VARCHAR(500) = NULL,                                      
                                      
@DeviceCustomerID VARCHAR(200) = NULL,                                      
                                      
                                      
@PhysicalAddress VARCHAR(1000) = NULL,                                      
@PhysicalAddressCityID varchar(500) = null,                            
@PhysicalAddressStateID INT = NULL,                                      
@PhysicalAddressZipCode VARCHAR(50) = NULL,                                      
                                      
@MailingAddress VARCHAR(1000) = NULL,                                      
@MailingAddressCityID varchar(500) = null,                                    
@MailingAddressStateID INT = NULL,                                      
@MailingAddressZipCode VARCHAR(50) = NULL,                                      
                                      
@ShippingAddress VARCHAR(1000) = NULL,                                      
@ShippingAddressCityID varchar(500) = null,                                   
@ShippingAddressStateID INT = NULL,                                      
@ShippingAddressZipCode VARCHAR(50) = NULL,                                      
                                      
@CreatedBy BIGINT = NULL,                                      
@CustomerDocumentName VARCHAR(4000) = NULL,                                  
@IsCreatePermanent  BIT=0,                                  
@CustomerParentID VARCHAR(MAX) = '',                                  
@CustomerId BIGINT = 0 OUTPUT,                                      
@OutPutMessage VARCHAR(200) = NULL OUTPUT,                                      
@DeviceDistributorCustomerID VARCHAR(200) = NULL ,                                
@SupplyChainIds varchar(max) = Null ,                      
@CustomerNumber varchar(100) = null ,                
@ParentID bigint = 0,            
@Latitude Float = NULL,          
@Longitude Float = NULL,          
@Ranking varchar(5)=null,                
@IsDeleted bit,      
@CustomerCreatedDate Datetime = null,   
   
@YTDCurrentYear Decimal(18,2) =  null,  
@YTDLastYear Decimal(18,2) =  null,    
@YTDCasesCurrentYear int = null,    
@YTDCasesLastYear int =  null,    
@VarianceYTD Decimal(18,2) =  null,    
@VarianceMTD Decimal(18,2) = null       
AS                                      
BEGIN                                      
        
  DECLARE @RegionID INT                                    
  DECLARE @ZoneID INT                        
  Select  @RegionID = 0                    
  Select  @ZoneID = 0                              
  Declare @SingleParentCustomerId Bigint                                   
                                  
  SELECT @RegionID = [dbo].[GetRegionID](@TerritoryID)                                    
  SELECT @ZoneID = [dbo].[GetZoneID](@RegionID)                                    
        
             
                                          
    --Declare @GetPhysicalStateId int                                  
    --Select @GetPhysicalStateId = IsNull(StateID,0) From CityMaster Where CityID = @PhysicalAddressCityID                                  
                                      
    --Declare @GetMailingAddressStateId int                                  
    --Select @GetMailingAddressStateId = IsNull(StateID,0) From CityMaster Where CityID = @MailingAddressCityID                                  
                                      
    --Declare @GetShippingStateId int                                  
    --Select @GetShippingStateId = IsNull(StateID,0) From CityMaster Where CityID = @ShippingAddressCityID                           
                                      
                                      
                                      
Select @DistributorID = 0                                      
SELECT @DistributorID = CustomerID From CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceDistributorCustomerID                                      
                                      
 BEGIN TRANSACTION                                      
  BEGIN TRY                                      
                                      
IF (@Mode = 0)                                      
   BEGIN                                      
    IF NOT EXISTS (SELECT TOP 1                                      
      *                                      
     FROM CustomerMaster cm                                      
     WHERE cm.DeviceCustomerID = @DeviceCustomerID)                                 
    BEGIN                                      
                                      
     Set @IsExported = 0                                
                                      
                                      
     INSERT INTO CustomerMaster (CustomerName, AccountType, DistributorID, AccountResponsibility,AccountClassification, Fax,                                      
     Phone, EmailID, Team, TerritoryID,RegionID, ZoneID, [Broker],                                      
     AssociatedInternalSalesGuy,Buyer, ContactName, ContactRole, ContactEmail, ContactPhone,                                      
     StoreCount, SupplyChainID, ManagerName, GeneralComments, ImportedFrom,                                      
     DeviceCustomerID, IsExported, PhysicalAddress, PhysicalAddressCity, PhysicalAddressStateID,                                      
     PhysicalAddressZipCode, MailingAddress, MailingAddressCity, MailingAddressStateID,                                      
      MailingAddressZipCode,ShippingAddress, ShippingAddressCity, ShippingAddressStateID,                                      
       ShippingAddressZipCode, CreatedDate,CreatedBy, UpdatedBy,DeviceDistributorCustomerID,isCreatePermanent,Ranking,IsDeleted,Longitude,Latitude)  
         
      VALUES (@CustomerName, @AccountType, @ParentID, @AccountResponsibility,@AccountClassification,@Fax,                                       
      @Phone, @EmailID, @Team, @TerritoryID, @RegionID, @ZoneID, @Broker, @AssociatedInternalSalesGuy,@Buyer                                    
      ,@ContactName, @ContactRole, @ContactEmail, @ContactPhone, @StoreCount,                                      
       @SupplyChainID, @ManagerName, @GeneralComments, @ImportedFrom, @DeviceCustomerID,                                       
       @IsExported, @PhysicalAddress, @PhysicalAddressCityID, @PhysicalAddressStateID,                                      
        @PhysicalAddressZipCode, @MailingAddress, @MailingAddressCityID, @MailingAddressStateID,                                      
         @MailingAddressZipCode, @ShippingAddress, @ShippingAddressCityID, @ShippingAddressStateID,                                      
          @ShippingAddressZipCode, @CustomerCreatedDate, @CreatedBy,@CreatedBy,@DeviceDistributorCustomerID,@IsCreatePermanent,@Ranking,@IsDeleted,@Longitude,@Latitude)  
                                              
                                      
                                      
     SELECT                                      
      @CustomerId = SCOPE_IDENTITY()                                   
                                     
                             Update CustomerMaster Set DeviceCustomerID = CAST(CustomerID as varchar)  where DeviceCustomerID is null Or Len(DeviceCustomerID) = 0                          
--Update CustomerMaster Set CustomerNumber = CAST(CustomerID as varchar)  where CustomerNumber is null Or Len(CustomerNumber) = 0                                                
                           
                                    
  --Set @CustomerParentID = '2,3'                                     
  If(LEN(@SupplyChainIds) > 0)                                
  Begin                                  
  Declare c1 Cursor Read_only                                       
  For                    
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                                      
  Open c1                                      
  Fetch Next From c1 Into @SingleParentCustomerId                                      
                                        
  While @@FETCH_STATUS = 0                                   
  Begin                                     
                                      
  INSERT INTO dbo.[Supply_Chain]                                    
          ( CustomerID ,                                    
            CustomerParentID ,                                    
            CreateDate ,                      
            UpdateDate,
            IsExport                                    
          )                                    
  VALUES  ( @CustomerId ,                                  
            @SingleParentCustomerId ,                                  
            [dbo].[GetCDate]() ,                                  
           [dbo].[GetCDate]() ,
           0                                  
          )                                   
                                              
  Fetch Next From c1 Into @SingleParentCustomerId                                      
  End                                      
  Close C1                                      
  Deallocate C1                                  
  End                                      
     --INSERT INTO  dbo.AccountClassificationTypeMaster                                     
     --        ( AccountClassificationName,                                  
     --         UpdateDate)                                    
     --VALUES  (@AccountClassification,                                   
     --         [dbo].[GetCDate]() )                                    
     --IF (LEN(@CustomerDocumentName) > 0)                                      
     --BEGIN                                      
     -- DECLARE @FileName VARCHAR(200)                                      
     -- DECLARE C1 CURSOR READ_ONLY FOR                               
     -- SELECT                                      
     --  items                                      
     -- FROM [dbo].fnSplitString(@CustomerDocumentName, ',')                                      
                                      
     -- OPEN C1                                      
     -- FETCH NEXT FROM C1 INTO @FileName                                      
     -- WHILE @@fetch_status = 0                                      
     -- BEGIN                  
     --  IF (LEN(@FileName) > 0  AND NOT EXISTS(SELECT TOP 1 CustomerDocumentID FROM CustomerDocument   WHERE CustomerID = @CustomerId AND OriginalFileName = @FileName))                                      
     --  BEGIN                                      
     --   INSERT INTO CustomerDocument (CustomerID, OriginalFileName, CustomerDocumentPath, ImportedFrom,                                      
     --   IsExported, CreateDateTime)                                      
     --    VALUES (@CustomerId, @FileName, @FileName, 3, 0, [dbo].[GetCDate]())                                      
     --  END                                      
     --  FETCH NEXT FROM C1 INTO @FileName                                      
     -- END                         
     -- CLOSE C1                                      
     -- DEALLOCATE C1                                      
     --END                                      
                                
     SELECT @OutPutMessage = 'Success'                                      
    END                                      
    ELSE                                      
    BEGIN                                      
     SELECT                                  
      @OutPutMessage = ' Error : Customer With Same Device Customer ID already Exists '                                      
    END                                      
   END                                      
ELSE IF(@Mode = 1)                                      
   BEGIN                                      
                                         
                                     
    IF EXISTS (SELECT TOP 1                        
      *                                      
     FROM CustomerMaster cm                                      
     WHERE cm.DeviceCustomerID = @DeviceCustomerID)                                      
    BEGIN                                      
                                      
    --                                      
    UPDATE CustomerMaster SET CustomerName = @CustomerName,                                   
    AccountType = @AccountType,DistributorID = @ParentID,                           AccountResponsibility = @AccountResponsibility,                                      
    AccountClassification=@AccountClassification,                                    
    Fax = @Fax,                                      
    Phone = @Phone,EmailID = @EmailID,Team = @Team,                                      
    TerritoryID = @TerritoryID,[Broker] = @Broker,                                      
    Buyer=@Buyer,                                    
    ContactName = @ContactName,ContactRole = @ContactRole,                                      
    ContactEmail  = @ContactEmail, ContactPhone = @ContactPhone,                                      
    StoreCount = @StoreCount, SupplyChainID = @SupplyChainID,                                      
    ManagerName = @ManagerName,GeneralComments = @GeneralComments,                 
    --ImportedFrom = @ImportedFrom,                                      
    --DeviceCustomerID = @DeviceCustomerID                                      
    --IsExported = @IsExported,                                    
    PhysicalAddress = @PhysicalAddress,                                      
    PhysicalAddressCity = @PhysicalAddressCityID, PhysicalAddressStateID = @PhysicalAddressStateID,                                      
    PhysicalAddressZipCode = @PhysicalAddressZipCode,MailingAddress = @MailingAddress,                                      
    MailingAddressCity = @MailingAddressCityID, MailingAddressStateID = @MailingAddressStateID,                                      
    MailingAddressZipCode = @MailingAddressZipCode,ShippingAddress = @ShippingAddress,                                      
    ShippingAddressCity = @ShippingAddressCityID,ShippingAddressStateID = @ShippingAddressStateID,                                      
    ShippingAddressZipCode = @ShippingAddressZipCode,UpdatedDate = [dbo].[GetCDate](),                                      
    DeviceDistributorCustomerID = @DeviceDistributorCustomerID,                                      
    UpdatedBy = @CreatedBy,                                  
    isCreatePermanent=@IsCreatePermanent,                
    Ranking=@Ranking,                
    IsDeleted =@IsDeleted       ,          
    Latitude = @Latitude ,          
    Longitude = @Longitude ,        
    IsExported =  0   
    WHERE DeviceCustomerID = @DeviceCustomerID                                      
                           
   Update CustomerMaster Set DeviceCustomerID = CAST(CustomerID as varchar)  where DeviceCustomerID is null Or Len(DeviceCustomerID) = 0                          
--Update CustomerMaster Set CustomerNumber = CAST(CustomerID as varchar)  where CustomerNumber is null Or Len(CustomerNumber) = 0                                                
                                   
    SELECT @OutPutMessage = 'Success'                                      
    SELECT @CustomerId = CustomerID From CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerID                           
     --Added by shanil because need to send Supply_chain to sugar when ay customer update from ipad        
  Update Supply_Chain set UpdateDate = dbo.GetCDate(), IsExport = 0 where  CustomerID=@CustomerId                                  
    --                                      
    --                                    
    --UPDATE dbo.AccountClassificationTypeMaster SET AccountClassificationName = @AccountClassification                                    
                                    
   If(LEN(@SupplyChainIds) > 0)                                
  Begin                                  
  Declare c1 Cursor Read_only                                       
  For                                      
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                                      
  Open c1                                      
  Fetch Next From c1 Into @SingleParentCustomerId                                      
                                        
  While @@FETCH_STATUS = 0                                      
  Begin                                     
                                      
 if not exists( select top 1 * from supply_chain where CustomerID=@CustomerId and CustomerParentID=@SingleParentCustomerId)                                  
                                   
 begin                                  
  INSERT INTO dbo.[Supply_Chain]                                    
          ( CustomerID ,                                    
            CustomerParentID ,                                    
            CreateDate ,                                    
            UpdateDate ,
            IsExport                                   
          )                                    
  VALUES  ( @CustomerId ,               
            @SingleParentCustomerId ,                                  
            [dbo].[GetCDate]() ,                                  
           [dbo].[GetCDate](),
           0                                   
          )                                   
                                              
 end                                  
                                              
  Fetch Next From c1 Into @SingleParentCustomerId                                      
  End                                      
  Close C1                                      
  Deallocate C1                                  
    End                                         
                         
     IF (LEN(@CustomerDocumentName) > 0)                                      
     BEGIN                                      
      DECLARE @FileNameEdit VARCHAR(200)                                      
      DECLARE C1 CURSOR READ_ONLY FOR                                      
      SELECT       
       items                                      
      FROM [dbo].fnSplitString(@CustomerDocumentName, ',')                                      
                                      
      OPEN C1                                      
      FETCH NEXT FROM C1 INTO @FileNameEdit                 
      WHILE @@fetch_status = 0                                      
      BEGIN                                      
     --  IF (LEN(@FileNameEdit) > 0 AND NOT EXISTS(SELECT TOP 1 CustomerDocumentID FROM CustomerDocument   WHERE CustomerID = @CustomerId AND OriginalFileName = @FileNameEdit))                                      
     --  BEGIN                                      
        INSERT INTO CustomerDocument (CustomerID, OriginalFileName, CustomerDocumentPath, ImportedFrom,                                      
        IsExported, CreateDateTime)                                      
         VALUES (@CustomerId, @FileNameEdit, @FileNameEdit, @ImportedFrom, 0, [dbo].[GetCDate]())                                      
     --  END                                      
       FETCH NEXT FROM C1 INTO @FileNameEdit                                      
      END                                    
      CLOSE C1                                      
      DEALLOCATE C1            
     END                                      
                                           
    END                                      
    ELSE                                      
    BEGIN                                      
    SELECT                                      
      @OutPutMessage = ' Error : Customer With Device Customer ID Not Exists '                                      
                                          
    END                                      
                                          
                                         
   END                                      
  COMMIT TRANSACTION                                      
 END TRY                                  
 BEGIN CATCH                                      
  SELECT                                      
   @OutPutMessage =  ERROR_MESSAGE()                                       
  ROLLBACK TRANSACTION                                      
 END CATCH                                      
                                      
END         
GO

       
           
Alter PROCEDURE [dbo].[AddOrder]                                                          
 @CustomerComment VARCHAR(1000) =  Null,                                                          
 @CustomerDeviceDistributorID VARCHAR(500)= Null,                                                          
 @DeviceCustomerId VARCHAR(250) = NULL,                                                          
 @CustomerShippingCityID varchar(500) = null,                                    
 @CustomerShippingZipCode VARCHAR(50) = NULL,                                                          
 @CustomerSignatureFileName VARCHAR(250) = NULL,                                                          
 @CustomStatement VARCHAR(1000) = NULL,                                                          
 @DeviseOrderID VARCHAR(250) = NULL,                                                          
 @OrderEmailReceipients VARCHAR(500) = NULL,                                                          
 @OrderAddress VARCHAR(1000) = NULL,                                                          
 @OrderCityID varchar(500) = null,                                    
 @OrderZipCode VARCHAR(50) = NULL,                                                          
 @PreBookShipDate DATETIME = NULL,                                                          
 @RepublicSalesRepositoty VARCHAR(250) = NULL,                                                          
 @RetailerLicense VARCHAR(1000) = NULL,                                                          
 @RetailerSalesTaxCertificate VARCHAR(250) = NULL,                                                          
 @SalesType INT = 0,                                                          
 @ImportedFrom INT = 0,                                                          
 @IsOrderEmailSent BIT = 0,                                                          
 @IsOrderConfirmed BIT = 0,                                                          
 @CreatedBy BIGINT = 0,                                                          
 @UpdateBy BIGINT = 0,                                                          
 @OrderId BIGINT = 0 OUTPUT,                                                          
 @OutputMessage VARCHAR(500) = Null OUTPUT,                                                    
 @CustomerName VARCHAR(500) = NULL,                                                  
 @SellerName VARCHAR(500) = NULL,                                                  
 @SellerRepTobaccoPermitNo VARCHAR(500) = null  ,                                                
 @OrderDetails VARCHAR(MAX) = null ,                                              
 @CustomerSignatureFilePath VARCHAR(250) = null ,                                            
 @OpenOrderstatus BIT=null,                                             
 @InvoiceNumber VARCHAR(50)='',                                            
 @OrderNumber VARCHAR(50)='',                                            
 @OrderStateId INT = 0,                                          
 @CustomerShippingStateID INT = 0,                                          
 @StateTobaccoLicense varchar(250) = '' ,                          
 @OrderDate DATETIME = NULL ,                        
 @ParentID bigint = 0,        
 @GrandTotal Decimal(18,2) = 0  ,    
 @CreateDateTime Datetime = null,  
 @PurchaseOrderNumber varchar(500) = null  
                      
AS                                                          
BEGIN                                                          
                                                          
BEGIN TRANSACTION                                                              
  BEGIN TRY                                                             
                                                            
                                                       
  --DistributorDirectCustomer = 1,                                                      
  --InDirectCustomer = 2                        
                                                                       
 --SELECT * FROM CustomerMaster cm WHERE cm.AccountType = 2                                                      
                                              
DECLARE @TerritoryID Int                      
DECLARE @RegionID INT                                              
DECLARE @ZoneID INT                
                                    
                                    
                                              
Select @TerritoryID = 0                
Select @RegionID  = 0                              
Select @ZoneID  = 0                              
                                          
SELECT @TerritoryID = isnull(cm.TerritoryID,0) From CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerId                                            
SELECT @RegionID = [dbo].[GetRegionID](@TerritoryID)                                              
SELECT @ZoneID = [dbo].[GetZoneID](@RegionID)                                              
                  
If(@RegionID is null)              
Begin              
 Set @RegionID = 0              
End                                                
              
If(@ZoneID is null)              
Begin              
 Set @ZoneID = 0              
End                                                
              
                                                   
DECLARE @IsValid BIT                                                      
Select @IsValid  = 1                                                      
                                                      
Declare @AccountType Int                                                      
DECLARE @CustomerID BIGINT                                                         
DECLARE @DeviceDistributorID VARCHAR(200)                                                    
SELECT @CustomerID = CustomerID, @AccountType = AccountType FROM CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerId                                                          
                                                          
                                                          
SELECT @DeviceDistributorID = cm.DeviceDistributorCustomerID FROM CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceCustomerId                                       
                                                      
DECLARE @DistributorID BIGINT                                                          
SELECT @DistributorID = 0                                                      
SELECT @DistributorID = CustomerID FROM CustomerMaster cm WHERE cm.DeviceCustomerID = @DeviceDistributorID                                                          
                                                       
--IF(@CustomerDeviceDistributorID IS NULL)                                                      
--BEGIN                                                      
--  SELECT @CustomerDeviceDistributorID = DeviceCustomerID From CustomerMaster cm WHERE cm.DeviceDistributorCustomerID = @DeviceDistributorID                                                      
--END                                                      
                                                           
--IF(@AccountType = 2 And @ParentID = 0)                                                      
--BEGIN                                                      
--  SELECT @OutputMessage = 'In case of Indirect Customer - Supplier id is required'                                                       
--  Select @IsValid  = 0                                                      
                                                        
                                                        
--END                                                      
--ELSE                                                      
--Begin                
            
--If (@OpenOrderstatus is null)            
--Begin            
-- Set @OpenOrderstatus = 0            
--End       
                                                   
  INSERT INTO OrderMaster (CustomerID,CustomerDistributorID, CustomerDeviceDistributorID,DeviceOrderID,DeviceCustomerID,                                                          
  SalesType,ImportedFrom, OrderAddress, OrderCityId, OrderZipCode,                                                          
  RetailerLicense, RetailerSalesTaxCertificate, RepublicSalesRepository, CustomStatement, EmailRecipients,                                                          
  IsOrderEmailSent,IsOrderConfirmed,CreatedDate,CreatedBy,UpdatedDate,                                                          
  UpdatedBy,PrebookShipDate,CustomerName ,SellerName ,SellerRepTobaccoPermitNo, CustomerSignatureFilePath,                                            
  ZoneID, RegionID, TerritoryID,OpenOrderstatus,InvoiceNumber,OrderNumber ,OrderStateId,                                       
  CustomerShippingStateID, StateTobaccoLicense,  CustomerShippingCityID,CustomerComment,        
  CustomerShippingZipCode,OrderDate, GrandTotal , IsExported , PurchaseOrderNumber                                  
  )                                   
  VALUES(@CustomerID,@ParentID,@DeviceDistributorID,@DeviseOrderID,@DeviceCustomerId,                                                          
  @SalesType,@ImportedFrom,@OrderAddress, @OrderCityID, @OrderZipCode,                                                          
  @RetailerLicense, @RetailerSalesTaxCertificate, @RepublicSalesRepositoty, @CustomStatement,@OrderEmailReceipients,                                                          
  @IsOrderEmailSent,@IsOrderConfirmed, @CreateDateTime,@CreatedBy,[dbo].[GetCDate](),                                                          
  @UpdateBy,@PreBookShipDate,@CustomerName , @SellerName,  @SellerRepTobaccoPermitNo ,@CustomerSignatureFilePath,                                            
   @ZoneID,@RegionID,@TerritoryID,@OpenOrderstatus,@InvoiceNumber,@OrderNumber  ,@OrderStateId ,                                      
  @CustomerShippingStateID, @StateTobaccoLicense,@CustomerShippingCityID,@CustomerComment ,        
  @CustomerShippingZipCode,@OrderDate, @GrandTotal,0 ,@PurchaseOrderNumber                         
  )                                                          
                                                            
   SELECT @OrderId = SCOPE_IDENTITY()                                                              
                                                   
                                                   
                                                   
                                                
IF (LEN(@OrderDetails) > 0)                                                
BEGIN                                            
 DECLARE @SingleOrder VARCHAR(200)                                                
 DECLARE C1 CURSOR READ_ONLY FOR                                                
 SELECT                                                
  items                                                
 FROM [dbo].fnSplitString(@OrderDetails, '|')                                                
                                                
 OPEN C1                                                
 FETCH NEXT FROM C1 INTO @SingleOrder                                                
 WHILE @@fetch_status = 0                                                
 BEGIN                                                
                                                
  DECLARE @CategoryIdOrder BIGINT                                                
  DECLARE @BrandStyleIdOrder BIGINT                                                
  DECLARE @ProductIdOrder BIGINT                                                
  DECLARE @QuantityOrder INT                                                
  DECLARE @PriceOrder DECIMAL(18, 2)                                                
  DECLARE @Units varchar(10)            
  DECLARE @CounterOrder Int                                           
  SET @CounterOrder = 0                                                
                                                  
  DECLARE @SingleItem VARCHAR(200)                                                
  DECLARE C2 CURSOR READ_ONLY FOR                                                
  SELECT                                                
   items                           
  FROM [dbo].fnSplitString(@SingleOrder, ',')                                                
                                                
  OPEN C2                                                
  FETCH NEXT FROM C2 INTO @SingleItem                                                
  WHILE @@fetch_status = 0                        
  BEGIN                                                
   IF(@CounterOrder = 0)                                                
   BEGIN                                                
    SET @CategoryIdOrder = Cast(@SingleItem as Bigint)                                                
   END                                                
   ELSE IF(@CounterOrder = 1)                                                
   BEGIN                                                
    SET @BrandStyleIdOrder = Cast(@SingleItem as Bigint)                                                
   END                                                
   ELSE IF(@CounterOrder = 2)                                                
   BEGIN                                                
    SET @ProductIdOrder = Cast(@SingleItem as Bigint)                                                
   END                 ELSE IF(@CounterOrder = 3)                                                
   BEGIN                                                
    SET @QuantityOrder = Cast(@SingleItem as Int)                                                
   END                  
   ELSE IF(@CounterOrder = 4)                 
   BEGIN                                                
    SET @PriceOrder = Cast(@SingleItem as DECIMAL(18,2))                                                
   End                      
   ELSE IF(@CounterOrder = 5)                                                
   BEGIN                                                
    SET @Units = Cast(@SingleItem as varchar(10))                                                
   End                      
               
                                                  
   SET @CounterOrder = @CounterOrder + 1                                                
   --PRINT CAST(@Counter AS VARCHAR)                                                
   --PRINT @SingleItem                     
   FETCH NEXT FROM C2 INTO @SingleItem                                                
  END                                                
  CLOSE C2                                                
  DEALLOCATE C2                                                
  PRINT 'catid' + CAST(@CategoryIdOrder AS VARCHAR)                                                
   PRINT 'brandid' + CAST(@BrandStyleIdOrder AS VARCHAR)                              
   PRINT 'producitd' + CAST(@ProductIdOrder AS VARCHAR)                                                
   PRINT 'Quantity' + CAST(@QuantityOrder AS VARCHAR)                                                
   PRINT 'Price' + CAST(@PriceOrder AS VARCHAR)                                                
   PRINT ('--')                                                
  --PRINT CAST(@CategoryId AS VARCHAR)                                                
            Select @CategoryIdOrder = Isnull(CatID,0) From ProductMaster Where ProductID = @ProductIdOrder                                         
  Select @BrandStyleIdOrder = Isnull(BrandID,0) From ProductMaster Where ProductID = @ProductIdOrder                                         
                        
  Declare @StyleId Bigint = 0                      
  Select @StyleId = Isnull(StyleID,0) From ProductMaster Where ProductID = @ProductIdOrder                       
                         
  INSERT Into OrderDetail(OrderId,CategoryID,BrandIStyleID,StyleID,ProductID,Quantity,                                                    
 Price,CreatedDate,UpdatedDate,Units) values (@OrderId,@CategoryIdOrder,@BrandStyleIdOrder,@StyleId,@ProductIdOrder,@QuantityOrder,                                                    
 @PriceOrder,[dbo].[GetCDate](),[dbo].[GetCDate](),@Units)                                               
                             
   DECLARE @ProductID BIGINT=0                                            
 SET @ProductID=@ProductIdOrder                                            
   DECLARE @LastDistributionRecordDate DATETIME=NULL                                            
   DECLARE @CustomerDistributerID BIGINT = 0                                            
    SELECT @CustomerDistributerID = DistributorID FROM CustomerMaster cm WHERE cm.DeviceDistributorCustomerID = @DeviceDistributorID                                                
                              
                              
                              
   IF(@CustomerID != 0 And @AccountType = 2)                                            
    BEGIN                                            
  IF (NOT EXISTS(SELECT TOP 1 LastDistributionRecordDate FROM CustomerProduct WHERE  CustomerID=@CustomerID AND ProductID=@ProductID))                         
  BEGIN                                             
   INSERT INTO CustomerProduct(CustomerID, ProductID, LastDistributionRecordDate,UpdateDate)                                             
   VALUES(@CustomerID, @ProductID, @OrderDate,[dbo].[GetCDate]())                                             
  END                                             
  ELSE                                             
  BEGIN                                             
   SET @LastDistributionRecordDate=(SELECT TOP 1 LastDistributionRecordDate FROM CustomerProduct WHERE CustomerID=@CustomerID AND ProductID=@ProductID)                                            
   UPDATE  CustomerProduct                                        
   SET LastDistributionRecordDate = @LastDistributionRecordDate,                                            
    CustomerID=@CustomerID,                                            
    ProductID=@ProductID,                                            
    UpdateDate=[dbo].[GetCDate]()                
   WHERE CustomerID=@CustomerID                                            
  END                                               
    END                                            
                                                
                                                      
  FETCH NEXT FROM C1 INTO @SingleOrder                                                
 END                                               
 CLOSE C1                                                
 DEALLOCATE C1                                                
END                                                
 --  Update ordermaster set GrandTotal = (select sum(isnull(Quantity,0)*isnull(Price,0)) from orderdetail where orderid=@OrderId)                              
 --where orderid=@OrderId          
         
                                
   SELECT @OutputMessage = 'success'                                                        
   SELECT @CustomerName  = CustomerName FROM CustomerMaster cm  WHERE cm.CustomerID = @CustomerID                                                    
--End                                                        
COMMIT TRANSACTION                                                             
END TRY                                                              
BEGIN CATCH                                                              
SELECT @OutputMessage = ERROR_MESSAGE()                                                  
                                                         
    ROLLBACK TRANSACTION                                                              
                                                  
END CATCH                                                              
END       
GO


Alter Table ScheduleRoutes
Add IsExported bit Not null Default(0)
GO


  
            
-- INSERT INTO dbo.ScheduleRoutes                         
--         ( RouteName,UserID,RouteDescription,PlannedDate,HouseNumber,StreetName,City,ZipCode,                        
--           Latitude,Longitude,AddressName,RouteType,UpdateDate                        
--         )                        
-- VALUES  ( '123sas',1,'123',getdate(),'123','123','123',              
--          '123','123','123','123','123',null                 
--         )               
--Select * From UserMaster      
                       
              
--Exec [InsertSceduleRoute] 'route1',1,'123',null,'123',              
--      '123','city name', 'zip code','123','123',              
--      '123','route type',null,'1,2,4','123newedsdw','',0        
          
          
--      Update      dbo.ScheduleRoutes  Set  RouteName = '123' Where RouteID = 17638    
              
Alter PROCEDURE [dbo].[InsertSceduleRoute]                          
@RouteName    VARCHAR(250)='',                          
@UserID BIGINT = NULL,                          
@RouteDescription VARCHAR(5000)='',                          
@Plannedate DATETIME=NULL,                          
@HouseNumber VARCHAR(500)='',                          
@StreetName VARCHAR(1000)='',                          
@CityID varchar(200) =  Null,                    
@ZipCode VARCHAR(50),                          
@Latitude VARCHAR(50)='',                           
@Longitude  VARCHAR(50)='',                          
@ADDRESSName VARCHAR(500)='',                          
@RouteType VARCHAR(250)='',                          
@UpdateDate DATETIME=NULL,                          
@CustomerID VARCHAR(max) = '',                 
@DeviceRouteID varchar(250) ='',                         
@OutPutMessage VARCHAR(200) = NULL OUTPUT,                          
@RouteID BIGINT = 0 OUTPUT ,    
@CreateDateTime DateTime = null,  
@StartDateTime DateTime = null,  
@EndDateTime DateTime = null  
AS                          
BEGIN                          
                        
 BEGIN TRANSACTION                          
  BEGIN TRY               
                
        Print @DeviceRouteID             
 IF  EXISTS (SELECT TOP 1                  
     1                         
     FROM dbo.ScheduleRoutes WHERE DeviceRouteID =@DeviceRouteID)                 
                    
   BEGIN            
      Print '3'                
   SELECT @RouteID = RouteID from dbo.ScheduleRoutes  where DeviceRouteID =@DeviceRouteID              
   Print cast(@RouteID as varchar)      
     UPDATE  dbo.ScheduleRoutes  SET                 
        RouteName = @RouteName,                
        UserID=@UserID,                
        RouteDescription=@RouteDescription,                
        PlannedDate=@Plannedate,                
        HouseNumber=@HouseNumber,                
        StreetName=@StreetName,                
        City=@CityID,                
        ZipCode=@ZipCode,                          
        Latitude=@Latitude,                
        Longitude=@Longitude,                
        AddressName=@ADDRESSName,                
        RouteType=@RouteType,                
        UpdateDate=[dbo].[GetCDate](),  
        StartDate = @StartDateTime,  
         EndDate =  @EndDateTime ,
         IsExported = 0           
        where  RouteID = @RouteID      
                       
             if  exists( select top 1 * from RouteStations where RouteId=@RouteID)                 
            begin               
       Delete from RouteStations where RouteId=@RouteID                    
            end               
                       
        If(LEN(@CustomerID) > 0)                                
        begin              
          Declare @SingleupdateCustomerId Bigint                 
           --Set @CustromerID = '2,3'                       
           Declare c1 Cursor Read_only                           
           For                          
           Select items From [dbo].[fnSplitString] (@CustomerID,',')                          
           Open c1                        
           Fetch Next From c1 Into @SingleupdateCustomerId                                    
           While @@FETCH_STATUS = 0                
                                   
     Begin         
       Insert Into RouteStations (RouteId,UserID,CustomerID)                        
       values(@RouteID,@UserID,@SingleupdateCustomerId)                 
                                  
      Fetch Next From c1 Into @SingleupdateCustomerId                          
      End                          
               Close C1                          
               Deallocate C1                          
       end                  
      SELECT @OutPutMessage = 'Success'                
                            
                 
    END             
          
 IF NOT EXISTS (SELECT TOP 1 *                      
       FROM dbo.ScheduleRoutes WHERE DeviceRouteID =@DeviceRouteID)                           
     BEGIN               
     Print '1'                 
   INSERT INTO dbo.ScheduleRoutes                           
     ( RouteName,UserID,RouteDescription,PlannedDate,HouseNumber,StreetName,City,ZipCode,                          
       Latitude,Longitude,AddressName,RouteType,UpdateDate,DeviceRouteID ,IsDeleted ,   CreatedDate,
       StartDate,EndDate,IsExported                  
     )                          
   VALUES  ( @RouteName,@UserID,@RouteDescription,[dbo].[GetCDate](),@HouseNumber,@StreetName,@CityID,                          
      @ZipCode,@Latitude,@Longitude,@ADDRESSName,@RouteType,[dbo].[GetCDate](),@DeviceRouteID ,0 ,  @CreateDateTime,  
        @StartDateTime,   @EndDateTime ,0             
     )           
     Print '12'                           
      SELECT                           
      @RouteID = SCOPE_IDENTITY()           
      Print   @RouteID            
       If(LEN(@CustomerID) > 0)                                
    begin                 
     Declare @SingleCustomerId Bigint                 
     --Set @CustromerID = '2,3'                       
       Declare c1 Cursor Read_only                           
       For                          
       Select items From [dbo].[fnSplitString] (@CustomerID,',')                          
       Open c1                          
       Fetch Next From c1 Into @SingleCustomerId                          
                                       
       While @@FETCH_STATUS = 0                          
       Begin                         
        Insert Into RouteStations (RouteId,UserID,CustomerID)                        
        values(@RouteID,@UserID,@SingleCustomerId)                        
                                               
        Fetch Next From c1 Into @SingleCustomerId                          
      End                          
        Close C1                          
        Deallocate C1                    
     end                
     SELECT @OutPutMessage = 'Success'                  
                     
    END                
                 
ELSE                 
                
        Print '2'                 
                               
  COMMIT TRANSACTION                          
 END TRY                          
 BEGIN CATCH                          
  SELECT                          
   @OutPutMessage = ERROR_MESSAGE()                          
  ROLLBACK TRANSACTION                          
 END CATCH                          
                           
END     
GO


  
Alter PROCEDURE [dbo].[GetCustomerDetailForSugarPagging] --0       
     @Pagging int= 0  ,
       @CurrentUTCDate DateTime = null,  
     @SkipCustomerids varchar(max) = null          
AS          
BEGIN          
declare @startPage int = @Pagging * 500      
declare @endPage int = (@Pagging * 500) + 500      
      
Declare @dtLastSunc DateTime             
   Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Users'            
             
  SELECT  *      
FROM    (      
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CustomerID ) AS RowNum,*       
  from        
   (select c.[CustomerID]        
      ,c.[CustomerName]        
      ,c.[CustomerNumber]        
      ,c.[AccountType]        
      ,c.[DeviceCustomerID]        
      ,cm.[SugarCustomerId] as [DistributorID]        
      ,c.[DeviceDistributorCustomerID]        
      ,c.[AccountResponsibility]        
      ,ac.AccountClassificationName as AccountClassification        
      ,c.[Fax]        
      ,c.[Phone]        
      ,c.[EmailID]        
      ,c.[Team]        
      ,zm.sugarzoneid as [ZoneID]        
      ,rm.Sugar_regionid as [RegionID]        
      ,TM.Sugar_territoryid  as TerritoryID        
      ,c.[Broker]        
      ,c.[AssociatedInternalSalesGuy]        
      ,c.[Buyer]        
      ,c.[ContactName]        
      ,c.[ContactRole]        
      ,c.[ContactEmail]        
      ,c.[ContactPhone]        
      ,c.[StoreCount]        
      ,cm1.[SugarCustomerId] as [SupplyChainID]        
      ,c.[ManagerName]        
      ,c.[GeneralComments]        
      ,c.[ImportedFrom]        
      ,c.[IsExported]        
      ,c.[PhysicalAddress]        
      ,c.[PhysicalAddressCity]        
      ,SM1.StateCode as [PhysicalAddressState]        
      ,c.[PhysicalAddressZipCode]        
      ,c.[MailingAddress]        
      ,c.[MailingAddressCity]        
      ,SM.StateCode as [MailingAddressState]        
      ,c.[MailingAddressZipCode]        
      ,c.[ShippingAddress]        
      ,c.[ShippingAddressCity]        
      ,SM2.StateCode as[ShippingAddressState]        
      ,c.[ShippingAddressZipCode]        
      ,c.[CreatedDate]        
      ,(select dbo.[fnGetCustomerAssignToByTerritory](c.TerritoryID)) as [CreatedBy]        
      ,c.[UpdatedDate]        
      ,umu.sugar_userid as [UpdatedBy]        
      ,c.[SugarCustomerId]        
      ,c.[isCreatePermanent]        
   ,c.ranking      
   ,c.IsDeleted   
   ,c.YTDCurrentYear  
,c.YTDLastYear  
,c.YTDCasesCurrentYear  
,c.YTDCasesLastYear  
,c.VarianceYTD  
,c.VarianceMTD  
  FRom customermaster as c        
  left outer join AccountClassificationTypeMaster ac ON ac.AccountClassificationID= c.AccountClassification      
  left outer join usermaster umu ON umu.userid = c.UpdatedBy      
  left outer join  Supply_chain  sc ON sc.customerid = c.SupplyChainID      
   left outer join  customermaster  cm ON cm.Customerid = c.[DistributorID]      
   left outer join  customermaster  cm1 ON cm1.Customerid = sc.customerid      
    left outer join  territorymaster TM ON TM.territoryid= c.TerritoryID       
        
        
  left outer join regionmaster rm ON rm.regionid = c.RegionID      
  left outer join zonemaster zm ON zm.Zoneid = c.Zoneid      
  left outer join stateMaster SM ON SM.StateId = c.MailingAddressStateID      
  left outer join stateMaster SM1 ON SM1.StateId = c.PhysicalAddressStateID      
  left outer  join stateMaster SM2 ON SM2.StateId = c.ShippingAddressStateID      
        
        
  Where  (c.[DistributorID] is NOT null and c.[DistributorID] <>'' and c.[DistributorID] <>0 ) 
  --AND (c.UpdatedDate > @dtLastSunc)
   And c.UpdatedDate <= @CurrentUTCDate  
   And c.IsExported = 0  
  And c.CustomerID not in (Select items from [dbo].[fnSplitString](@SkipCustomerids,','))  
  
  ) 
  t      
  ) AS RowConstrainedResult      
WHERE   RowNum >= @startPage      
    AND RowNum < @endPage       
ORDER BY RowNum      
END     
GO

    
Alter PROCEDURE [dbo].[GetParentCustomerDetailForSugarPagging]-- 0       
     @Pagging int= 0 ,
     @CurrentUTCDate DateTime = null,  
     @SkipCustomerids varchar(max) = null          
AS          
BEGIN          
declare @startPage int = @Pagging * 500      
declare @endPage int = (@Pagging * 500) + 500      
      
Declare @dtLastSunc DateTime             
   Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Users'            
             
  SELECT  *      
FROM    (      
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CustomerID ) AS RowNum,*       
  from        
   (select c.[CustomerID]        
      ,c.[CustomerName]        
      ,c.[CustomerNumber]        
      ,c.[AccountType]        
      ,c.[DeviceCustomerID]        
      ,cm.[SugarCustomerId] as [DistributorID]        
      ,c.[DeviceDistributorCustomerID]        
      ,c.[AccountResponsibility]        
      ,ac.AccountClassificationName as AccountClassification        
      ,c.[Fax]        
      ,c.[Phone]        
      ,c.[EmailID]        
      ,c.[Team]        
      ,zm.sugarzoneid as [ZoneID]        
      ,rm.Sugar_regionid as [RegionID]        
      ,TM.Sugar_territoryid  as TerritoryID        
      ,c.[Broker]        
      ,c.[AssociatedInternalSalesGuy]        
      ,c.[Buyer]        
      ,c.[ContactName]        
      ,c.[ContactRole]        
      ,c.[ContactEmail]        
      ,c.[ContactPhone]        
      ,c.[StoreCount]        
      ,cm1.[SugarCustomerId] as [SupplyChainID]        
      ,c.[ManagerName]        
      ,c.[GeneralComments]        
      ,c.[ImportedFrom]        
      ,c.[IsExported]        
      ,c.[PhysicalAddress]        
      ,c.[PhysicalAddressCity]        
      ,SM1.StateCode as [PhysicalAddressState]        
      ,c.[PhysicalAddressZipCode]        
      ,c.[MailingAddress]        
      ,c.[MailingAddressCity]        
      ,SM.StateCode as [MailingAddressState]        
      ,c.[MailingAddressZipCode]        
      ,c.[ShippingAddress]        
      ,c.[ShippingAddressCity]        
      ,SM2.StateCode as[ShippingAddressState]        
      ,c.[ShippingAddressZipCode]        
      ,c.[CreatedDate]        
      ,(select dbo.[fnGetCustomerAssignToByTerritory](c.TerritoryID)) as [CreatedBy]        
      ,c.[UpdatedDate]        
      ,umu.sugar_userid as [UpdatedBy]        
      ,c.[SugarCustomerId]        
      ,c.[isCreatePermanent]        
    ,c.ranking      
    ,c.IsDeleted   
       ,c.YTDCurrentYear  
,c.YTDLastYear  
,c.YTDCasesCurrentYear  
,c.YTDCasesLastYear  
,c.VarianceYTD  
,c.VarianceMTD     
  FRom customermaster as c        
  left outer join AccountClassificationTypeMaster ac ON ac.AccountClassificationID= c.AccountClassification      
  left outer join usermaster umu ON umu.userid = c.UpdatedBy      
  left outer join  Supply_chain  sc ON sc.customerid = c.SupplyChainID      
   left outer join  customermaster  cm ON cm.Customerid = c.[DistributorID]      
   left outer join  customermaster  cm1 ON cm1.Customerid = sc.customerid      
    left outer join  territorymaster TM ON TM.territoryid= c.TerritoryID       
        
        
  left outer join regionmaster rm ON rm.regionid = c.RegionID      
  left outer join zonemaster zm ON zm.Zoneid = c.Zoneid      
  left outer join stateMaster SM ON SM.StateId = c.MailingAddressStateID      
  left outer join stateMaster SM1 ON SM1.StateId = c.PhysicalAddressStateID      
  left outer  join stateMaster SM2 ON SM2.StateId = c.ShippingAddressStateID      
        
        
        
  Where (c.[DistributorID] is null or c.[DistributorID] ='' OR c.[DistributorID] =0 )  
  --and (c.UpdatedDate > @dtLastSunc )
   And c.UpdatedDate <= @CurrentUTCDate  
   And c.IsExported = 0  
  And c.CustomerID not in (Select items from [dbo].[fnSplitString](@SkipCustomerids,','))
  ) 
  t      
  ) AS RowConstrainedResult      
WHERE   RowNum >= @startPage      
    AND RowNum < @endPage       
ORDER BY RowNum      
END   
Go

Alter Procedure [dbo].[GetOrderDetailsForSugarPagging]       
           @Pagging int= 0,
           @CurrentUTCDate DateTime = null ,  
           @SkipOrderids varchar(max) = null                 
as                          
Begin                 
declare @startPage int = @Pagging * 500              
declare @endPage int = (@Pagging * 500) + 500              
                       
                          
  Declare @dtLastSunc DateTime                         
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Orders'                        
                          
  SELECT  *              
FROM    (              
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.orderid ) AS RowNum,*               
  from                
   (Select om.OrderID,                   
 om.Ordernumber,              
  UM.UserName as UserName,                          
  UM.sugar_userid as SugarUserId,              
  CM.SugarCustomerID as SugarCustomerID,              
  CM.CustomerID, om.SellerName, om.CustomerName, om.SellerRepTobaccoPermitNo , om.OrderAddress,                          
 om.OrderCityId   as OrderAddressCity,                          
 SM.StateCode as OrderAddressState,                
    om.OrderZipCode as OrderPostalCode,                          
     (Select Top 1 SugarCustomerId From CustomerMaster Where CustomerId = om.CustomerDistributorID) as Distributor,              
  om.SalesType,      
  StateTobaccoLicense as StateTobaccoLicense,                          
  om.RetailerLicense as  RetailerLicense,               
  om.CustomerShippingCityID as  CustomerPhysicalCityName,                        
                
  SM1.StateCode as CustomerPhysicalStateName,                          
                
  om.CustomerShippingZipCode as CustomerPhysicalAddressZipCode,               
                           
  om.RetailerSalesTaxCertificate as RetailerSalesTaxCertificate,                          
  om.CustomStatement as CustomStatement,                          
  om.SellerRepTobaccoPermitNo as RepublicTobaccoPermit,                          
  om.RepublicSalesRepository as RepublicSalesRepository,                  
  om.EmailRecipients as EmailTo,                          
  om.CustomerSignatureFilePath as CustomerSignature,                          
  om.CustomerComment as Comment,                          
  0 as Discount,                          
  isnull(om.InvoiceNumber,0) as InvoiceNumber,              
  om.GrandTotal,              
  om.SugarCRMOrderID,        
  om.OrderDate,        
  om.PrebookShipdate,        
  om.OpenOrderstatus,    
  om.CreatedDate ,  
  om.PurchaseOrderNumber     
  From OrderMaster as om                          
 inner join CustomerMaster as CM on cm.CustomerID = om.CustomerID                          
 left outer join CustomerMaster as DCM on DCM.CustomerID = CM.DistributorID                          
 left outer join UserMaster UM on UM.USerID = om.createdby              
 left outer join StateMaster SM on SM.StateId= om.OrderStateId              
 left outer join StateMaster SM1 on SM1.StateId= om.CustomerShippingStateID              
               
 Where  ( 
 --(om.UpdatedDate >= @dtLastSunc)
 om.UpdatedDate <= @CurrentUTCDate  
 And om.IsExported = 0  
 And om.OrderID not in(Select items from [dbo].[fnSplitString](@SkipOrderids,','))  
 
 )) t              
  ) AS RowConstrainedResult              
WHERE   RowNum >= @startPage              
    AND RowNum < @endPage               
ORDER BY RowNum              
END        
GO


Alter PROCEDURE [dbo].[GetSugarScheduleRouteForSugarPagging]       
@Pagging int= 0,
@CurrentUTCDate DateTime = null ,  
@SkipRouteids varchar(max) = null                                
as              
Begin            
           
 declare @startPage int = @Pagging * 500    
declare @endPage int = (@Pagging * 500) + 500    
    
 Declare @dtLastSunc DateTime                 
   Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'RouteList'                
        
      SELECT  *    
FROM    (    
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.RouteID ) AS RowNum,*     
  from      
   (              
 Select     
 sr.RouteID,     
 sr.RouteName,     
 sr.PlannedDate,    
 sr.Sugar_Ids as ScheduleRoutesSugarId,    
 sr.RouteDescription,          
 (Select [dbo].[fnGetCustomerFromScheduleRoutes](sr.RouteID) ) as SugarCustomerId,        
 UM.sugar_userid as AssignedUserId    ,    
 sr.userid ,    
   sr.IsDeleted as Deleted,  
   sr.CreatedDate as CreatedDate,  
   sr.StartDate as StartDate,  
   sr.EndDate as EndDate  
 FRom scheduleroutes as sr              
 left outer join usermaster UM ON UM.userid = sr.userid     
  Where 
  sr.IsExported = 0 And (sr.UpdateDate <= @CurrentUTCDate or sr.UpdateDate is null)
  And sr.RouteID not in(Select items from [dbo].[fnSplitString](@SkipRouteids,','))  
  ) t    
  ) AS RowConstrainedResult    
WHERE   RowNum >= @startPage    
    AND RowNum < @endPage     
ORDER BY RowNum    
END            

GO

Alter Procedure [dbo].[GetCallActivityForSugarPagging]              
        @Pagging int= 0 ,
       @CurrentUTCDate DateTime = null ,  
@SkipCallActivityid varchar(max) = null        
as              
Begin              
declare @startPage int = @Pagging * 500      
declare @endPage int = (@Pagging * 500) + 500      
  Declare @dtLastSunc DateTime             
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'CallActivity'            
              
     SELECT  *      
FROM    (      
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CallActivityId ) AS RowNum,*       
  from        
   (Select      
     ca.CallActivityId,       
     ca.Comments,      
     ca.CallDate,      
     ca.ActivityType,      
     ca.IsThisFromYourList,      
     ca.GratisProductUsed,      
     CarSalesSold,        
     ca.Amount,      
     ca.Objective,      
     ca.Result,      
     ca.ImportedFrom,      
     ca.IsExported,      
     ca.SugarCallActivityID,          
     CM.CustomerName as CustomerName ,        
     UM.sugar_userid as AssignedUserId,        
     CM.SugarCustomerId as SugarCustomerId ,      
     ODR.SugarCRMorderid as SugarOrderId ,      
     ca.IsDeleted as Deleted,    
     ca.CreateDate ,  
     ca.Hours     
    From CallActivity ca       
    left outer join CustomerMaster as CM on CM.CustomerID = ca.CustomerID         
    left outer join UserMaster as UM on UM.userid = ca.userid         
    left outer join OrderMaster as ODR on ODR.orderid = ca.orderid      
             
  Where --
  -- (ca.UpdateDate >= @dtLastSunc)
  
  ca.UpdateDate <= @CurrentUTCDate And   
  ca.IsExported = 0 And  
  ca.CallActivityId not in (Select items from [dbo].[fnSplitString](@SkipCallActivityid,','))
  ) t      
  ) AS RowConstrainedResult      
WHERE   RowNum >= @startPage      
    AND RowNum < @endPage       
ORDER BY RowNum      
END     
GO

              
Alter PROCEDURE [dbo].[INSERTSugarCustomerNew]              
              
@Mode INT = 0,                      
@AccountType INT = 0,                      
@Team INT = 0,                      
@StoreCount INT = 0,                      
@ImportedFrom INT = 0,                      
@IsExported BIT = 0,                       
@CustomerName VARCHAR(500) = NULL,                      
@DistributorID BIGINT = NULL,                      
@AccountResponsibility VARCHAR(250) = NULL,                      
@AccountClassification int = 0,            
@Fax VARCHAR(100) = NULL,                      
@Phone VARCHAR(100) = NULL,                      
@EmailID VARCHAR(300) = NULL,                     
@CrmTerritoryID VARCHAR(40) = NULL,                      
@Broker VARCHAR(500) = NULL,                       
@AssociatedInternalSalesGuy BIGINT = NULL,                     
@Buyer VARCHAR(500) = NULL,                      
@ContactName VARCHAR(200) = NULL,                      
@ContactRole VARCHAR(100) = NULL,                      
@ContactEmail VARCHAR(300) = NULL,                      
@ContactPhone VARCHAR(100) = NULL,                     
@SupplyChainID BIGINT = NULL,                      
@ManagerName VARCHAR(500) = NULL,                      
@GeneralComments VARCHAR(500) = NULL,                  
@PhysicalAddress VARCHAR(1000) = NULL,                      
@PhysicalAddressCity NVARCHAR(50) = NULL,                      
@PhysicalAddressStateID INT = NULL,                      
@PhysicalAddressZipCode VARCHAR(50) = NULL,                   
@MailingAddress VARCHAR(1000) = NULL,                      
@MailingAddressCity NVARCHAR(50) = NULL,                      
@MailingAddressStateID INT = NULL,                      
@MailingAddressZipCode VARCHAR(50) = NULL,                      
@ShippingAddress VARCHAR(1000) = NULL,                      
@ShippingAddressCity NVARCHAR(50) = NULL,                      
@ShippingAddressStateID INT = NULL,                      
@ShippingAddressZipCode VARCHAR(50) = NULL,                      
@CreatedBy BIGINT = NULL,               
@UpdatedBy BIGINT = NULL,                     
@CustomerDocumentName VARCHAR(4000) = NULL,                  
@IsCreatePermanent  BIT=0,                  
@CustomerParentID VARCHAR(MAX) = '',                  
@CustomerId BIGINT = 0 OUTPUT,                      
@OutPutMessage VARCHAR(200) = NULL OUTPUT,              
@SupplyChainIds varchar(max) = Null,              
@SugarCustomerId varchar(max) = Null  ,      
@CustomerNumber varchar(10)=null,      
@Ranking varchar(5)=null,      
@Latitude Float = NULL,      
@Longitude Float = NULL,      
@IsDeleted bit,    
@CreateDateTime Datetime = null      
AS               
 BEGIN              
  DECLARE @RegionID INT                    
  DECLARE @ZoneID INT                    
  DECLARE @SingleParentCustomerId Bigint                   
 DECLARE @TerritoryID  INT                    
        
  SELECT @TerritoryID = isnull([dbo].[GetTerriotryIdFromSugarId](@CrmTerritoryID),0)                
        
  SELECT @RegionID = isnull([dbo].[GetRegionID](@TerritoryID),0)                    
  SELECT @ZoneID = isnull([dbo].[GetZoneID](@RegionID),0)      
        
        
                      
        BEGIN TRANSACTION                      
    BEGIN TRY               
              
    IF (@Mode = 0)                      
  BEGIN                
     IF NOT EXISTS (SELECT TOP 1                      
        1                      
         FROM CustomerMaster cm                      
         WHERE cm.EmailID = @EmailID AND CustomerId = @CustomerId)               
    BEGIN               
      INSERT INTO CustomerMaster (CustomerName,AccountType,DistributorID,AccountResponsibility,AccountClassification,Fax,              
      Phone,EmailID,Team,ZoneID,RegionID,TerritoryID,Broker,AssociatedInternalSalesGuy,Buyer,ContactName,              
      ContactRole,ContactEmail,ContactPhone,StoreCount,SupplyChainID,ManagerName,GeneralComments,              
      ImportedFrom,IsExported,PhysicalAddress,PhysicalAddressCity,PhysicalAddressStateID,              
      PhysicalAddressZipCode,MailingAddress,MailingAddressCity,MailingAddressStateID,MailingAddressZipCode,            
      ShippingAddress,ShippingAddressCity,ShippingAddressStateID,ShippingAddressZipCode,              
      CreatedDate,CreatedBy,UpdatedDate,UpdatedBy,SugarCustomerId,isCreatePermanent,CustomerNumber,ranking,IsDeleted,Longitude,Latitude   )              
      VALUES (@CustomerName,@AccountType,@DistributorID,@AccountResponsibility,@AccountClassification,@Fax,              
      @Phone,@EmailID,@Team,@ZoneID,@RegionID,@TerritoryID,@Broker,@AssociatedInternalSalesGuy,@Buyer,@ContactName,              
      @ContactRole,@ContactEmail,@ContactPhone,@StoreCount,@SupplyChainID,@ManagerName,@GeneralComments,              
      @ImportedFrom,@IsExported,@PhysicalAddress,@PhysicalAddressCity,@PhysicalAddressStateID,              
      @PhysicalAddressZipCode,@MailingAddress,@MailingAddressCity,@MailingAddressStateID,@MailingAddressZipCode,              
      @ShippingAddress,@ShippingAddressCity,@ShippingAddressStateID,@ShippingAddressZipCode,              
      @CreateDateTime,@CreatedBy,[dbo].[GetCDate](),@UpdatedBy,@SugarCustomerId,@isCreatePermanent,@CustomerNumber,@Ranking,@IsDeleted,@Longitude,@Latitude    )              
                          
       SELECT @CustomerId = SCOPE_IDENTITY()                
                     
       If(LEN(@SupplyChainIds) > 0)                
        Begin                  
        Declare c1 Cursor Read_only                       
        For                      
        Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                      
        Open c1                      
        Fetch Next From c1 Into @SingleParentCustomerId                      
                              
        While @@FETCH_STATUS = 0                      
        Begin                     
                            
        INSERT INTO dbo.[Supply_Chain]                    
          ( CustomerID ,                    
         CustomerParentID ,                    
         CreateDate ,                    
         UpdateDate                    
          )                    
        VALUES  ( @CustomerId ,                  
         @SingleParentCustomerId ,                  
         @CreateDateTime ,                  
           [dbo].[GetCDate]()                   
          )                   
                                    
        Fetch Next From c1 Into @SingleParentCustomerId                      
        End                      
        Close C1                      
        Deallocate C1                  
        End                 
         SELECT @OutPutMessage = 'Success'              
                                  
                    
    END              
        ELSE                      
    BEGIN                      
     SELECT                      
      @OutPutMessage = ' Error : Customer With Same Email Id Already Exists '                      
    END               
                         
  END              
  ELSE IF(@Mode = 1)                      
   BEGIN                    
     IF  EXISTS (SELECT TOP 1                      
     1                      
      FROM CustomerMaster cm                      
      WHERE cm.EmailID = @EmailID AND CustomerId = @CustomerId)                      
    BEGIN              
     UPDATE CustomerMaster SET CustomerName = @CustomerName,                      
             AccountType = @AccountType,DistributorID = @DistributorID,                      
                   AccountResponsibility = @AccountResponsibility,                      
             AccountClassification=@AccountClassification,                    
          Fax = @Fax,                      
          Phone = @Phone,EmailID = @EmailID,Team = @Team,                      
          TerritoryID = @TerritoryID,[Broker] = @Broker,                      
          AssociatedInternalSalesGuy = @AssociatedInternalSalesGuy,           
          Buyer=@Buyer,                    
          ContactName = @ContactName,ContactRole = @ContactRole,                      
          ContactEmail  = @ContactEmail, ContactPhone = @ContactPhone,                      
             StoreCount = @StoreCount, SupplyChainID = @SupplyChainID,                  
           ManagerName = @ManagerName,GeneralComments = @GeneralComments,                      
    --ImportedFrom = @ImportedFrom,                      
    --DeviceCustomerID = @DeviceCustomerID                      
  IsExported = @IsExported,                    
          PhysicalAddress = @PhysicalAddress,                      
          PhysicalAddressCity = @PhysicalAddressCity, PhysicalAddressStateID = @PhysicalAddressStateID,                      
          PhysicalAddressZipCode = @PhysicalAddressZipCode,MailingAddress = @MailingAddress,                      
          MailingAddressCity = @MailingAddressCity, MailingAddressStateID = @MailingAddressStateID,                      
          MailingAddressZipCode = @MailingAddressZipCode,ShippingAddress = @ShippingAddress,                      
          ShippingAddressCity = @ShippingAddressCity,ShippingAddressStateID = @ShippingAddressStateID,                      
          ShippingAddressZipCode = @ShippingAddressZipCode,UpdatedDate = [dbo].[GetCDate](),               
                  UpdatedBy = @CreatedBy,              
          isCreatePermanent=@IsCreatePermanent,      
          CustomerNumber = @CustomerNumber,      
          SugarCustomerId =@SugarCustomerId,      
          Ranking =@Ranking ,      
          IsDeleted =@IsDeleted    
           WHERE CustomerId = @CustomerId           
                          
    SELECT @OutPutMessage = 'Success'                 
                  
 --Added by shanil because need to send Supply_chain to sugar when ay customer update from ipad      
  Update Supply_Chain set UpdateDate = dbo.GetCDate() where  CustomerID=@CustomerId                   
      
       If(LEN(@SupplyChainIds) > 0)                  
  Begin                    
Declare c1 Cursor Read_only                         
  For                        
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                        
  Open c1                        
  Fetch Next From c1 Into @SingleParentCustomerId                        
                          
  While @@FETCH_STATUS = 0                        
  Begin                       
                        
 if not exists( select top 1 * from supply_chain where CustomerID=@CustomerId and CustomerParentID=@SingleParentCustomerId)                    
                     
 begin                    
  INSERT INTO dbo.[Supply_Chain]                      
          ( CustomerID ,                      
            CustomerParentID ,                      
            CreateDate ,                      
            UpdateDate                      
          )                      
  VALUES  ( @CustomerId ,                    
            @SingleParentCustomerId ,                    
            @CreateDateTime ,                    
           [dbo].[GetCDate]()                     
          )                     
                                
 end                    
                                
  Fetch Next From c1 Into @SingleParentCustomerId                        
  End                        
  Close C1                        
  Deallocate C1                    
    End                   
     --IF (LEN(@CustomerDocumentName) > 0)                        
     --BEGIN                        
     -- DECLARE @FileNameEdit VARCHAR(200)                        
     -- DECLARE C1 CURSOR READ_ONLY FOR                        
     -- SELECT                        
     --  items                        
     -- FROM [dbo].fnSplitString(@CustomerDocumentName, ',')                        
                        
     -- OPEN C1                        
     -- FETCH NEXT FROM C1 INTO @FileNameEdit                        
     -- WHILE @@fetch_status = 0                        
     -- BEGIN                        
     ----  IF (LEN(@FileNameEdit) > 0 AND NOT EXISTS(SELECT TOP 1 CustomerDocumentID FROM CustomerDocument   WHERE CustomerID = @CustomerId AND OriginalFileName = @FileNameEdit))                        
     ----  BEGIN                        
     --   INSERT INTO CustomerDocument (CustomerID, OriginalFileName, CustomerDocumentPath, ImportedFrom,                        
     --   IsExported, CreateDateTime)                        
     --    VALUES (@CustomerId, @FileNameEdit, @FileNameEdit, 3, 0, [dbo].[GetCDate]())                        
     ----  END                        
     --  FETCH NEXT FROM C1 INTO @FileNameEdit                        
     -- END                      
     -- CLOSE C1                        
     -- DEALLOCATE C1                        
     --END                        
                             
    END                        
  ELSE                        
    BEGIN                        
    SELECT                        
     @OutPutMessage = ' Error : Customer With Same Email Id Already Exists '                        
              ----------------------------            
               UPDATE CustomerMaster SET CustomerName = @CustomerName,                      
             AccountType = @AccountType,DistributorID = @DistributorID,                      
                   AccountResponsibility = @AccountResponsibility,                      
             AccountClassification=@AccountClassification,                    
          Fax = @Fax,                      
          Phone = @Phone,EmailID = @EmailID,Team = @Team,                      
          TerritoryID = @TerritoryID,[Broker] = @Broker,                      
          AssociatedInternalSalesGuy = @AssociatedInternalSalesGuy,                      
          Buyer=@Buyer,                    
          ContactName = @ContactName,ContactRole = @ContactRole,                      
          ContactEmail  = @ContactEmail, ContactPhone = @ContactPhone,                      
             StoreCount = @StoreCount, SupplyChainID = @SupplyChainID,                      
           ManagerName = @ManagerName,GeneralComments = @GeneralComments,                      
    --ImportedFrom = @ImportedFrom,                      
    --DeviceCustomerID = @DeviceCustomerID                      
  IsExported = @IsExported,                    
          PhysicalAddress = @PhysicalAddress,                      
          PhysicalAddressCity = @PhysicalAddressCity, PhysicalAddressStateID = @PhysicalAddressStateID,                      
          PhysicalAddressZipCode = @PhysicalAddressZipCode,MailingAddress = @MailingAddress,                 
          MailingAddressCity = @MailingAddressCity, MailingAddressStateID = @MailingAddressStateID,                      
          MailingAddressZipCode = @MailingAddressZipCode,ShippingAddress = @ShippingAddress,                      
          ShippingAddressCity = @ShippingAddressCity,ShippingAddressStateID = @ShippingAddressStateID,                      
          ShippingAddressZipCode = @ShippingAddressZipCode,UpdatedDate = [dbo].[GetCDate](),                      
                  UpdatedBy = @CreatedBy,              
          isCreatePermanent=@IsCreatePermanent,      
          SugarCustomerId =@SugarCustomerId ,      
          Ranking =@Ranking ,      
          IsDeleted =@IsDeleted       
           WHERE CustomerId = @CustomerId                     
                          
    SELECT @OutPutMessage = 'Success'                 
                  
       If(LEN(@SupplyChainIds) > 0)                  
  Begin                    
  Declare c1 Cursor Read_only                         
  For                        
  Select items From [dbo].[fnSplitString] (@SupplyChainIds,',')                        
  Open c1                        
  Fetch Next From c1 Into @SingleParentCustomerId                        
                          
  While @@FETCH_STATUS = 0                          Begin                       
                        
 if not exists( select top 1 * from supply_chain where CustomerID=@CustomerId and CustomerParentID=@SingleParentCustomerId)                    
                     
 begin                    
  INSERT INTO dbo.[Supply_Chain]                      
          ( CustomerID ,                      
            CustomerParentID ,                      
            CreateDate ,                      
            UpdateDate, 
                IsExport                 
          )                      
  VALUES  ( @CustomerId ,                    
 @SingleParentCustomerId ,                    
            @CreateDateTime ,                    
           [dbo].[GetCDate]() ,
           @IsExported                    
          )                     
                                
 end                    
                                
  Fetch Next From c1 Into @SingleParentCustomerId                        
  End                        
  Close C1                        
  Deallocate C1                    
    End                   
                          
              -------------------------------              
    END                
                               
    END               
                  
  --END       
   COMMIT TRANSACTION                      
 END TRY                      
 BEGIN CATCH                      
  SELECT                      
   @OutPutMessage =  ERROR_MESSAGE()                       
  ROLLBACK TRANSACTION                      
 END CATCH                      
                      
END 
GO

    
Alter PROCEDURE [dbo].[InsertSugarSceduleRoute]         
@Mode INT = 0,             
@RouteName    VARCHAR(250)='',                  
@UserID BIGINT = NULL,                  
@RouteDescription VARCHAR(5000)='',                  
@Plannedate DATETIME=NULL,                  
@HouseNumber VARCHAR(500)='',                  
@StreetName VARCHAR(1000)='',                  
@CityID varchar(210) = null,            
@ZipCode VARCHAR(50),                  
@Latitude VARCHAR(50)='',                   
@Longitude  VARCHAR(50)='',                  
@ADDRESSName VARCHAR(500)='',                  
@RouteType VARCHAR(250)='',                 
@CustomerID VARCHAR(max) = '',               
@SugarRouteId varchar(max)='',                 
@OutPutMessage VARCHAR(200) = NULL OUTPUT,                  
@RouteID BIGINT = 0 OUTPUT,    
@CreateDateTime Datetime = null ,  
@StartDateTime Datetime = null,  
@EndDateTime Datetime  = null  
AS                  
BEGIN                  
                
 BEGIN TRANSACTION                  
  BEGIN TRY            
   IF (@Mode = 0)         
   BEGIN              
     IF NOT EXISTS (SELECT TOP 1                
     1                 
     FROM dbo.ScheduleRoutes WHERE Sugar_Ids =@SugarRouteId)                   
     BEGIN                
     INSERT INTO dbo.ScheduleRoutes                   
      ( RouteName,UserID,RouteDescription,PlannedDate,HouseNumber,StreetName,City,ZipCode,                  
        Latitude,Longitude,AddressName,RouteType,UpdateDate,Sugar_Ids,CreatedDate,
        StartDate, EndDate,IsExported               
      )                  
     VALUES  ( @RouteName,@UserID,@RouteDescription,@Plannedate,@HouseNumber,@StreetName,@CityID,                  
       @ZipCode,@Latitude,@Longitude,@ADDRESSName,@RouteType,[dbo].[GetCDate](),@SugarRouteId ,  @CreateDateTime,  
       @StartDateTime,  @EndDateTime ,1          
      )                    
       SELECT                   
       @RouteID = SCOPE_IDENTITY()         
           If(LEN(@CustomerID) > 0)                        
        begin         
        Declare @SingleCustomerId Bigint         
        --Set @CustromerID = '2,3'               
          Declare c1 Cursor Read_only                   
          For                  
          Select items From [dbo].[fnSplitString] (@CustomerID,',')                  
          Open c1                  
          Fetch Next From c1 Into @SingleCustomerId                  
                            
          While @@FETCH_STATUS = 0                  
          Begin                 
         Insert Into RouteStations (RouteId,UserID,CustomerID)                
         values(@RouteID,@UserID,@SingleCustomerId)                
                                  
         Fetch Next From c1 Into @SingleCustomerId                  
          End                  
          Close C1                  
          Deallocate C1            
         end        
     SELECT @OutPutMessage = 'Success'          
             
    END        
   END        
ELSE         
    IF (@Mode = 1)              
  BEGIN        
     IF  EXISTS (SELECT TOP 1                
     1                 
      FROM dbo.ScheduleRoutes WHERE Sugar_Ids =@SugarRouteId)         
   BEGIN         
     UPDATE  dbo.ScheduleRoutes  SET         
        RouteName = @RouteName,        
        UserID=@UserID,        
        RouteDescription=@RouteDescription,        
        PlannedDate=@Plannedate,        
        HouseNumber=@HouseNumber,        
        StreetName=@StreetName,        
        City=@CityID,        
        ZipCode=@ZipCode,                  
        Latitude=@Latitude,        
        Longitude=@Longitude,        
        AddressName=@ADDRESSName,        
        RouteType=@RouteType,        
        UpdateDate=[dbo].[GetCDate](),  
        StartDate = @StartDateTime,  
        EndDate = @EndDateTime ,
        IsExported = 1   
        where  Sugar_Ids =@SugarRouteId       
               
             if  exists( select top 1 * from RouteStations where RouteId=@RouteID)         
            begin       
       Delete from RouteStations where RouteId=@RouteID            
            end       
               
        If(LEN(@CustomerID) > 0)                        
        begin         
             
          Declare @SingleupdateCustomerId Bigint         
           --Set @CustromerID = '2,3'               
           Declare c1 Cursor Read_only                   
           For                  
           Select items From [dbo].[fnSplitString] (@CustomerID,',')                  
           Open c1                  
           Fetch Next From c1 Into @SingleupdateCustomerId                  
                             
           While @@FETCH_STATUS = 0                  
         Begin           
                    
           Insert Into RouteStations (RouteId,UserID,CustomerID)                
           values(@RouteID,@UserID,@SingleupdateCustomerId)         
                        
          Fetch Next From c1 Into @SingleupdateCustomerId                  
        End                  
           Close C1                  
           Deallocate C1                  
       end          
      SELECT @OutPutMessage = 'Success'        
                    
   END        
    END                
                 
               
  COMMIT TRANSACTION                  
 END TRY                  
 BEGIN CATCH                  
  SELECT                  
   @OutPutMessage = ERROR_MESSAGE()                  
  ROLLBACK TRANSACTION                  
 END CATCH                  
                   
END    
GO

          
Alter PROCEDURE [dbo].[AddSugarCallActivity]             
@Mode INT = 0,            
@DeviceCallActivityID VARCHAR(250) = NULL,              
@DeviceCustomerID VARCHAR(250) = NULL,              
@SugarUserId varchar(40)=NULL,              
@CallDate DATETIME = NULL,              
@ActivityType varchar(500) = Null,            
@IsThisFromYourList BIT = 0,              
@GratisProductUsed VARCHAR(2500) = NULL,              
@CarSalesSold VARCHAR(2500) = NULL,              
@Amount DECIMAL(18,2) = 0,              
@Objective VARCHAR(1000) = NULL,              
@Result VARCHAR(MAX) = NULL,              
@Comments VARCHAR(2500) = NULL,              
@ImportedFrom INT = 0,              
@SugarCallActivityID  VARCHAR(MAX) = NULL,              
@SugarCustomerId varchar(40)=NULL,              
@SugarOrderId VARCHAR(40) = NULL,              
@CallActivityId BIGINT = 0 OUTPUT,            
@OutPutMessage VARCHAR(250) = NULL OUTPUT  ,      
@CreateDateTime Datetime = null ,  
@Hours int = 0           
AS              
BEGIN              
              
declare @customerId int        
declare @userId int        
declare @orderId int        
              
select @customerId  = dbo.[GetCustomerIdFromSugarId](@SugarCustomerId)        
select @userId  = dbo.[GetUserIdFromSugarId](@SugarUserId)        
select @orderId  = dbo.[GetOrderIdFromSugarId](@SugarOrderId)        
              
              
 BEGIN TRANSACTION              
  BEGIN TRY               
            
    IF (@Mode = 0)              
    BEGIN              
  IF NOT EXISTS (SELECT TOP 1              
  1              
  FROM CallActivity              
  WHERE CallActivityId = @CallActivityId)              
  BEGIN             
     INSERT INTO CallActivity (DeviceCallActivityID, DeviceCustomerID, CustomerID, UserId, CallDate, ActivityType,              
     IsThisFromYourList, GratisProductUsed, CarSalesSold, Amount, Objective,              
     Result, Comments, ImportedFrom, IsExported, CreateDate,              
     UpdateDate,SugarCallActivityID,OrderId,[Hours])              
      VALUES (@DeviceCallActivityID, @DeviceCustomerID, @customerId, @userId, @CallDate, @ActivityType, @IsThisFromYourList,            
    @GratisProductUsed, @CarSalesSold, @Amount, @Objective, @Result, @Comments, @ImportedFrom, 1,             
    @CreateDateTime, [dbo].[GetCDate](),@SugarCallActivityID,@orderId,@Hours)              
              
   SELECT              
    @CallActivityId = SCOPE_IDENTITY()              
   SELECT              
    @OutPutMessage = 'Success'              
   END              
   END            
    ELSE                
    IF (@Mode = 1)              
    BEGIN              
  IF EXISTS (SELECT TOP 1              
       1              
       FROM CallActivity              
     WHERE CallActivityId = @CallActivityId)              
     BEGIN               
    UPDATE CallActivity              
    SET                 
    CustomerID = @CustomerId,            
    UserId = @UserId,             
    CallDate=@CallDate,            
    ActivityType = @ActivityType,              
    IsThisFromYourList = @IsThisFromYourList,              
    GratisProductUsed = @GratisProductUsed,              
    CarSalesSold = @CarSalesSold,              
    Amount = @Amount,              
    Objective = @Objective,              
    Result = @Result,              
    Comments = @Comments,             
    ImportedFrom=@ImportedFrom,            
    UpdateDate = [dbo].[GetCDate]() ,        
    OrderId  = @orderId ,  
    [Hours] = @Hours,
    IsExported = 1      
    WHERE CallActivityId = @CallActivityId               
    SELECT              
      @OutPutMessage = 'Success'              
                   
    END            
  END              
   --END              
             
 COMMIT TRANSACTION              
 END TRY              
 BEGIN CATCH              
  SELECT              
   @OutPutMessage = ERROR_MESSAGE()              
  ROLLBACK TRANSACTION              
 END CATCH              
END      
GO




Alter PROCEDURE [dbo].[GetCustomerDocumentdetailForSugarpagging]  
 @Pagging int= 0,
 @CurrentUTCDate DateTime = null ,  
@SkipCustomerDocumentid varchar(max) = null       
 
AS    
BEGIN    
 declare @startPage int = @Pagging * 500            
    declare @endPage int = (@Pagging * 500) + 500            
                     
                        
  Declare @dtLastSunc DateTime                       
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'CustomerDocument'                      
                     
  SELECT  *      
FROM    (      
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CustomerDocumentID ) AS RowNum,*       
  from        
   (Select   
        CustomerDocumentID,  
  OriginalFileName,  
  CustomerDocumentPath,  
  cd.ImportedFrom,  
  cd.IsExported,  
  SugarCustomerDocId,  
  DocumentType,  
  CM.SugarCustomerId as CustomerSugarId,  
  UM.Sugar_userid as UserSugarId  
  
        From customerdocument cd      
        left outer join Usermaster UM on UM.userid = cd.UserId  
        left outer join CustomerMaster CM on CM.CustomerId = cd.CustomerID  
             
  Where  (
  --cd.UpdateDateTime >= @dtLastSunc
   (IsDelete=0 OR IsDelete IS NULL)
  And cd.UpdateDateTime <= @CurrentUTCDate
  And cd.IsExported = 0
  And cd.CustomerDocumentID not in (Select items from [dbo].[fnSplitString](@SkipCustomerDocumentid,',')
  )) )t      
  ) AS RowConstrainedResult      
WHERE   RowNum >= @startPage      
    AND RowNum < @endPage       
ORDER BY RowNum      
                 
END   
GO

Alter PROCEDURE [dbo].[GetDeletedCustomerDocumentdetailForSugarpagging]   
 @Pagging int= 0 ,
  @CurrentUTCDate DateTime = null

AS    
BEGIN    
 declare @startPage int = @Pagging * 500            
    declare @endPage int = (@Pagging * 500) + 500            
                     
                        
  Declare @dtLastSunc DateTime                       
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'CustomerDocument'                      
                     
  SELECT  *      
FROM    (      
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CustomerDocumentID ) AS RowNum,*       
  from        
   (Select   
        CustomerDocumentID,  
  OriginalFileName,  
  CustomerDocumentPath,  
  cd.ImportedFrom,  
  cd.IsExported,  
  SugarCustomerDocId,  
  DocumentType,  
  CM.SugarCustomerId as CustomerSugarId,  
  UM.Sugar_userid as UserSugarId  
  
        From customerdocument cd      
        left outer join Usermaster UM on UM.userid = cd.UserId  
        left outer join CustomerMaster CM on CM.CustomerId = cd.CustomerID  
             
  Where  (cd.UpdateDateTime >= @dtLastSunc and cd.IsDelete=1 And cd.UpdateDateTime <= @CurrentUTCDate)) t      
  ) AS RowConstrainedResult      
WHERE   RowNum >= @startPage      
    AND RowNum < @endPage       
ORDER BY RowNum      
                 
END
GO

Alter PROCEDURE [dbo].[GetSupplyChainForSugarPagging] --0   
     @Pagging int= 0 ,
     @CurrentUTCDateTime DateTime = null    
AS      
BEGIN      
declare @startPage int = @Pagging * 500  
declare @endPage int = (@Pagging * 500) + 500  
  
Declare @dtLastSunc DateTime         
   Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Users'        
    
  SELECT  *  
FROM    (SELECT  ROW_NUMBER() OVER ( ORDER BY t.Sugarcustomerid ) AS RowNum,  
  *   
  from (  
    
  
select CM2.Sugarcustomerid, (select CM1.Sugarcustomerid +','  
            from supply_chain itbl  
            inner join CustomerMaster CM on CM.Customerid = itbl.Customerid  
            inner join CustomerMaster CM1 on CM1.CustomerId = itbl.CustomerParentid   
            where itbl.CustomerId=tbl.CustomerId  
            for xml path('')) parentSugarId  
from supply_chain tbl  
inner join CustomerMaster CM2 on CM2.Customerid = tbl.Customerid  
inner join CustomerMaster CM3 on CM3.CustomerId = tbl.CustomerParentid   
where 
--(tbl.UpdateDate > @dtLastSunc )  
(tbl.UpdateDate <= @CurrentUTCDateTime And tbl.IsExport = 0)  

group by tbl.CustomerId,CM2.Sugarcustomerid  
    
  ) t  
  ) AS RowConstrainedResult  
WHERE    RowNum >= @startPage  
    AND RowNum < @endPage   
ORDER BY RowNum  
END  
GO


Create Procedure [dbo].[UpdateSupplyChain]
	@SugarCustomerid varchar(max) = null,
	@DtCurrentUTCTime DateTime = null
as
begin

	Declare @Customerid bigint
	Select @Customerid = isnull(CustomerID,0) From CustomerMAster Where SugarCustomerId = @SugarCustomerid
	
	if(@Customerid > 0)
	Begin
		Update supply_chain Set IsExport = 1 Where  CustomerID = @Customerid And UpdateDate <= @DtCurrentUTCTime
	End

End
GO


Alter PROCEDURE [dbo].[DeleteSceduleRoute]                      
@DeviceRouteID varchar(250) ='',                     
@OutPutMessage VARCHAR(200) = NULL OUTPUT                  
          
                      
AS                      
BEGIN                      
                    
 BEGIN TRANSACTION                      
  BEGIN TRY                      
                   
         If Exists(Select top 1 RouteID From ScheduleRoutes Where DeviceRouteID = @DeviceRouteID)    
         Begin          
   Update ScheduleRoutes Set IsExported = 0, IsDeleted = 1,UpdateDate = [dbo].[GetCDate]() Where  DeviceRouteID = @DeviceRouteID          
   SELECT @OutPutMessage = 'Success'                      
         End    
         Else    
         Begin    
   SELECT @OutPutMessage = 'Device Route Not Exists'                      
         End          
  COMMIT TRANSACTION                      
 END TRY                      
 BEGIN CATCH                      
  SELECT                      
   @OutPutMessage = ERROR_MESSAGE()                      
  ROLLBACK TRANSACTION                      
 END CATCH                      
                       
END 
GO

--05/29/2015


Alter Procedure [dbo].[GetCallActivityForSugarPagging]                  
        @Pagging int= 0 ,    
       @CurrentUTCDate DateTime = null ,      
@SkipCallActivityid varchar(max) = null            
as                  
Begin                  
declare @startPage int = @Pagging * 500          
declare @endPage int = (@Pagging * 500) + 500          
  Declare @dtLastSunc DateTime                 
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'CallActivity'                
                  
     SELECT  *          
FROM    (          
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.CallActivityId ) AS RowNum,*           
  from            
   (Select          
     ca.CallActivityId,           
     ca.Comments,          
     ca.CallDate,          
     ca.ActivityType,          
     ca.IsThisFromYourList,          
     ca.GratisProductUsed,          
     CarSalesSold,            
     ca.Amount,          
     ca.Objective,          
     ca.Result,          
     ca.ImportedFrom,          
     ca.IsExported,          
     ca.SugarCallActivityID,              
     CM.CustomerName as CustomerName ,            
     UM.sugar_userid as AssignedUserId,            
     CM.SugarCustomerId as SugarCustomerId ,          
     ODR.SugarCRMorderid as SugarOrderId ,          
     ca.IsDeleted as Deleted,        
     ca.CreateDate ,      
     ca.Hours   
    From CallActivity ca           
    left outer join CustomerMaster as CM on CM.CustomerID = ca.CustomerID             
    left outer join UserMaster as UM on UM.userid = ca.userid             
    left outer join OrderMaster as ODR on ODR.orderid = ca.orderid          
                 
  Where   
  -- (ca.UpdateDate >= @dtLastSunc)    
  ca.UpdateDate <= @CurrentUTCDate And       
  ca.IsExported = 0 And      
  ca.CallActivityId not in (Select items from [dbo].[fnSplitString](@SkipCallActivityid,','))  
  And ca.ActivityType <> 'Distributor'
  ) t          
  ) AS RowConstrainedResult          
WHERE   RowNum >= @startPage          
    AND RowNum < @endPage           
ORDER BY RowNum          
END         
GO


Alter Procedure [dbo].[GetOrderDetailsForSugarPagging]           
           @Pagging int= 0,    
           @CurrentUTCDate DateTime = null ,      
           @SkipOrderids varchar(max) = null                     
as                              
Begin                     
declare @startPage int = @Pagging * 500                  
declare @endPage int = (@Pagging * 500) + 500                  
                           
                              
  Declare @dtLastSunc DateTime                             
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Orders'                            
                              
  SELECT  *                  
FROM    (                  
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.orderid ) AS RowNum,*                   
  from                    
   (Select om.OrderID,                       
 om.Ordernumber,                  
  UM.UserName as UserName,                              
  UM.sugar_userid as SugarUserId,                  
  CM.SugarCustomerID as SugarCustomerID,                  
  CM.CustomerID, om.SellerName, om.CustomerName, om.SellerRepTobaccoPermitNo , om.OrderAddress,                              
 om.OrderCityId   as OrderAddressCity,                              
 SM.StateCode as OrderAddressState,                    
    om.OrderZipCode as OrderPostalCode,                              
     (Select Top 1 SugarCustomerId From CustomerMaster Where CustomerId = om.CustomerDistributorID) as Distributor,                  
  om.SalesType,          
  StateTobaccoLicense as StateTobaccoLicense,                              
  om.RetailerLicense as  RetailerLicense,                   
  om.CustomerShippingCityID as  CustomerPhysicalCityName,                            
                    
  SM1.StateCode as CustomerPhysicalStateName,                              
                    
  om.CustomerShippingZipCode as CustomerPhysicalAddressZipCode,                   
                               
  om.RetailerSalesTaxCertificate as RetailerSalesTaxCertificate,                              
  om.CustomStatement as CustomStatement,                              
  om.SellerRepTobaccoPermitNo as RepublicTobaccoPermit,                              
  om.RepublicSalesRepository as RepublicSalesRepository,                      
  om.EmailRecipients as EmailTo,                              
  om.CustomerSignatureFilePath as CustomerSignature,                              
  om.CustomerComment as Comment,                              
  0 as Discount,                              
  isnull(om.InvoiceNumber,0) as InvoiceNumber,                  
  om.GrandTotal,                  
  om.SugarCRMOrderID,            
  om.OrderDate,            
  om.PrebookShipdate,            
  om.OpenOrderstatus,        
  om.CreatedDate ,      
  om.PurchaseOrderNumber         
  From OrderMaster as om                              
 inner join CustomerMaster as CM on cm.CustomerID = om.CustomerID                              
 left outer join CustomerMaster as DCM on DCM.CustomerID = CM.DistributorID                              
 left outer join UserMaster UM on UM.USerID = om.createdby                  
 left outer join StateMaster SM on SM.StateId= om.OrderStateId                  
 left outer join StateMaster SM1 on SM1.StateId= om.CustomerShippingStateID                  
                   
 Where  (     
 --(om.UpdatedDate >= @dtLastSunc)    
 om.UpdatedDate <= @CurrentUTCDate      
 And om.IsExported = 0      
 And om.OrderID not in(Select items from [dbo].[fnSplitString](@SkipOrderids,','))  
 And om.importedFrom <> 3  
 )) t                  
  ) AS RowConstrainedResult                  
WHERE   RowNum >= @startPage                  
    AND RowNum < @endPage                   
ORDER BY RowNum                  
END            
GO

  
Create Procedure [dbo].[GetIPADOrderDetailsForSugarPagging]           
           @Pagging int= 0,    
           @CurrentUTCDate DateTime = null ,      
           @SkipOrderids varchar(max) = null                     
as                              
Begin                     
declare @startPage int = @Pagging * 500                  
declare @endPage int = (@Pagging * 500) + 500                  
                           
                              
  Declare @dtLastSunc DateTime                             
  Select @dtLastSunc = LastUpdatedDate From SugarUpdated Where ServiceName = 'Orders'                            
                              
  SELECT  *                  
FROM    (                  
  SELECT  ROW_NUMBER() OVER ( ORDER BY t.orderid ) AS RowNum,*                   
  from                    
   (Select om.OrderID,                       
 om.Ordernumber,                  
  UM.UserName as UserName,                              
  UM.sugar_userid as SugarUserId,                  
  CM.SugarCustomerID as SugarCustomerID,                  
  CM.CustomerID, om.SellerName, om.CustomerName, om.SellerRepTobaccoPermitNo , om.OrderAddress,                              
 om.OrderCityId   as OrderAddressCity,                              
 SM.StateCode as OrderAddressState,                    
    om.OrderZipCode as OrderPostalCode,                              
     (Select Top 1 SugarCustomerId From CustomerMaster Where CustomerId = om.CustomerDistributorID) as Distributor,                  
  om.SalesType,          
  StateTobaccoLicense as StateTobaccoLicense,                              
  om.RetailerLicense as  RetailerLicense,                   
  om.CustomerShippingCityID as  CustomerPhysicalCityName,                            
                    
  SM1.StateCode as CustomerPhysicalStateName,                              
                    
  om.CustomerShippingZipCode as CustomerPhysicalAddressZipCode,                   
                               
  om.RetailerSalesTaxCertificate as RetailerSalesTaxCertificate,                              
  om.CustomStatement as CustomStatement,                              
  om.SellerRepTobaccoPermitNo as RepublicTobaccoPermit,                              
  om.RepublicSalesRepository as RepublicSalesRepository,                      
  om.EmailRecipients as EmailTo,                              
  om.CustomerSignatureFilePath as CustomerSignature,                              
  om.CustomerComment as Comment,                              
  0 as Discount,                              
  isnull(om.InvoiceNumber,0) as InvoiceNumber,                  
  om.GrandTotal,                  
  om.SugarCRMOrderID,            
  om.OrderDate,            
  om.PrebookShipdate,            
  om.OpenOrderstatus,        
  om.CreatedDate ,      
  om.PurchaseOrderNumber         
  From OrderMaster as om                              
 inner join CustomerMaster as CM on cm.CustomerID = om.CustomerID                              
 left outer join CustomerMaster as DCM on DCM.CustomerID = CM.DistributorID                              
 left outer join UserMaster UM on UM.USerID = om.createdby                  
 left outer join StateMaster SM on SM.StateId= om.OrderStateId                  
 left outer join StateMaster SM1 on SM1.StateId= om.CustomerShippingStateID                  
                   
 Where  (     
 --(om.UpdatedDate >= @dtLastSunc)    
 om.UpdatedDate <= @CurrentUTCDate      
 And om.IsExported = 0      
 And om.OrderID not in(Select items from [dbo].[fnSplitString](@SkipOrderids,','))  
 And om.importedFrom = 3  
 And cm.AccountType = 2  
 )) t                  
  ) AS RowConstrainedResult                  
WHERE   RowNum >= @startPage                  
    AND RowNum < @endPage                   
ORDER BY RowNum                  
END            
GO



  
  
    
Alter Procedure [dbo].[GetCustomerDocsLogin]        
@UserID BIGINT = 0,                                                 
@LoginDate DateTime = Null,    
@CurrentUTC datetime = null     
as        
begin       
      
      
DECLARE @TerritoryId VARCHAR(MAX)                              
    SELECT @TerritoryId = um.TerritoryID From UserMaster um WHERE um.UserID = @UserID                             
            
 Declare @CustomerList varchar(max)                          
 Select @CustomerList = [dbo].[fnGetCustomerBasedOnTerriotory](@TerritoryId,',')      
        
 IF EXISTS (SELECT 1 FROM UserCustomer WHERE UserId = @UserID)      
BEGIN      
  Declare @KAMCustomerList varchar(max)                      
  Select @KAMCustomerList = CustomerId FROM UserCustomer WHERE UserId = @UserID      
  set @CustomerList = @KAMCustomerList+ ',' +  @CustomerList       
END      
      
;With CTE1(CustomerID,  [CustomerDocumentID],[OriginalFileName],[CustomerDocumentPath],[ImportedFrom],[UpdatedDate],[CreateDate],[DeviceDocumentID],[IsDelete],[DocumentType] )  
AS  
(        
Select Distinct Main.CustomerID,  
(        
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(30),A.[CustomerDocumentID]),' ') FROM CustomerDocument A        
Where A.CustomerID =Main.CustomerID FOR XML PATH('')),1,1,'') + '|'         
)As [CustomerDocumentID],        
(        
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(max),A.[OriginalFileName]),' ') FROM CustomerDocument A        
Where A.CustomerID =Main.CustomerID FOR XML PATH('')),1,1,'') + '|'         
)As [OriginalFileName],        
(        
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(max),A.[CustomerDocumentPath]),' ') FROM CustomerDocument A        
Where A.CustomerID =Main.CustomerID FOR XML PATH('')),1,1,'') + '|'         
)As [CustomerDocumentPath],        
(        
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(20),A.[ImportedFrom]),' ') FROM CustomerDocument A        
Where A.CustomerID =Main.CustomerID FOR XML PATH('')),1,1,'') + '|'         
)As [ImportedFrom],      
(        
Select Top 1 STUFF((SELECT '|' + CONVERT(VARCHAR(10),A.[UpdateDateTime],101) + ' ' + CONVERT(VARCHAR(10),A.[UpdateDateTime],108) FROM CustomerDocument A        
Where A.CustomerID =Main.CustomerID FOR XML PATH('')),1,1,'') + '|'         
)As [UpdatedDate] ,      
(        
Select Top 1 STUFF((SELECT '|' + CONVERT(VARCHAR(10),A.[CreateDateTime],101) + ' ' + CONVERT(VARCHAR(10),A.[CreateDateTime],108) FROM CustomerDocument A        
Where A.CustomerID =Main.CustomerID FOR XML PATH('')),1,1,'') + '|'         
)As [CreateDate],      
(        
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(250),A.[DeviceDocumentID]),' ') FROM CustomerDocument A        
Where A.CustomerID =Main.CustomerID FOR XML PATH('')),1,1,'') + '|'         
)As [DeviceDocumentID],      
(        
Select Top 1 STUFF((SELECT '|' + case A.[IsDelete] when 1 then 'true' else 'false' end FROM CustomerDocument A        
Where A.CustomerID =Main.CustomerID FOR XML PATH('')),1,1,'') + '|'         
)As [IsDelete],      
(        
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(30),A.[DocumentType]),' ') FROM CustomerDocument A        
Where A.CustomerID =Main.CustomerID FOR XML PATH('')),1,1,'') + '|'         
)As [DocumentType]      
       
      
 From         
CustomerDocument  Main        
 where Main.CustomerID   IN                             
(Select items from [dbo].[fnSplitString](@CustomerList ,','))        
and Main.UpdateDateTime > @LoginDate           
And Main.UpdateDateTime <= @CurrentUTC  
)
SELECT * FROM CTE1  

End      
GO

              
Alter Procedure [dbo].[GetProductAddionalDocumentLogin]          
 @TerritoryId VARCHAR(MAX) = '' ,          
 @UpdateDate datetime = null,      
   @CurrentUTC datetime = null            
as          
begin          
          
 Declare @ProductList varchar(max)                        
   Select @ProductList = [dbo].[fnGetProductsBasedOnTerriotory](@TerritoryId,',')           
          
;With CTE1(Productid,  ProductAdditionalDocumentID,DocumentFilePath,ImportedFrom,DocumentType,[LangID],[Priority],[UpdatedDateTime] )  
AS  
(  
Select Distinct Main.ProductID,    
(          
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(30),A.[ProductAdditionalDocumentID]),' ') FROM ProductAdditionalDocument A          
Where A.ProductId =Main.ProductID FOR XML PATH('')),1,1,'') + '|'           
)As [ProductAdditionalDocumentID],          
(          
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(max),A.[DocumentFilePath]),' ') FROM ProductAdditionalDocument A          
Where A.ProductId =Main.ProductID FOR XML PATH('')),1,1,'') + '|'           
)As [DocumentFilePath],          
(          
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(10),A.[ImportedFrom]),' ') FROM ProductAdditionalDocument A          
Where A.ProductId =Main.ProductID FOR XML PATH('')),1,1,'') + '|'           
)As [ImportedFrom],          
(          
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(20),A.[DocumentType]),' ') FROM ProductAdditionalDocument A          
Where A.ProductId =Main.ProductID FOR XML PATH('')),1,1,'') + '|'           
)As [DocumentType],          
(          
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(10),A.[LangID]),' ') FROM ProductAdditionalDocument A          
Where A.ProductId =Main.ProductID FOR XML PATH('')),1,1,'') + '|'           
)As [LangID],          
(          
Select Top 1 STUFF((SELECT '|' + ISNULL(CONVERT(varchar(10),A.[Priority]),' ') FROM ProductAdditionalDocument A          
Where A.ProductId =Main.ProductID FOR XML PATH('')),1,1,'') + '|'           
)As [Priority],          
(          
Select Top 1 STUFF((SELECT '|' + CONVERT(VARCHAR(10),A.[UpdatedDate],101) + ' ' + CONVERT(VARCHAR(10),A.[UpdatedDate],108) FROM ProductAdditionalDocument A          
Where A.ProductId =Main.ProductID FOR XML PATH('')),1,1,'') + '|'           
)As [UpdatedDateTime]     
    
 From           
ProductAdditionalDocument  Main          
WHERE                              
 main.UpdatedDate > @UpdateDate          
And main.UpdatedDate <= @CurrentUTC      
And  
Main.ProductID Not IN (                              
Select items from [dbo].[fnSplitString](@ProductList ,',')                        
   )           
)  
  
SELECT * FROM CTE1  
  
End     
Go



Create Procedure [dbo].[UpdateSugarID]
	@CallActivityid bigint = 0,
	@IsUpdateDate bit = null,
	@UpdateDate Datetime = null,
	@SugarCallActivitid varchar(250) = null,
	@IsDelete bit = null,
	@IsExported bit = null
as
begin
	if (@IsUpdateDate = 1)
	Begin
	Update CallActivity  Set @UpdateDate = @UpdateDate,
	SugarCallActivityID = @SugarCallActivitid,
	IsDeleted = @IsDelete,
	IsExported = @IsExported
	Where CallActivityId = @CallActivityid
	
	End
	Else
	Begin
		Update CallActivity  Set
	SugarCallActivityID = @SugarCallActivitid,
	IsDeleted = @IsDelete,
	IsExported = @IsExported
	Where CallActivityId = @CallActivityid
	
	End


End
GO






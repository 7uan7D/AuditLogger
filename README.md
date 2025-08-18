📘 Audit Logger - README
Overview

The Audit Logger is a .NET class library that helps you capture and persist audit logs for create, update, and delete operations in your application.
It records:

User ID (who performed the action)

Action (Create, Update, Delete)

Table Name (entity being changed)

Item ID (primary key of the record)

Changes (old vs new values)

Origin (IP address of the request)

Timestamp

Logs are stored in a SQL database for easy tracking and reporting.

---

Installation

Use create_auditlog_table.sql

CREATE TABLE AuditLogs ( Id UNIQUEIDENTIFIER PRIMARY KEY, Timestamp DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(), UserId NVARCHAR(100), Action NVARCHAR(50), TableName NVARCHAR(100), ItemId NVARCHAR(100), Changes NVARCHAR(MAX), Origin NVARCHAR(100), Metadata NVARCHAR(MAX) );

Add the AuditLogger project or DLL to your solution.

Add the connection string in your Web.config (or appsettings.json for .NET Core):

<connectionStrings>
  <add name="DefaultConnection" 
       connectionString="Server=YOUR_SERVER;Database=WHITETIGERS;User Id=sa;Password=yourpassword;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>

---

Usage
Step 1: Inject the logger

Create an instance of SqlAuditLogger using your connection string:

var connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
var logger = new SqlAuditLogger(connStr);

---

Step 2: Build audit context

Use AuditHelper to capture UserId and Origin IP:

var userId = User.Identity.GetUserId();

ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
string originIp = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]
?? Request.UserHostAddress;
if (originIp == "::1" || originIp == "127.0.0.1")
{
using (var client = new WebClient())
{
originIp = client.DownloadString("https://api.ipify.org");
}
}

var context = AuditHelper.BuildContext(newModel, userId, originIp);

---

Step 3: Detect action and changes

Compare old and new objects:

var action = AuditHelper.DetectAction(oldModel, newModel);
var changes = AuditHelper.DiffObjects(oldModel, newModel);

---

Step 4: Create log entry

var logEntry = new AuditLogEntry
{
UserId = context.UserId,
Action = action,
TableName = context.TableName,
ItemId = newModel.DOJCode,
Changes = changes,
Origin = context.OriginIp,
};

---

Step 5: Save log

await logger.LogAsync(logEntry);

---

Full Example (Controller)

Here’s how you can integrate Audit Logger inside your Save action:

#region Save
[HttpPost]
public async Task<JsonResult> Save(DojangViewModel oView)
{

            //create variable and return
            SaveViewModels<DojangViewModel> oResult = new SaveViewModels<DojangViewModel>();
            oResult.ResponseMessage = "";
            dojang oModel = null;
            dojang oldModel = null;

            //handle update or create
            if (oView.DOJCode.HasValue())
            {
                oldModel = DojangService.GetRecordByCode(oView.DOJCode);
                if (oldModel == null)
                {
                    throw new KeyNotFoundException($"Dojang with code {oView.DOJCode} not found.");
                }

                var oldModelClone = JsonConvert.DeserializeObject<dojang>(
                    JsonConvert.SerializeObject(oldModel)
                );

                oModel = oView.ToDataModel(oldModel);

                oldModel = oldModelClone;
            }
            else
            {
                oModel = oView.ToDataModel();
            }

            //save
            oModel = DojangService.SaveRecord(oModel);

            //prepare for audit logger
            var connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            var logger = new SqlAuditLogger(connStr);

            //userid
            var userId = User.Identity.GetUserId();

            //ip
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string originIp = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]
                  ?? Request.UserHostAddress;
            if (originIp == "::1" || originIp == "127.0.0.1")
            {
                using (var client = new WebClient())
                {
                    originIp = client.DownloadString("https://api.ipify.org");
                }
            }

            var context = AuditHelper.BuildContext(oModel, userId, originIp);

            //action
            var action = AuditHelper.DetectAction(oldModel, oModel);

            //change
            var changes = AuditHelper.DiffObjects(oldModel, oModel);

            //create logentry
            var logEntry = new AuditLogEntry
            {
                UserId = context.UserId,
                Action = action,
                TableName = context.TableName,
                ItemId = oModel.DOJCode,
                Changes = changes,
                Origin = context.OriginIp,
            };

            //save log
            await logger.LogAsync(logEntry);

            oResult.Record = oModel.ToViewModel();
            return Json(oResult, JsonRequestBehavior.AllowGet);
        }

---

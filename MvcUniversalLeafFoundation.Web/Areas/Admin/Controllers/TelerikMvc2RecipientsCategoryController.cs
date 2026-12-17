
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Net;
    using System.Web;
    using System.Web.Mvc;
    using System.IO;
    using System.Web.UI.WebControls;
    using MvcUniversalLeafFoundation.Web.Areas.Admin.Models;
    using MvcUniversalLeafFoundation.BL;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;
    using MvcUniversalLeafFoundation.Repository;

    namespace MvcUniversalLeafFoundation.Web.Areas.Admin.Controllers
    {
    
    public class TelerikMvc2RecipientsCategoryController : AdminBaseObjectController
    {
    // GET: RecipientsCategory
    private IRecipientsCategoryBL bl;

    public TelerikMvc2RecipientsCategoryController()
    {
    bl = new AdminRecipientsCategoryBL(new AdminRecipientsCategoryXmlRepository());
    }

    public ActionResult Index()
    {
    List<RecipientsCategoryViewModel> recipientsCategoryViewModels = new List<RecipientsCategoryViewModel>();
    IEnumerable<RecipientsCategory> recipientsCategorys = bl.GetRecipientsCategorys();
    foreach (var recipientsCategory in recipientsCategorys)
    {
    recipientsCategoryViewModels.Add(new RecipientsCategoryViewModel()
    {
    RecipientsCategoryId = recipientsCategory.RecipientsCategoryId,
RecipientsCategoryNumber = recipientsCategory.RecipientsCategoryNumber,
RecipientsCategoryName = recipientsCategory.RecipientsCategoryName,
RecipientsCategoryActiveYesNo = recipientsCategory.RecipientsCategoryActiveYesNo
    });
    }


    return View(recipientsCategoryViewModels);
    }

    // GET: RecipientsCategory/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    RecipientsCategory recipientsCategory = bl.GetRecipientsCategoryById((int)id);
    if (recipientsCategory == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    RecipientsCategoryViewModel recipientsCategoryViewModel = new RecipientsCategoryViewModel()
    {
    RecipientsCategoryId = recipientsCategory.RecipientsCategoryId,
RecipientsCategoryNumber = recipientsCategory.RecipientsCategoryNumber,
RecipientsCategoryName = recipientsCategory.RecipientsCategoryName,
RecipientsCategoryActiveYesNo = recipientsCategory.RecipientsCategoryActiveYesNo
    };

    return View(recipientsCategoryViewModel);

    }


    // GET: RecipientsCategory/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: RecipientsCategory/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(RecipientsCategoryViewModel recipientsCategoryViewModel)
    {
    try
    {
    if (recipientsCategoryViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    RecipientsCategory recipientsCategory = new RecipientsCategory()
    {
    RecipientsCategoryId = 1,
RecipientsCategoryNumber = recipientsCategoryViewModel.RecipientsCategoryNumber,
RecipientsCategoryName = recipientsCategoryViewModel.RecipientsCategoryName,
RecipientsCategoryActiveYesNo = recipientsCategoryViewModel.RecipientsCategoryActiveYesNo
    };

    if (bl.InsertRecipientsCategory(recipientsCategory))
    {
    if (recipientsCategory.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2RecipientsCategory", new { id = recipientsCategory.RecipientsCategoryId, area = "Admin" });
    }
    else
    {
    DisplayAlert(recipientsCategory.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(recipientsCategory));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(recipientsCategoryViewModel);
    }

    // GET: RecipientsCategory/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    RecipientsCategory recipientsCategory = bl.GetRecipientsCategoryById((int)id);
    if (recipientsCategory == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    RecipientsCategoryViewModel recipientsCategoryViewModel = new RecipientsCategoryViewModel()
    {
    RecipientsCategoryId = recipientsCategory.RecipientsCategoryId,
RecipientsCategoryNumber = recipientsCategory.RecipientsCategoryNumber,
RecipientsCategoryName = recipientsCategory.RecipientsCategoryName,
RecipientsCategoryActiveYesNo = recipientsCategory.RecipientsCategoryActiveYesNo
    };

    return View(recipientsCategoryViewModel);

    }

    // POST: RecipientsCategory/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, RecipientsCategoryViewModel recipientsCategoryViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (recipientsCategoryViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    RecipientsCategory recipientsCategory = new RecipientsCategory()
    {
    RecipientsCategoryId = recipientsCategoryViewModel.RecipientsCategoryId,
RecipientsCategoryNumber = recipientsCategoryViewModel.RecipientsCategoryNumber,
RecipientsCategoryName = recipientsCategoryViewModel.RecipientsCategoryName,
RecipientsCategoryActiveYesNo = recipientsCategoryViewModel.RecipientsCategoryActiveYesNo
    };

    if (bl.UpdateRecipientsCategory(recipientsCategory))
    {
    if (recipientsCategory.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2RecipientsCategory", new { id = recipientsCategory.RecipientsCategoryId, area = "Admin" });
    }
    else
    {
    DisplayAlert(recipientsCategory.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(recipientsCategory));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(recipientsCategoryViewModel);
    }


    // POST: RecipientsCategory/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    RecipientsCategory recipientsCategory = bl.GetRecipientsCategoryById(id);
    if (recipientsCategory != null)
    {

    if (bl.DeleteRecipientsCategory(id, recipientsCategory))
    {
    if (recipientsCategory.ErrID != 0)
    {
    msg = recipientsCategory.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "RecipientsCategoryId cannot be zero.";
    }
    }
    else
    {
    msg = "RecipientsCategory is null.";
    }

    }
    else
    {
    msg = "id cannot be zero.";
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
    }

    protected string MsgText(RecipientsCategory recipientsCategory)
    {
    string msg = string.Empty;

    if (recipientsCategory != null)
    {

    Dictionary<string, string>
    isVal = bl.RecipientsCategoryIsValid(recipientsCategory);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "RecipientsCategory cannot be null.";
    }

    return msg;
    }

    }

  
    }
  

    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Net;
    using System.Web;
    using System.Web.Mvc;
    using System.IO;
    using System.Web.UI.WebControls;
    using Kendo.Mvc.Extensions;
    using Kendo.Mvc.UI;
    using MvcUniversalLeafFoundation.Web.Areas.Admin.Models;
    using MvcUniversalLeafFoundation.BL;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;
    using MvcUniversalLeafFoundation.Repository;

    namespace MvcUniversalLeafFoundation.Web.Areas.Admin.Controllers
    {
    
    public class TelerikMvcTypeGiftController : AdminBaseObjectController
    {
    private ITypeGiftBL bl;

    public TelerikMvcTypeGiftController()
    {
    bl = new AdminTypeGiftBL(new AdminTypeGiftXmlRepository());
    }

    // GET: TelerikMvcGrid
    public ActionResult Index()
    {
    return View();
    }

    public ActionResult EditingPopup_Read([DataSourceRequest] DataSourceRequest request)
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    List<TypeGiftViewModel> typeGiftViewModels = new List<TypeGiftViewModel>();
    IEnumerable<TypeGift> typeGifts = bl.GetTypeGifts();
    foreach (var typeGift in typeGifts)
    {
    typeGiftViewModels.Add(new TypeGiftViewModel()
    {
    TypeGiftID = typeGift.TypeGiftID,
TypeGiftName = typeGift.TypeGiftName,
TypeGiftActiveYesNo = typeGift.TypeGiftActiveYesNo
    });
    }
    return Json(typeGiftViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, TypeGiftViewModel typeGiftViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (typeGiftViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    TypeGift typeGift = new TypeGift()
    {
    TypeGiftID = 1,
TypeGiftName = typeGiftViewModel.TypeGiftName,
TypeGiftActiveYesNo = typeGiftViewModel.TypeGiftActiveYesNo
    };

    if (bl.InsertTypeGift(typeGift))
    {
    if (typeGift.ErrID != 0)
    {
    DisplayAlert(typeGift.ErrText);
    }
    else
    {
    typeGiftViewModel.TypeGiftID = typeGift.TypeGiftID;
    }
    }
    else
    {
    DisplayAlert(MsgText(typeGift));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { typeGiftViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, TypeGiftViewModel typeGiftViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (typeGiftViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    TypeGift typeGift = new TypeGift()
    {
    TypeGiftID = typeGiftViewModel.TypeGiftID,
TypeGiftName = typeGiftViewModel.TypeGiftName,
TypeGiftActiveYesNo = typeGiftViewModel.TypeGiftActiveYesNo
    };

    if (bl.UpdateTypeGift(typeGift))
    {
    if (typeGift.ErrID != 0)
    {
    DisplayAlert(typeGift.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(typeGift));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { typeGiftViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, TypeGiftViewModel typeGiftViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (typeGiftViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    TypeGift typeGift = bl.GetTypeGiftById(typeGiftViewModel.TypeGiftID);

    if (bl.DeleteTypeGift(typeGift.TypeGiftID, typeGift))
    {
    if (typeGift.ErrID != 0)
    {
    DisplayAlert(typeGift.ErrText);
    }
    }
    else
    {
    DisplayAlert("TypeGiftID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { typeGiftViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(TypeGift typeGift)
    {
    string msg = string.Empty;

    if (typeGift != null)
    {

    Dictionary<string, string>
    isVal = bl.TypeGiftIsValid(typeGift);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "TypeGift cannot be null.";
    }

    return msg;
    }

    }
  
    }
  
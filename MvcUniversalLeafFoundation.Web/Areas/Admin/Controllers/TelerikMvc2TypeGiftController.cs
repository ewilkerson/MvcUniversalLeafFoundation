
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
    
    public class TelerikMvc2TypeGiftController : AdminBaseObjectController
    {
    // GET: TypeGift
    private ITypeGiftBL bl;

    public TelerikMvc2TypeGiftController()
    {
    bl = new AdminTypeGiftBL(new AdminTypeGiftXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(typeGiftViewModels);
    }

    // GET: TypeGift/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    TypeGift typeGift = bl.GetTypeGiftById((int)id);
    if (typeGift == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    TypeGiftViewModel typeGiftViewModel = new TypeGiftViewModel()
    {
    TypeGiftID = typeGift.TypeGiftID,
TypeGiftName = typeGift.TypeGiftName,
TypeGiftActiveYesNo = typeGift.TypeGiftActiveYesNo
    };

    return View(typeGiftViewModel);

    }


    // GET: TypeGift/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: TypeGift/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(TypeGiftViewModel typeGiftViewModel)
    {
    try
    {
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
    if (typeGift.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2TypeGift", new { id = typeGift.TypeGiftID, area = "Admin" });
    }
    else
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
    return View(typeGiftViewModel);
    }

    // GET: TypeGift/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    TypeGift typeGift = bl.GetTypeGiftById((int)id);
    if (typeGift == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    TypeGiftViewModel typeGiftViewModel = new TypeGiftViewModel()
    {
    TypeGiftID = typeGift.TypeGiftID,
TypeGiftName = typeGift.TypeGiftName,
TypeGiftActiveYesNo = typeGift.TypeGiftActiveYesNo
    };

    return View(typeGiftViewModel);

    }

    // POST: TypeGift/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, TypeGiftViewModel typeGiftViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (typeGift.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2TypeGift", new { id = typeGift.TypeGiftID, area = "Admin" });
    }
    else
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
    return View(typeGiftViewModel);
    }


    // POST: TypeGift/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    TypeGift typeGift = bl.GetTypeGiftById(id);
    if (typeGift != null)
    {

    if (bl.DeleteTypeGift(id, typeGift))
    {
    if (typeGift.ErrID != 0)
    {
    msg = typeGift.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "TypeGiftID cannot be zero.";
    }
    }
    else
    {
    msg = "TypeGift is null.";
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
  
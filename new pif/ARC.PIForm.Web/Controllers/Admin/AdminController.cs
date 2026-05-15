using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ARC.PIForm.Model;
using ARC.PIForm.Model.Entities;
using ARC.PIForm.Service.Services;

namespace ARC.PIForm.Web.Controllers.Admin
{
    public class AdminController : Controller
    {
        private CandidateService _candidateService;
        private int PageRowsCount = 20;
        private CandidateService CandidateService
        {
            get { return _candidateService ?? new CandidateService(); }
            set { _candidateService = value; }
        }

        // GET: Admin
        public ActionResult Index()
        {
            CandidateFilterData filterData = new CandidateFilterData();
            filterData.PageIndex = 1;
            filterData.PageSize = PageRowsCount;
            filterData.Status = "Created";
            List<NewCandidateDetail> lstCandidates = CandidateService.GetCandidateSearchList(filterData);
            TempData["GridActivePageIndex"] = 1;
            int GridTotalPageCount = 1;
            try
            {
                
                if (lstCandidates != null)
                {
                    if (lstCandidates.Count > 0)
                    {
                        int totalRowCount = lstCandidates[0].TotalCount;
                        if ((double)totalRowCount % (double)PageRowsCount > 0)
                        {
                            GridTotalPageCount = Convert.ToInt32(Math.Floor((double)totalRowCount / (double)PageRowsCount)) + 1;
                        }
                        else if ((double)totalRowCount % (double)PageRowsCount == 0)
                        {
                            GridTotalPageCount = Convert.ToInt32(Math.Floor((double)totalRowCount / (double)PageRowsCount));
                        }
                    }
                }
            }
            catch
            {

            }
            TempData["totalRowCount"] = GridTotalPageCount;
            return View(lstCandidates);
        }

        public ActionResult FilteredData(string page, string name, string email, string status, DateTime? sDate, DateTime? eDate)
        {

            CandidateFilterData filterData = new CandidateFilterData();
            TempData["GridActivePageIndex"] = page;
            filterData.PageIndex = int.Parse(page);
            filterData.PageSize = PageRowsCount;
            filterData.Name = name;
            filterData.EmailAddress = email;
            filterData.Status = status;
            //if (filterData.Status == "--All--")
            //{
            //    filterData.Status = "Created";
            //}
            filterData.FromDate = sDate;
            filterData.ToDate = eDate;
            List<NewCandidateDetail> lstCandidates = CandidateService.GetCandidateSearchList(filterData);
            int GridTotalPageCount = 1;
            //Set Pagination Parameters
            try
            {

                if (lstCandidates != null)
                {
                    if (lstCandidates.Count > 0)
                    {
                        int totalRowCount = lstCandidates[0].TotalCount;
                        if ((double)totalRowCount % (double)PageRowsCount > 0)
                        {
                            GridTotalPageCount = Convert.ToInt32(Math.Floor((double)totalRowCount / (double)PageRowsCount)) + 1;
                        }
                        else if ((double)totalRowCount % (double)PageRowsCount == 0)
                        {
                            GridTotalPageCount = Convert.ToInt32(Math.Floor((double)totalRowCount / (double)PageRowsCount));
                        }
                    }
                }
            }
            catch
            {

            }
            TempData["totalRowCount"] = GridTotalPageCount;
            return PartialView("~/Views/Admin/IndexSearch.cshtml", lstCandidates);

        }

        [HttpGet]
        public JsonResult GetCandidateList(CandidateFilterData filterData, int page = 0, int rows = 10)
        {
            List<NewCandidateDetail> lstCandidates = CandidateService.GetCandidateSearchList(filterData);

            //Get candidates list here

            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int totalRecords = lstCandidates.Count();
            int totalPages = (int)Math.Ceiling((float)totalRecords / (float)pageSize);

            var data = lstCandidates.OrderByDescending(c => c.CandidateId)
                            .Skip(pageSize * (page - 1))
                            .Take(pageSize).ToList()
                            .Select(d => new
                            {
                                CandidateId = d.CandidateId,
                                CandidateName = d.CandidateName,
                                CandidateEmail = d.CandidateEmail,
                                CreatedDate = d.CreatedDate.ToShortDateString(),
                                Status = d.Status
                            });


            var jsonData = new
            {
                total = totalPages,
                page = data.Count() == 0 ? 0 : page,
                records = totalRecords,
                rows = data
            };

            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CreateEmployeeInEmpMaster(int candidateId, string empType, string location, string prefix)
        {
            //int id = Convert.ToInt32(Session["CandidateId"]);
            int id = 0;
            var data = CandidateService.GetCandidateDetailsFromAdminId(candidateId);
            var candidateViewData = CandidateService.GetCandidateDetails(data.CandidateId);
            if (candidateViewData != null)
            {
                id = data.CandidateId;
            }
            int result = 0;
            if (candidateViewData != null)
            {
                result = CandidateService.InsertToEmpMaster(candidateViewData, id, location, empType, prefix);
            }
            var jsonData = "";
            if (result > 0)
            {
                int candidateAdminId= Convert.ToInt32(Session["CandidateAdminId"]);
                bool updateStatus = CandidateService.UpdateCandidateAdminEmpCreatedStatus(candidateAdminId, Enums.Statuses.EmployeeCreated.ToString());
                if (updateStatus == true)
                {
                    jsonData = "success";
                }
                else
                {
                    jsonData = "fail";
                }
            }
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }
    }
}
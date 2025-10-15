using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.Admin
{
    public class FaqService : BaseService, IFaqService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;

        #endregion


        #region || *** CTOR *** ||
        public FaqService(LCContext lCContext, IHttpContextAccessor httpContextAccesor) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion

        #region || *** Methods *** ||

        /// <summary>
        /// Gets the faq list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        public ResponseData<DataTableList<AdminFaqModel>> GetList(DTParameters dtParam)
        {
            var response = new ResponseData<DataTableList<AdminFaqModel>>();
            try
            {
                var faqData = _lCContext.Faq.Where(x => x.Status != (sbyte)Status.Deleted).AsQueryable();
                int totalRecordsCount = faqData.Count();
                if (dtParam.Columns != null)
                {
                    var sbQuestionKey = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminFaqModel.Question))?.Search?.Value;
                    var sbDisplayOrderKey = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminFaqModel.DisplayOrder))?.Search?.Value;
                    var sbStatus = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminFaqModel.Status))?.Search?.Value;

                    if (!string.IsNullOrEmpty(sbQuestionKey))
                    {
                        faqData = faqData.Where(r => r.Question.Contains(sbQuestionKey.Trim()));
                    }

                    if (!string.IsNullOrEmpty(sbDisplayOrderKey))
                    {
                        faqData = faqData.Where(r => r.DisplayOrder == Convert.ToInt32(sbDisplayOrderKey));
                    }

                    if (!string.IsNullOrEmpty(sbStatus))
                    {
                        faqData = faqData.Where(r => r.Status == Convert.ToInt32(sbStatus));
                    }
                }
                int searchCount = faqData.Count();
                var querySelector = faqData.Select(x => new AdminFaqModel
                {
                    Id = new Guid(x.Id),
                    Question = x.Question,
                    DisplayOrder = x.DisplayOrder,
                    Status = x.Status
                });
                querySelector = FieldSortingUtility.EntitySortByDatatableParam(querySelector, dtParam, FieldSortingUtility.FaqFieldSort);
                var result = querySelector.GetPaged(dtParam.PageIndex == 0 ? 1 : dtParam.PageIndex + 1, dtParam.Length);

                response.Data = new DataTableList<AdminFaqModel>()
                {
                    draw = dtParam.Draw,
                    recordsFiltered = result.RowCount,
                    recordsTotal = result.RowCount,
                    data = result.Results.AsEnumerable()
                };
                response.Status = true;
                response.Message = Messages.Success;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>

        public ResponseData<AdminFaqModel> GetById(string id)
        {
            var response = new ResponseData<AdminFaqModel>();
            try
            {
                var faqData = _lCContext.Faq.Where(x => x.Id == id).FirstOrDefault();
                var entity = faqData.ToType<AdminFaqModel>();
                response.Data = entity;
                response.Status = true;
                response.Message = Messages.Success;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public ResponseData<AdminFaqModel> Delete(string id)
        {
            var response = new ResponseData<AdminFaqModel>();
            try
            {
                var oldFaq = _lCContext.Faq.Where(x => x.Id == id).FirstOrDefault();

                if (oldFaq != null)
                {
                    oldFaq.Status = (int)Status.Deleted;
                    _lCContext.Update(oldFaq);
                    _lCContext.SaveChanges();
                    response.Status = true;
                    response.Message = string.Format(Messages.Deleted, "FAQ");
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        public ResponseData<AdminFaqModel> Upsert(AdminFaqModel model)
        {
            var response = new ResponseData<AdminFaqModel>();

            try
            {
                if (!IsQuestionExist(model.Question, model.Id.ToString()).Status)
                {
                    if (!IsDisplayOrderExist(model.DisplayOrder, model.Id.ToString()).Status)
                    {
                        SetBaseValue(model, model.Id.ToString());

                        //update
                        if (model.Id != Guid.Empty && !string.IsNullOrEmpty(model.Id.ToString()))
                        {
                            var oldFaq = _lCContext.Faq.Where(x => x.Id == model.Id.ToString()).FirstOrDefault();

                            if (oldFaq != null)
                            {
                                oldFaq.Question = model.Question;
                                oldFaq.Answer = model.Answer;
                                oldFaq.DisplayOrder = model.DisplayOrder;
                                oldFaq.Status = model.Status;
                                oldFaq.UpdatedBy = model.UpdatedBy;
                                oldFaq.UpdatedOn = DateTime.UtcNow;

                                _lCContext.Update(oldFaq);
                                _lCContext.SaveChanges();

                                response.Data = oldFaq.ToType<AdminFaqModel>();
                            }
                        }
                        else //insert
                        {
                            // Convert model to entity object
                            var entity = model.ToType<Faq>();
                            entity.Id = Guid.NewGuid().ToString();
                            _lCContext.Add(entity);
                            _lCContext.SaveChanges();

                            response.Data = entity.ToType<AdminFaqModel>();
                        }
                        response.Status = true;
                        response.Message = Messages.Success;
                    }
                    else
                    {
                        response.Status = false;
                        response.Message = string.Format(Messages.AlreadyExist, "Display Order " + model.DisplayOrder);
                    }
                }
                else
                {
                    response.Status = false;
                    response.Message = string.Format(Messages.AlreadyExist, model.Question);
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }



        /// <summary>
        /// Get display order
        /// </summary>       
        /// <returns></returns>

        public ResponseData<int> GetLastDisplayOrder()
        {
            var response = new ResponseData<int>();
            try
            {

                var maxFaqObject = _lCContext.Faq.Where(x => x.Status != (sbyte)Status.Deleted).ToList().OrderByDescending(item => item.DisplayOrder).First();
                if (maxFaqObject != null)
                {
                    response.Data = Convert.ToInt32(maxFaqObject.DisplayOrder) + 1;
                }
                else
                {
                    response.Data = 0;
                }
                response.Status = true;
                return response;
            }
            catch (Exception)
            {
                response.Status = false;
                response.Data = 0;
                return response;
            }
        }

        #endregion

        #region || *** Private Methods *** ||

        /// <summary>
        /// Determines whether [is Question exist] [the specified user name].
        /// </summary>
        /// <param name="Question">Name of the question.</param>
        /// <param name="faqId">The faq  identifier.</param>
        /// <returns></returns>
        private ResponseStatus IsQuestionExist(string Question, string faqId)
        {
            var response = new ResponseStatus();
            try
            {
                if (!string.IsNullOrEmpty(faqId) && faqId != Guid.Empty.ToString())
                {
                    response.Status = _lCContext.Faq.Any(x => x.Question.Equals(Question) && x.Id != faqId && x.Status != Convert.ToByte(Status.Deleted));
                    response.Message = response.Status ? Messages.Success : Messages.Error;
                }
                else
                {
                    response.Status = _lCContext.Faq.Any(x => x.Question.Equals(Question) && x.Status != Convert.ToByte(Status.Deleted));
                    response.Message = response.Status ? Messages.Success : Messages.Error;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Determines whether [is Display ordre exist] [the specifed faq].
        /// </summary>
        /// <param name="Question">Name of the question.</param>
        /// <param name="faqId">The faq  identifier.</param>
        /// <returns></returns>
        private ResponseStatus IsDisplayOrderExist(int displayOrder, string faqId)
        {
            var response = new ResponseStatus();
            try
            {
                if (!string.IsNullOrEmpty(faqId) && faqId != Guid.Empty.ToString())
                {
                    response.Status = _lCContext.Faq.Any(x => x.DisplayOrder.Equals(displayOrder) && x.Id != faqId && x.Status != Convert.ToByte(Status.Deleted));
                    response.Message = response.Status ? Messages.Success : Messages.Error;
                }
                else
                {
                    response.Status = _lCContext.Faq.Any(x => x.DisplayOrder.Equals(displayOrder) && x.Status != Convert.ToByte(Status.Deleted));
                    response.Message = response.Status ? Messages.Success : Messages.Error;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }

            return response;
        }
        #endregion

    }
}

namespace AllaiaConsuming.Areas.Admin.Helpers.Urls
{
    public class AdminUrl
    {
        public const string MainUrl = "https://localhost:7058";
        public const string BaseUrl = "https://localhost:7058/api/admin/";

        #region Brands
        public const string BrandGetAll = $"{BaseUrl}Brand/GetAll";
        public const string BrandGetById = $"{BaseUrl}Brand/GetById";
        public const string GetProductsByBrandId = $"{BaseUrl}Product/GetProductsByBrandId";
        public const string BrandEdit = $"{BaseUrl}Brand/Update";
        public const string BrandCreate = $"{BaseUrl}Brand/Create";
        #endregion

        #region Colors
        public const string ColorGetAll = $"{BaseUrl}Color/GetAll";
        public const string ColorGetById = $"{BaseUrl}Color/GetById";
        public const string ColorEdit = $"{BaseUrl}Color/Update";
        public const string ColorCreate = $"{BaseUrl}Color/Create";
        #endregion

        #region Categories
        public const string CategoryGetAll = $"{BaseUrl}Category/GetAll";
        public const string CategoryGetById = $"{BaseUrl}Category/GetById";
        public const string GetProductsByCategoryIdAsync = $"{BaseUrl}Product/GetProductsByCategoryIdAsync";
        public const string CategoryEdit = $"{BaseUrl}Category/Update";
        public const string CategoryCreate = $"{BaseUrl}Category/Create";
        #endregion

        #region SubCategories
        public const string SubCategoryGetAll = $"{BaseUrl}SubCategory/GetAll";
        public const string SubCategoryGetById = $"{BaseUrl}SubCategory/GetById";
        public const string SubCategoryEdit = $"{BaseUrl}SubCategory/Update";
        public const string SubCategoryCreate = $"{BaseUrl}SubCategory/Create";
        #endregion

        #region Sizes
        public const string SizeGetAll = $"{BaseUrl}Size/GetAll";
        public const string SizeGetById = $"{BaseUrl}Size/GetById";
        public const string SizeEdit = $"{BaseUrl}Size/Update";
        public const string SizeCreate = $"{BaseUrl}Size/Create";
        #endregion

        #region Counters
        public const string CounterGetAll = $"{BaseUrl}Counter/GetAll";
        public const string CounterGetById = $"{BaseUrl}Counter/GetById";
        public const string CounterEdit = $"{BaseUrl}Counter/Update";
        public const string CounterCreate = $"{BaseUrl}Counter/Create";
        #endregion

        #region Tags
        public const string TagGetAll = $"{BaseUrl}Tag/GetAll";
        public const string TagGetById = $"{BaseUrl}Tag/GetById";
        public const string TagEdit = $"{BaseUrl}Tag/Update";
        public const string TagCreate = $"{BaseUrl}Tag/Create";
        #endregion

        #region Products
        public const string ProductGetAll = $"{BaseUrl}Product/GetAll";
        public const string ProductGetById = $"{BaseUrl}Product/GetById";
        public const string ProductEdit = $"{BaseUrl}Product/Update";
        public const string ProductCreate = $"{BaseUrl}Product/Create";
        public const string ProductDelete = $"{BaseUrl}Product/Delete";
        public const string TopSellingProducts = $"{BaseUrl}/Product/GetTopSellingProducts";
        public const string GetTopDiscountedProduct = $"{BaseUrl}/Product/GetTopDiscountedProduct";
        #endregion

        #region BigSliders
        public const string BigSliderGetAll = $"{BaseUrl}BigSlider/GetAll";
		public const string BigSliderGetById = $"{BaseUrl}BigSlider/GetById";
		public const string BigSliderEdit = $"{BaseUrl}BigSlider/Update";
		public const string BigSliderCreate = $"{BaseUrl}BigSlider/Create";
		public const string BigSliderDelete = $"{BaseUrl}BigSlider/Delete";
		#endregion

		#region Account
		public const string GetAllOrders = $"{BaseUrl}Account/GetAllOrders";
		public const string GetOrderDetailsByOrderId = $"{BaseUrl}Account/GetOrderDetailsByOrderId";


		#endregion
	}
}

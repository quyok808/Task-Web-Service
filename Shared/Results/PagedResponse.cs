namespace Shared.Results
{
	public class PagedResponse<T> : ApiResponse<T>
	{
		public int PageNumber { get; set; }

		public int PageSize { get; set; }

		public int TotalRecords { get; set; }
	}
}

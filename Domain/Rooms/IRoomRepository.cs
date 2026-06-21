namespace Domain.Rooms
{
	public interface IRoomRepository
	{
		Task InsertAsync(Room room);
	}
}

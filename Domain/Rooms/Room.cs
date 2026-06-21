using Shared.Exceptions;

namespace Domain.Rooms
{
    public class Room
    {
        public Guid Id { get; private set; }

        public string Number { get; private set; }

        public decimal Price { get; private set; }

        public bool IsOccupied { get; private set; }

        public Room(string number, decimal price)
        {
            if (price <= 0)
                throw new BusinessException("Price must be greater than 0");

            Id = Guid.NewGuid();
            Number = number;
            Price = price;
        }

        public void Rent()
        {
            if (IsOccupied)
                throw new BusinessException("Room already occupied");

            IsOccupied = true;
        }
    }
}

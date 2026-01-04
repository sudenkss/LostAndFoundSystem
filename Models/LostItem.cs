using System;

namespace LostAndFoundApp.Models
{
    public class LostItem
    {
        public int Id { get; init; }

        private string _name;
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Item name cannot be empty!"); 

                _name = value;
            }
        }

        public string FoundLocation { get; set; }
        public Person Finder { get; set; }
        public ItemStatus Status { get; set; }
        public DateTime DateRecord { get; set; }

        public int DaysLost
        {
            get { return (DateTime.Now - DateRecord).Days; }
        }

        public LostItem(int id, string name, ItemStatus initialStatus)
        {
            Id = id;
            Name = name;
            Status = initialStatus;
            DateRecord = DateTime.Now;
        }

        public void MarkAsDelivered()
        {
            this.Status = ItemStatus.Delivered;
        }
    }
}
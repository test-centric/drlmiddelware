using System;

namespace DataLayer.MetaData
{
    public class PopOrderEntity
    {
        public long PopOrderId { get; set; }

        public string Description { get; set; }

        public string ItemNumber { get; set; }

        public int? Quantity { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}